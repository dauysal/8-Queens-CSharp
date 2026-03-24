// 8 Queens Problem - Place 8 queens on a chess board so no two attack each other
// Generates a visual HTML chess board with queen figures

int[] queens = new int[8]; // queens[row] = column

if (Solve(queens, 0))
{
    PrintConsoleBoard(queens);
    string htmlPath = GenerateHtml(queens);
    Console.WriteLine($"\nHTML board saved to: {htmlPath}");
}
else
{
    Console.WriteLine("No solution found.");
}

static bool Solve(int[] queens, int row)
{
    if (row == 8)
        return true;

    for (int col = 0; col < 8; col++)
    {
        if (IsSafe(queens, row, col))
        {
            queens[row] = col;
            if (Solve(queens, row + 1))
                return true;
        }
    }

    return false;
}

static bool IsSafe(int[] queens, int row, int col)
{
    for (int r = 0; r < row; r++)
    {
        int c = queens[r];
        if (c == col || Math.Abs(c - col) == Math.Abs(r - row))
            return false;
    }

    return true;
}

static void PrintConsoleBoard(int[] queens)
{
    Console.WriteLine("  a b c d e f g h");
    Console.WriteLine(" +—+—+—+—+—+—+—+—+");

    for (int row = 0; row < 8; row++)
    {
        Console.Write($"{8 - row}|");
        for (int col = 0; col < 8; col++)
        {
            bool isDark = (row + col) % 2 == 1;
            string cell = queens[row] == col ? "Q" : (isDark ? "." : " ");
            Console.Write($"{cell}|");
        }
        Console.WriteLine($"{8 - row}");
        Console.WriteLine(" +—+—+—+—+—+—+—+—+");
    }

    Console.WriteLine("  a b c d e f g h");
}

static string GenerateHtml(int[] queens)
{
    string lightColor = "#f0d9b5";
    string darkColor = "#b58863";
    string queenOnLight = "#e8c090";
    string queenOnDark = "#a07850";

    var sb = new System.Text.StringBuilder();

    sb.AppendLine("<!DOCTYPE html>");
    sb.AppendLine("<html lang=\"en\">");
    sb.AppendLine("<head>");
    sb.AppendLine("  <meta charset=\"UTF-8\">");
    sb.AppendLine("  <title>8 Queens Solution</title>");
    sb.AppendLine("  <style>");
    sb.AppendLine("    body { font-family: 'Segoe UI', Arial, sans-serif; background: #1a1a2e; display: flex; justify-content: center; align-items: center; min-height: 100vh; margin: 0; }");
    sb.AppendLine("    .container { text-align: center; }");
    sb.AppendLine("    h1 { color: #e0e0e0; margin-bottom: 20px; font-size: 28px; letter-spacing: 2px; }");
    sb.AppendLine("    .board-wrapper { display: inline-block; background: #5c3a1e; padding: 12px; border-radius: 8px; box-shadow: 0 8px 32px rgba(0,0,0,0.5); }");
    sb.AppendLine("    table { border-collapse: collapse; }");
    sb.AppendLine("    .label { width: 30px; height: 30px; color: #d4c5a9; font-weight: bold; font-size: 14px; text-align: center; vertical-align: middle; }");
    sb.AppendLine("    .cell { width: 72px; height: 72px; text-align: center; vertical-align: middle; position: relative; }");
    sb.AppendLine("    .queen { font-size: 48px; line-height: 72px; cursor: default; filter: drop-shadow(2px 2px 3px rgba(0,0,0,0.4)); }");
    sb.AppendLine("    .queen-dark { color: #1a1a1a; }");
    sb.AppendLine("    .queen-light { color: #1a1a1a; }");
    sb.AppendLine("  </style>");
    sb.AppendLine("</head>");
    sb.AppendLine("<body>");
    sb.AppendLine("  <div class=\"container\">");
    sb.AppendLine("    <h1>&#9819; 8 Queens Solution &#9819;</h1>");
    sb.AppendLine("    <div class=\"board-wrapper\">");
    sb.AppendLine("      <table>");

    // Top file labels (a-h)
    sb.AppendLine("        <tr><td class=\"label\"></td>");
    for (int col = 0; col < 8; col++)
        sb.AppendLine($"          <td class=\"label\">{(char)('a' + col)}</td>");
    sb.AppendLine("          <td class=\"label\"></td></tr>");

    // Board rows
    for (int row = 0; row < 8; row++)
    {
        sb.AppendLine("        <tr>");
        sb.AppendLine($"          <td class=\"label\">{8 - row}</td>");

        for (int col = 0; col < 8; col++)
        {
            bool isDark = (row + col) % 2 == 1;
            bool hasQueen = queens[row] == col;

            string bgColor;
            if (hasQueen)
                bgColor = isDark ? queenOnDark : queenOnLight;
            else
                bgColor = isDark ? darkColor : lightColor;

            string content = hasQueen
                ? $"<span class=\"queen {(isDark ? "queen-dark" : "queen-light")}\">&#9813;</span>"
                : "";

            sb.AppendLine($"          <td class=\"cell\" style=\"background-color:{bgColor};\">{content}</td>");
        }

        sb.AppendLine($"          <td class=\"label\">{8 - row}</td>");
        sb.AppendLine("        </tr>");
    }

    // Bottom file labels
    sb.AppendLine("        <tr><td class=\"label\"></td>");
    for (int col = 0; col < 8; col++)
        sb.AppendLine($"          <td class=\"label\">{(char)('a' + col)}</td>");
    sb.AppendLine("          <td class=\"label\"></td></tr>");

    sb.AppendLine("      </table>");
    sb.AppendLine("    </div>");
    sb.AppendLine("  </div>");
    sb.AppendLine("</body>");
    sb.AppendLine("</html>");

    string outputDir = AppContext.BaseDirectory;
    string filePath = Path.Combine(outputDir, "chess_board.html");
    File.WriteAllText(filePath, sb.ToString());

    return filePath;
}
