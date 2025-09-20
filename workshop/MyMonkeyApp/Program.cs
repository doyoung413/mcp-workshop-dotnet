
using MyMonkeyApp;

var asciiArts = new[]
{
    "  (o o)\\\n (  .  )\n  (   )\n   \"\" \"\",",
    "   w  c( .. )o   (\n   \\__(- )    ,)\n       /     /\n      (    ( \n       \"\"--\"\"",
    "   (o\\_/o)\n   (='.'=)\n   (\")_(\")",
    "   (o.o)\n   <)  )>\n    \"\" \"\"",
    "   ( . . )\n   (  v  )\n    \\   /\n     \"\" \"\""
};

void ShowRandomAsciiArt()
{
	var random = new Random();
	var art = asciiArts[random.Next(asciiArts.Length)];
	Console.WriteLine(art);
	Console.WriteLine();
}

async Task MainMenuAsync()
{
	while (true)
	{
		ShowRandomAsciiArt();
		Console.WriteLine("===== Monkey App Menu =====");
		Console.WriteLine("1. 모든 원숭이 나열");
		Console.WriteLine("2. 이름으로 특정 원숭이의 세부 정보 가져오기");
		Console.WriteLine("3. 무작위 원숭이 가져오기");
		Console.WriteLine("4. 앱 종료");
		Console.Write("메뉴를 선택하세요: ");
		var input = Console.ReadLine();
		Console.WriteLine();

		switch (input)
		{
			case "1":
				var monkeys = await MonkeyHelper.GetMonkeysAsync();
				Console.WriteLine($"총 {monkeys.Count}종의 원숭이:");
				foreach (var m in monkeys)
				{
					Console.WriteLine($"- {m.Name} ({m.Location})");
				}
				Console.WriteLine();
				break;
			case "2":
				Console.Write("원숭이 이름을 입력하세요: ");
				var name = Console.ReadLine();
				if (!string.IsNullOrWhiteSpace(name))
				{
					var monkey = await MonkeyHelper.GetMonkeyByNameAsync(name);
					if (monkey != null)
					{
						Console.WriteLine($"이름: {monkey.Name}");
						Console.WriteLine($"위치: {monkey.Location}");
						Console.WriteLine($"개체수: {monkey.Population}");
						Console.WriteLine($"설명: {monkey.Details}");
						Console.WriteLine($"이미지: {monkey.Image}");
					}
					else
					{
						Console.WriteLine("해당 이름의 원숭이를 찾을 수 없습니다.");
					}
				}
				Console.WriteLine();
				break;
			case "3":
				var randomMonkey = await MonkeyHelper.GetRandomMonkeyAsync();
				if (randomMonkey != null)
				{
					Console.WriteLine($"무작위 원숭이: {randomMonkey.Name} ({randomMonkey.Location})");
					Console.WriteLine($"설명: {randomMonkey.Details}");
					Console.WriteLine($"이미지: {randomMonkey.Image}");
					Console.WriteLine($"무작위 선택 횟수: {MonkeyHelper.GetRandomAccessCount()}");
				}
				else
				{
					Console.WriteLine("원숭이 데이터를 불러올 수 없습니다.");
				}
				Console.WriteLine();
				break;
			case "4":
				Console.WriteLine("앱을 종료합니다.");
				return;
			default:
				Console.WriteLine("잘못된 입력입니다. 다시 선택하세요.\n");
				break;
		}
	}
}

await MainMenuAsync();
