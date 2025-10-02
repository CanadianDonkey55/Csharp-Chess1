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
        private List<Piece> blackPieces = new();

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

        public BoardSquare? PickRandomMove()
        { 
            GetPieces();
            List<BoardSquare>? allMoves = new();

            // Only run if it's black's turn
            if (!Chessboard.IsWhiteTurn)
            {
                // Add each black piece's legal moved to a list
                foreach (var piece in blackPieces)
                {
                    allMoves.AddRange(piece.InCheckLegalMoves(Chessboard.Squares));
                }

                // Pick a random move
                Random random = new();
                return allMoves[random.Next(0, allMoves.Count)];
            }
            else
            {
                return null;
            }
        }
    }
}