using System.Collections.Generic;

public static class KKLCDLIJPOO
{
	public const int PLOJGEPEHHL = 22;

	private static readonly Dictionary<string, MLOPDAPGEGH[]> FJOCFFFINDN = HFGIANJAGCO();

	private static Dictionary<string, MLOPDAPGEGH[]> HFGIANJAGCO()
	{
		Dictionary<string, MLOPDAPGEGH[]> dictionary = new Dictionary<string, MLOPDAPGEGH[]>();
		dictionary.Add("据枪", new MLOPDAPGEGH[1] { MLOPDAPGEGH.Tac });
		dictionary.Add("使用道具", new MLOPDAPGEGH[1] { MLOPDAPGEGH.UseESItem });
		dictionary.Add("投掷", new MLOPDAPGEGH[1] { MLOPDAPGEGH.Throw });
		dictionary.Add("击飞", new MLOPDAPGEGH[1] { MLOPDAPGEGH.KnockBack });
		dictionary.Add("击退", new MLOPDAPGEGH[1] { MLOPDAPGEGH.KnockBack });
		dictionary.Add("击飞击退", new MLOPDAPGEGH[1] { MLOPDAPGEGH.KnockBack });
		dictionary.Add("技能", new MLOPDAPGEGH[2]
		{
			MLOPDAPGEGH.HalfSkill,
			MLOPDAPGEGH.Skill
		});
		return dictionary;
	}

	public static MLOPDAPGEGH[] JLMICOGNMBA(string BMGBHAHFPKB)
	{
		if (string.IsNullOrEmpty(BMGBHAHFPKB))
		{
			return null;
		}
		string text = BMGBHAHFPKB.Trim();
		string[] array = HELHIALOMCE.EELLHHJCGBI(typeof(MLOPDAPGEGH));
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == text)
				{
					return new MLOPDAPGEGH[1] { (MLOPDAPGEGH)i };
				}
			}
		}
		if (FJOCFFFINDN.TryGetValue(text, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool AFFJPPPMDLD(MLOPDAPGEGH KAAFGNGLFGL)
	{
		if ((int)KAAFGNGLFGL >= 0)
		{
			return (int)KAAFGNGLFGL < 22;
		}
		return false;
	}

	public static string HEAKDELLBPK(MLOPDAPGEGH KAAFGNGLFGL)
	{
		return HELHIALOMCE.BHEOKIBOMJF(KAAFGNGLFGL);
	}
}
