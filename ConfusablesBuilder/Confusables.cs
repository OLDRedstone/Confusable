using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace ConfusablesBuilder
{
	[Generator]
	public class Confusables : IIncrementalGenerator
	{
		private static string FromUtf32Char(string s)
		{
			return char.ConvertFromUtf32(Convert.ToInt32(s, 16));
		}
		private static string ToUtf32String(char c)
		{
			return $"\\u{(int)c:X4}";
		}
		private static string ToUtf32String(string s)
		{
			StringBuilder sb = new();
			foreach (var c in s)
			{
				sb.Append(ToUtf32String(c));
			}
			return sb.ToString();
		}
		public void Initialize(IncrementalGeneratorInitializationContext context)
		{
			context.RegisterPostInitializationOutput(ctx =>
			{
				var resource = typeof(Confusables).Assembly.GetManifestResourceStream("ConfusablesBuilder.confusables.txt");
				if (resource is null) throw new Exception("Resource not found");
				using var reader = new System.IO.StreamReader(resource);

				Dictionary<string, HashSet<string>> dic = [];

				while (!reader.EndOfStream)
				{
					string line = reader.ReadLine() ?? "";
					if (line.StartsWith("#"))
					{

					}
					else
					{
						string[] parts = line.Split(';');
						if (parts.Length < 3)
							continue;
						string src = FromUtf32Char(parts[0].Trim());
						string dest = string.Concat(parts[1].Trim().Split([' '], StringSplitOptions.RemoveEmptyEntries).Select(i => FromUtf32Char(i)));
						string comment = parts[2].Trim();
						comment = comment.Remove(0, comment.IndexOf('#') + 1);
						if (dic.TryGetValue(dest, out var set))
						{
							set.Add(src);
						}
						else
						{
							dic[dest] = [src];
						}
					}
				}

				StringBuilder sb = new();

				foreach (var pair in dic)
				{
					sb.AppendLine($"\t\t[\"{ToUtf32String(pair.Key)}\"] = new[] {{ \"{string.Join("\", \"", pair.Value.Select(i => ToUtf32String(i)))}\" }}.ToFrozenSet(),");
				}

				ctx.AddSource("Confusables.g.cs", $$"""
					using System.Collections.Frozen;
					namespace Confusables;
					partial class Confusables
					{
						private static readonly FrozenDictionary<string, FrozenSet<string>> _dataUtf32 = new Dictionary<string, FrozenSet<string>>()
						{
					{{sb}}
						}.ToFrozenDictionary();
					}
					""");
			});
		}
	}
}
