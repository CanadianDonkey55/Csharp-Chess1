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

        public void GetPieces()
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

        public (BoardSquare? moveSquare, Piece? piece) PickRandomMove()
        { 
            GetPieces();
            var allMoves = new List<(BoardSquare, Piece)>();

            // Only run if it's black's turn
            if (!Chessboard.IsWhiteTurn)
            {
                // Add each black piece's legal moves to a list
                foreach (var piece in blackPieces)
                {
                    // Add the piece that each move is assigned to
                    foreach (var move in piece.InCheckLegalMoves(Chessboard.Squares))
                    {
                        allMoves.Add((move, piece));
                    }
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
    }
}