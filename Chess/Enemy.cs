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
        List<Piece> blackPieces;

        public void GetPieces()
        {
            foreach (var square in Chessboard.Squares)
            {
                if (square.CurrentPiece != null && square.CurrentPiece.IsBlack)
                {
                    blackPieces.Add(square.CurrentPiece);
                }
            }
        }

        public BoardSquare? PickMove()
        {
            GetPieces();

            List<BoardSquare> allMoves = null;

            if (Chessboard.IsWhiteTurn)
            {
                foreach (var piece in blackPieces)
                {
                    allMoves.AddRange(piece.InCheckLegalMoves(Chessboard.Squares));
                }

                Random random = new();
                int move = random.Next(0, allMoves.Count);
                
                return allMoves[move];
            }
            else
            {
                return null;
            }
        }
    }
}