namespace CHESS_PROJECT;

static class Program
{
    static void Main()
    {
        Pieces?[,] board = new Pieces?[8, 8];


        Func<bool, Pieces>[] backRank = new Func<bool, Pieces>[]
        {
            isWhite => new Rook  { IsWhite = isWhite },
            isWhite => new Knight{ IsWhite = isWhite },
            isWhite => new Bishop{ IsWhite = isWhite },
            isWhite => new Queen { IsWhite = isWhite },
            isWhite => new King  { IsWhite = isWhite },
            isWhite => new Bishop{ IsWhite = isWhite },
            isWhite => new Knight{ IsWhite = isWhite },
            isWhite => new Rook  { IsWhite = isWhite },
        };

        for (int col = 0; col < 8; col++)
        {
            board[0, col] = backRank[col](false);
            board[7, col] = backRank[col](true);
            board[1, col] = new Pawn { IsWhite = false };
            board[6, col] = new Pawn { IsWhite = true };
        }

        bool whiteTurn = true;

        while (true)
        {
            Console.Clear();
            Methods.PrintBoard(board);

            if (Methods.IsCheckmate(board, whiteTurn))
            {
                Console.WriteLine(whiteTurn
                    ? "White is checkmated! Black wins!"
                    : "Black is checkmated! White wins!");
                break;
            }

            Console.WriteLine(whiteTurn ? "White's turn" : "Black's turn");
            Console.WriteLine("Enter move (d5-d6):");

            string input = Console.ReadLine()?.Trim() ?? String.Empty;


            if (!Methods.TryParseMove(input, out int sr, out int sc, out int er, out int ec))
            {
                Console.ReadKey();
                continue;
            }

            string? validationError = Methods.ValidateMove(board, sr, sc, er, ec, whiteTurn);
            if (validationError != null)
            {
                Console.WriteLine(validationError);
                Console.ReadKey();
                continue;
            }

            if (!Methods.TryExecuteMove(board, sr, sc, er, ec, whiteTurn))
            {
                Console.WriteLine("You cannot move into check!");
                Console.ReadKey();
                continue;
            }

            whiteTurn = !whiteTurn;
        }
    }

    abstract class Pieces
    {
        public bool IsWhite { get; set; }
        public abstract bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec);
        public abstract char Symbol { get; }
    }

    class Pawn : Pieces
    {
        public override bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec)
        {
            int direction = IsWhite ? -1 : 1;


            if (sc == ec && er == sr + direction && board[er, ec] == null)
                return true;


            if (sc == ec && board[er, ec] == null)
            {
                if (IsWhite && sr == 6 && er == sr - 2 && board[sr - 1, sc] == null)
                    return true;

                if (!IsWhite && sr == 1 && er == sr + 2 && board[sr + 1, sc] == null)
                    return true;
            }


            if (Math.Abs(ec - sc) == 1 && er == sr + direction && board[er, ec] is not null && board[er, ec]!.IsWhite != IsWhite)
                return true;

            return false;
        }

        public override char Symbol => IsWhite ? 'P' : 'p';
    }

    class Rook : Pieces
    {
        public override bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec)
        {
            if (sr != er && sc != ec)
                return false;

            int rowStep = Math.Sign(er - sr);
            int colStep = Math.Sign(ec - sc);

            int r = sr + rowStep;
            int c = sc + colStep;

            while (r != er || c != ec)
            {
                if (board[r, c] != null)
                    return false;

                r += rowStep;
                c += colStep;
            }

            return true;
        }

        public override char Symbol => IsWhite ? 'R' : 'r';
    }

    class Knight : Pieces
    {
        public override bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec)
        {
            int rowDiff = Math.Abs(er - sr);
            int colDiff = Math.Abs(ec - sc);

            return (rowDiff == 2 && colDiff == 1) || (rowDiff == 1 && colDiff == 2);
        }

        public override char Symbol => IsWhite ? 'N' : 'n';
    }

    class Bishop : Pieces
    {
        public override bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec)
        {
            if (Math.Abs(er - sr) != Math.Abs(ec - sc))
                return false;

            int rowStep = Math.Sign(er - sr);
            int colStep = Math.Sign(ec - sc);

            int r = sr + rowStep;
            int c = sc + colStep;

            while (r != er || c != ec)
            {
                if (board[r, c] != null)
                    return false;

                r += rowStep;
                c += colStep;
            }

            return true;
        }

        public override char Symbol => IsWhite ? 'B' : 'b';
    }

    class Queen : Pieces
    {
        public override bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec)
        {
            return new Rook { IsWhite = IsWhite }.IsValidMove(board, sr, sc, er, ec) ||
                   new Bishop { IsWhite = IsWhite }.IsValidMove(board, sr, sc, er, ec);
        }

        public override char Symbol => IsWhite ? 'Q' : 'q';
    }

    class King : Pieces
    {
        public override bool IsValidMove(Pieces?[,] board, int sr, int sc, int er, int ec)
        {
            int rowDiff = Math.Abs(er - sr);
            int colDiff = Math.Abs(ec - sc);

            return rowDiff <= 1 && colDiff <= 1 && !(rowDiff == 0 && colDiff == 0);
        }

        public override char Symbol => IsWhite ? 'K' : 'k';
    }

    static class Methods
    {
        public static void PrintBoard(Pieces?[,] board)
        {
            for (int row = 0; row < 8; row++)
            {

                for (int col = 0; col < 8; col++)
                {
                    if (board?[row, col] is null)
                    {

                        Console.Write(". ");
                    }
                    else
                    {

                        Console.Write(board?[row, col]!.Symbol + " ");
                    }
                }

                Console.WriteLine();
            }
        }

        public static bool TryParseMove(string input, out int sr, out int sc, out int er, out int ec)
        {
            sr = sc = er = ec = 0;


            if (input.Length != 5 || input[2] != '-')
            {
                Console.WriteLine("Use format like d5-d6");
                return false;
            }

            char startFile = char.ToLower(input[0]);
            char startRank = input[1];
            char endFile = char.ToLower(input[3]);
            char endRank = input[4];

            if (startFile < 'a' || startFile > 'h' ||
                endFile < 'a' || endFile > 'h' ||
                startRank < '1' || startRank > '8' ||
                endRank < '1' || endRank > '8')
            {
                Console.WriteLine("Invalid square.");
                return false;
            }

            sc = startFile - 'a';
            sr = 8 - (startRank - '0');

            ec = endFile - 'a';
            er = 8 - (endRank - '0');

            return true;
        }

        public static string? ValidateMove(Pieces?[,] board, int sr, int sc, int er, int ec, bool whiteTurn)
        {
            Pieces? piece = board[sr, sc];
            if (piece is null) return "No piece there.";
            if (piece.IsWhite != whiteTurn) return "It's not your turn!";

            Pieces? target = board[er, ec];
            if (target is not null && target.IsWhite == piece.IsWhite) return "You cannot capture your own piece.";
            if (!piece.IsValidMove(board, sr, sc, er, ec)) return "Invalid move for this piece.";

            return null;

        }

        public static bool TryExecuteMove(Pieces?[,] board, int sr, int sc, int er, int ec, bool whiteTurn)
        {
            Pieces? piece = board[sr, sc];
            if (piece == null)
                return false;


            Pieces?[,] copy = (Pieces?[,])board.Clone();
            copy[er, ec] = piece;
            copy[sr, sc] = null;


            if (IsInCheck(copy, whiteTurn))
                return false;


            board[er, ec] = piece;
            board[sr, sc] = null;


            if (piece is Pawn pawn)
            {
                bool promote =
                    (pawn.IsWhite && er == 0) ||
                    (!pawn.IsWhite && er == 7);

                if (promote)
                {
                    Pieces? promotedPiece = null;

                    while (promotedPiece == null)
                    {
                        Console.Write("Promote pawn to (Q/R/B/N): ");
                        string? choice = Console.ReadLine()?.Trim().ToUpper();

                        promotedPiece = choice switch
                        {
                            "Q" => new Queen { IsWhite = pawn.IsWhite },
                            "R" => new Rook { IsWhite = pawn.IsWhite },
                            "B" => new Bishop { IsWhite = pawn.IsWhite },
                            "N" => new Knight { IsWhite = pawn.IsWhite },
                            _ => null
                        };

                        if (promotedPiece == null)
                            Console.WriteLine("Invalid choice.");
                    }

                    board[er, ec] = promotedPiece;
                }
            }

            return true;
        }

        public static bool IsInCheck(Pieces?[,] board, bool isWhite)
        {
            int kingRow = -1, kingCol = -1;

            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    if (board[r, c] is King k && k.IsWhite == isWhite)
                    {
                        kingRow = r;
                        kingCol = c;
                        break;
                    }

            if (kingRow == -1 || kingCol == -1) return false;

            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var piece = board[r, c];
                    if (piece is not null && piece.IsWhite != isWhite && piece.IsValidMove(board, r, c, kingRow, kingCol))
                        return true;
                }

            return false;

        }

        public static bool IsCheckmate(Pieces?[,] board, bool isWhite)
        {
            if (!IsInCheck(board, isWhite)) return false;

            for (int sr = 0; sr < 8; sr++)
                for (int sc = 0; sc < 8; sc++)
                {
                    Pieces? piece = board[sr, sc];
                    if (piece == null || piece.IsWhite != isWhite) continue;

                    for (int er = 0; er < 8; er++)
                        for (int ec = 0; ec < 8; ec++)
                        {
                            if (!piece.IsValidMove(board, sr, sc, er, ec)) continue;

                            Pieces?[,] copy = (Pieces?[,])board.Clone();
                            copy[er, ec] = piece;
                            copy[sr, sc] = null;

                            if (!IsInCheck(copy, isWhite)) return false;
                        }
                }

            return true;

        }





    }
}

































































































