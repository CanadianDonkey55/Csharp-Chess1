using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess
{
    public class Enemy(ChessBoard board)
    {
        readonly ChessBoard Chessboard = board;
        private readonly List<Piece> blackPieces = [];

        private void GetBlackPieces()
        {
            // Check every square for a black piece
            blackPieces.Clear();
            foreach (var square in Chessboard.Squares)
            {
                if (square.CurrentPiece != null && square.CurrentPiece.IsBlack)
                {
                    blackPieces.Add(square.CurrentPiece);
                }
            }
        }

        public (BoardSquare? move, Piece? piece) PickMove()
        { 
            GetBlackPieces();
            var allMoves = new List<(BoardSquare square, Piece piece, int weight)>();
            allMoves.Clear();

            // Only run if it's black's turn
            if (!Chessboard.IsWhiteTurn)
            {
                // Add each black piece's legal moves to a list
                foreach (var piece in blackPieces)
                {
                    // Add the piece that each move is assigned to
                    foreach (var square in piece.InCheckLegalMoves(Chessboard.Squares))
                    {
                        allMoves.Add((square, piece, 0));
                    }
                }

                // Goes through every index in the list
                for (int i = 0; i <= allMoves.Count; i++)
                {
                    // Assigns the weight based on if there are any captures on the square that each piece is checking could move to
                    allMoves[i] = CheckForCaptures(allMoves[i].square, allMoves[i].piece, allMoves[i].weight);
                }

                // Pick a random move
                Random random = new();
                return allMoves[random.Next(0, allMoves.Count)];
            }
            else
            {
                return (null, null);
            }
        }

        private static (BoardSquare move, Piece piece, int weight) CheckForCaptures(BoardSquare move, Piece piece, int comboInitialWeight)
        {
            if (move.CurrentPiece != null)
            {
                int weight = 0;

                if (move.CurrentPiece is Queen)
                {
                    weight = comboInitialWeight + 9;
                }
                else if (move.CurrentPiece is Rook)
                {
                    weight = comboInitialWeight + 5;
                }
                else if (move.CurrentPiece is Bishop)
                {
                    weight = comboInitialWeight + 3;
                }
                else if (move.CurrentPiece is Knight)
                {
                    weight = comboInitialWeight + 3;
                }
                else if (move.CurrentPiece is Pawn)
                {
                    weight = comboInitialWeight + 1;
                }

                return (move, piece, weight);
            }
            return (move, piece, comboInitialWeight);
        }

        private void CheckForChecks(BoardSquare move, Piece piece, int comboInitialWeight)
        {
            // Save the current state
            var originalSquare = piece.CurrentBoardSquare;
            var originalPieceOnTarget = move.CurrentPiece;

            // Simulate the move
            move.CurrentPiece = piece;
            piece.CurrentBoardSquare.CurrentPiece = null;
            piece.CurrentBoardSquare = move;

            // Check if the simulated move's moves contain the player's king
            foreach (var square in piece.InCheckLegalMoves(Chessboard.Squares))
            {
                if (square.CurrentPiece != null && square.CurrentPiece is King playerKing && !playerKing.IsBlack)
                {
                    square.Weight += 5; // Temporary, can change this whenever to change if the enemy prioritizes checks or not
                    break;
                }
            }

            // Revert the move
            piece.CurrentBoardSquare = originalSquare;
            originalSquare.CurrentPiece = piece;
            move.CurrentPiece = originalPieceOnTarget;

        }
    }
}