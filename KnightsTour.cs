// Knight's Tour Problem - Move a knight across all 64 squares of a chess board without revisiting any square
// Uses Warnsdorff's heuristic: always move to the square with the fewest onward moves
// Generates a visual HTML chess board showing the knight's path with numbered moves

const int BoardSize = 8;
const int TotalSquares = BoardSize * BoardSize;

// All 8 possible knight moves (L-shaped)
int[] dRow = { -2, -1, 1, 2, 2, 1, -1, -2 };
int[] dCol = { 1, 2, 2, 1, -1, -2, -2, -1 };

int[,] board = new int[BoardSize, BoardSize];

// Initialize board with -1 (unvisited)
for (int r = 0; r < BoardSize; r++)
    for (int c = 0; c < BoardSize; c++)
        board[r, c] = -1;

// Try starting from each square until we find a complete tour
bool solved = false;
int startRow = 0, startCol = 0;

for (int sr = 0; sr < BoardSize && !solved; sr++)
{
    for (int sc = 0; sc < BoardSize && !solved; sc++)
    {
        // Reset board
        for (int r = 0; r < BoardSize; r++)
            for (int c = 0; c < BoardSize; c++)
                board[r, c] = -1;

        board[sr, sc] = 0;

        if (SolveKnightsTour(board, sr, sc, 1, dRow, dCol))
        {
            startRow = sr;
            startCol = sc;
            solved = true;
        }
    }
}

if (solved)
{
    Console.WriteLine($"Knight's Tour found! Starting from {(char)('a' + startCol)}{BoardSize - startRow}\n");
    PrintConsoleBoard(board);
    string htmlPath = GenerateHtml(board, startRow, startCol);
    Console.WriteLine($"\nHTML board saved to: {htmlPath}");
}
else
{
    Console.WriteLine("No Knight's Tour solution found.");
}

// Solve using Warnsdorff's heuristic with backtracking fallback
static bool SolveKnightsTour(int[,] board, int row, int col, int moveNum, int[] dRow, int[] dCol)
{
    if (moveNum == BoardSize * BoardSize)
        return true;

    // Get all valid next moves sorted by Warnsdorff's heuristic (fewest onward moves first)
    var nextMoves = new List<(int row, int col, int degree)>();

    for (int i = 0; i < 8; i++)
    {
        int nr = row + dRow[i];
        int nc = col + dCol[i];

        if (IsValid(board, nr, nc))
        {
            int degree = CountOnwardMoves(board, nr, nc, dRow, dCol);
            nextMoves.Add((nr, nc, degree));
        }
    }

    // Sort by accessibility (Warnsdorff's rule)
    nextMoves.Sort((a, b) => a.degree.CompareTo(b.degree));

    foreach (var (nr, nc, _) in nextMoves)
    {
        board[nr, nc] = moveNum;

        if (SolveKnightsTour(board, nr, nc, moveNum + 1, dRow, dCol))
            return true;

        board[nr, nc] = -1; // Backtrack
    }

    return false;
}

static bool IsValid(int[,] board, int row, int col)
{
    return row >= 0 && row < BoardSize &&
           col >= 0 && col < BoardSize &&
           board[row, col] == -1;
}

static int CountOnwardMoves(int[,] board, int row, int col, int[] dRow, int[] dCol)
{
    int count = 0;
    for (int i = 0; i < 8; i++)
    {
        int nr = row + dRow[i];
        int nc = col + dCol[i];
        if (IsValid(board, nr, nc))
            count++;
    }
    return count;
}

static void PrintConsoleBoard(int[,] board)
{
    Console.WriteLine("  a  b  c  d  e  f  g  h");
    Console.WriteLine(" +--+--+--+--+--+--+--+--+");

    for (int row = 0; row < BoardSize; row++)
    {
        Console.Write($"{BoardSize - row}|");
        for (int col = 0; col < BoardSize; col++)
        {
            Console.Write($"{board[row, col],2}|");
        }
        Console.WriteLine($"{BoardSize - row}");
        Console.WriteLine(" +--+--+--+--+--+--+--+--+");
    }

    Console.WriteLine("  a  b  c  d  e  f  g  h");
}

static string GenerateHtml(int[,] board, int startRow, int startCol)
{
    string lightColor = "#f0d9b5";
    string darkColor = "#b58863";
    string startHighlight = "#7fc97f";

    var sb = new System.Text.StringBuilder();

    sb.AppendLine("<!DOCTYPE html>");
    sb.AppendLine("<html lang=\"en\">");
    sb.AppendLine("<head>");
    sb.AppendLine("  <meta charset=\"UTF-8\">");
    sb.AppendLine("  <title>Knight's Tour Solution</title>");
    sb.AppendLine("  <style>");
    sb.AppendLine("    body { font-family: 'Segoe UI', Arial, sans-serif; background: #1a1a2e; display: flex; justify-content: center; align-items: center; min-height: 100vh; margin: 0; }");
    sb.AppendLine("    .container { text-align: center; }");
    sb.AppendLine("    h1 { color: #e0e0e0; margin-bottom: 20px; font-size: 28px; letter-spacing: 2px; }");
    sb.AppendLine("    .board-wrapper { display: inline-block; background: #5c3a1e; padding: 12px; border-radius: 8px; box-shadow: 0 8px 32px rgba(0,0,0,0.5); }");
    sb.AppendLine("    table { border-collapse: collapse; }");
    sb.AppendLine("    .label { width: 30px; height: 30px; color: #d4c5a9; font-weight: bold; font-size: 14px; text-align: center; vertical-align: middle; }");
    sb.AppendLine("    .cell { width: 72px; height: 72px; text-align: center; vertical-align: middle; position: relative; font-size: 20px; font-weight: bold; }");
    sb.AppendLine("    .move-num { font-size: 18px; font-weight: bold; }");
    sb.AppendLine("    .knight { font-size: 36px; line-height: 1; }");
    sb.AppendLine("    .start-cell { outline: 3px solid #4caf50; outline-offset: -3px; }");
    sb.AppendLine("    .info { color: #b0b0b0; margin-top: 15px; font-size: 14px; }");
    sb.AppendLine("  </style>");
    sb.AppendLine("</head>");
    sb.AppendLine("<body>");
    sb.AppendLine("  <div class=\"container\">");
    sb.AppendLine($"    <h1>&#9822; Knight's Tour &#9822;</h1>");
    sb.AppendLine("    <div class=\"board-wrapper\">");
    sb.AppendLine("      <table>");

    // Top file labels (a-h)
    sb.AppendLine("        <tr><td class=\"label\"></td>");
    for (int col = 0; col < BoardSize; col++)
        sb.AppendLine($"          <td class=\"label\">{(char)('a' + col)}</td>");
    sb.AppendLine("          <td class=\"label\"></td></tr>");

    // Find the last move to place the knight icon there
    int lastMoveRow = 0, lastMoveCol = 0;
    for (int r = 0; r < BoardSize; r++)
        for (int c = 0; c < BoardSize; c++)
            if (board[r, c] == TotalSquares - 1)
            {
                lastMoveRow = r;
                lastMoveCol = c;
            }

    // Board rows
    for (int row = 0; row < BoardSize; row++)
    {
        sb.AppendLine("        <tr>");
        sb.AppendLine($"          <td class=\"label\">{BoardSize - row}</td>");

        for (int col = 0; col < BoardSize; col++)
        {
            bool isDark = (row + col) % 2 == 1;
            bool isStart = row == startRow && col == startCol;
            bool isLast = row == lastMoveRow && col == lastMoveCol;
            int moveNum = board[row, col];

            string bgColor;
            if (isStart)
                bgColor = startHighlight;
            else
                bgColor = isDark ? darkColor : lightColor;

            string cellClass = isStart ? "cell start-cell" : "cell";

            // Color the move number based on how far through the tour it is
            double progress = (double)moveNum / (TotalSquares - 1);
            int red = (int)(30 + progress * 200);
            int green = (int)(100 - progress * 60);
            int blue = (int)(200 - progress * 150);
            string numColor = $"rgb({red},{green},{blue})";

            string content;
            if (isLast)
                content = $"<span class=\"knight\">&#9822;</span><br><span class=\"move-num\" style=\"color:{numColor};font-size:12px;\">{moveNum}</span>";
            else
                content = $"<span class=\"move-num\" style=\"color:{numColor};\">{moveNum}</span>";

            sb.AppendLine($"          <td class=\"{cellClass}\" style=\"background-color:{bgColor};\">{content}</td>");
        }

        sb.AppendLine($"          <td class=\"label\">{BoardSize - row}</td>");
        sb.AppendLine("        </tr>");
    }

    // Bottom file labels
    sb.AppendLine("        <tr><td class=\"label\"></td>");
    for (int col = 0; col < BoardSize; col++)
        sb.AppendLine($"          <td class=\"label\">{(char)('a' + col)}</td>");
    sb.AppendLine("          <td class=\"label\"></td></tr>");

    sb.AppendLine("      </table>");
    sb.AppendLine("    </div>");
    sb.AppendLine($"    <p class=\"info\">Starting square: {(char)('a' + startCol)}{BoardSize - startRow} (highlighted in green) | Total moves: {TotalSquares - 1}</p>");
    sb.AppendLine("  </div>");
    sb.AppendLine("</body>");
    sb.AppendLine("</html>");

    string outputDir = AppContext.BaseDirectory;
    string filePath = Path.Combine(outputDir, "knights_tour.html");
    File.WriteAllText(filePath, sb.ToString());

    return filePath;
}
