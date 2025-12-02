using System.Collections.Frozen;
using System.Text;
namespace Confusables;

public static partial class Confusables
{
	private static Random random;
	private static int seed = Environment.TickCount;
	public static int Seed
	{
		get => seed;
		set
		{
			seed = value;
			random = new(seed);
		}
	}
	static Confusables()
	{
		random = new(Seed);
	}
	extension(string self)
	{
		public bool IsConfusable() => get_Utf32Array(self).Any(c => _dataUtf32.Any(set => set.Key == c || set.Value.Contains(c)));
		public bool IsConfusing() => get_Utf32Array(self).Any(c => _dataUtf32.Any(set => set.Value.Contains(c)));
		public string RandomConfused()
		{
			if (string.IsNullOrEmpty(self)) return self;
			var chars = get_Utf32Array(self);
			for (int i = 0; i < chars.Length; i++)
			{
				if (_dataUtf32.TryGetValue(chars[i], out var set))
				{
					int index = random.Next(set.Count + 1);
					chars[i] = index == set.Count ? chars[i] : set.ElementAt(index);
				}
			}
			return string.Concat(chars);
		}
		public string[] ConfusingChars()
		{
			if (string.IsNullOrEmpty(self)) return [];
			string c = self.EnumerateRunes().First().ToString();
			FrozenSet<string>? set = _dataUtf32.FirstOrDefault(s => s.Key == c || s.Value.Contains(c)).Value;
			if (set is not null)
				return [self, .. set];
			return [self];
		}
		public string Unconfused()
		{
			if (string.IsNullOrEmpty(self)) return self;
			var chars = get_Utf32Array(self);
			for (int i = 0; i < chars.Length; i++)
			{
				foreach (var set in _dataUtf32)
				{
					if (set.Value.Contains(chars[i]))
					{
						chars[i] = set.Key;
						break;
					}
				}
			}
			return string.Concat(chars);
		}
		public bool ConfusableEquals(string other) => self.Unconfused() == other.Unconfused();
		private string[] Utf32Array => [.. self.EnumerateRunes().Select(i => i.ToString())];
	}
	extension(char self)
	{
		public bool IsConfusable() => _dataUtf32.Any(set => set.Key == self.ToString() || set.Value.Contains(self.ToString()));
		public bool IsConfusing() => _dataUtf32.Any(set => set.Value.Contains(self.ToString()));
		public string RandomConfused() => ConfusingChars(self)[random.Next(ConfusingChars(self).Length)];
		public string[] ConfusingChars()
		{
			int c = self;
			FrozenSet<string>? set = _dataUtf32.FirstOrDefault(s => s.Key == c.ToString() || s.Value.Contains(c.ToString())).Value;
			if (set is not null)
				return [self.ToString(), .. set];
			return [self.ToString()];
		}
		public string Unconfused() => ConfusingChars(self)[0];
		public bool ConfusableEquals(string other) => self.Unconfused() == other.Unconfused();
	}
	extension(Rune self)
	{
		public bool IsConfusable() => _dataUtf32.Any(set => set.Key == self.ToString() || set.Value.Contains(self.ToString()));
		public bool IsConfusing() => _dataUtf32.Any(set => set.Value.Contains(self.ToString()));
		public string RandomConfused() => ConfusingChars(self)[random.Next(ConfusingChars(self).Length)];
		public string[] ConfusingChars()
		{
			FrozenSet<string>? set = _dataUtf32.FirstOrDefault(s => s.Key == self.ToString() || s.Value.Contains(self.ToString())).Value;
			if (set is not null)
				return [self.ToString(), .. set];
			return [self.ToString()];
		}
		public string Unconfused() => ConfusingChars(self)[0];
		public bool ConfusableEquals(string other) => self.Unconfused() == other.Unconfused();
	}
}