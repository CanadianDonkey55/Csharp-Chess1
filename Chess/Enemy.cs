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

            // Add each black piece's legal moves to a list
            foreach (var piece in blackPieces)
            {
                // Add the piece that each move is assigned to
                foreach (var square in piece.InCheckLegalMoves(Chessboard.Squares))
                {
                    allMoves.Add((square, piece, 0));
                }
            }

            for (int i = 0; i < allMoves.Count; i++)
            {
                allMoves[i] = CheckForCaptures(allMoves[i].square, allMoves[i].piece, allMoves[i].weight);
                allMoves[i] = CheckForChecks(allMoves[i].square, allMoves[i].piece, allMoves[i].weight);
            }

            var bestMove = allMoves.MaxBy(m => m.weight);
            return (bestMove.square, bestMove.piece);
        }

        private static (BoardSquare move, Piece piece, int weight) CheckForCaptures(BoardSquare move, Piece piece, int comboInitialWeight)
        {
            int weight = comboInitialWeight;
            if (move.CurrentPiece != null)
            {
                // These values are based off of the worth of each piece
                if (move.CurrentPiece is Queen)
                {
                    weight =+ 9;
                }
                else if (move.CurrentPiece is Rook)
                {
                    weight =+ 5;
                }
                else if (move.CurrentPiece is Bishop)
                {
                    weight =+ 3;
                }
                else if (move.CurrentPiece is Knight)
                {
                    weight =+ 3;
                }
                else if (move.CurrentPiece is Pawn)
                {
                    weight =+ 1;
                }
            }
            return (move, piece, weight);
        }

        private (BoardSquare move, Piece piece, int weight) CheckForChecks(BoardSquare move, Piece piece, int comboInitialWeight)
        {
            var weight = comboInitialWeight;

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
                    weight += 5; // Can change this whenever to change if the bot prioritizes checks or not
                }
            }

            // Revert the move
            piece.CurrentBoardSquare = originalSquare;
            originalSquare.CurrentPiece = piece;
            move.CurrentPiece = originalPieceOnTarget;

            return (move, piece, weight);
        }
    }
}