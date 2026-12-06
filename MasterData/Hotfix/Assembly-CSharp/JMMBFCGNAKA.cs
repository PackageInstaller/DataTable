public static class JMMBFCGNAKA
{
	public const int PLOJGEPEHHL = 11;

	private static readonly MLOPDAPGEGH[][] CPKAEMIMMKK = new MLOPDAPGEGH[11][]
	{
		new MLOPDAPGEGH[0],
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Aim },
		new MLOPDAPGEGH[2]
		{
			MLOPDAPGEGH.Tac,
			MLOPDAPGEGH.Shoot
		},
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Reload },
		new MLOPDAPGEGH[2]
		{
			MLOPDAPGEGH.HalfSkill,
			MLOPDAPGEGH.Skill
		},
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Throw },
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.UseESItem },
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Move },
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Run },
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Roll },
		new MLOPDAPGEGH[1] { MLOPDAPGEGH.Interact }
	};

	public static MLOPDAPGEGH[] HAOBNEOGDGH(NHMIALIMBEH NJLELAOLJLP)
	{
		if ((int)NJLELAOLJLP < 0 || (int)NJLELAOLJLP >= CPKAEMIMMKK.Length)
		{
			return CPKAEMIMMKK[0];
		}
		return CPKAEMIMMKK[(uint)NJLELAOLJLP];
	}

	public static NHMIALIMBEH JLMICOGNMBA(string BMGBHAHFPKB)
	{
		if (string.IsNullOrEmpty(BMGBHAHFPKB))
		{
			return NHMIALIMBEH.None;
		}
		string text = BMGBHAHFPKB.Trim();
		string[] array = HELHIALOMCE.EELLHHJCGBI(typeof(NHMIALIMBEH));
		if (array == null)
		{
			return NHMIALIMBEH.None;
		}
		for (int i = 1; i < array.Length; i++)
		{
			if (array[i] == text)
			{
				return (NHMIALIMBEH)i;
			}
		}
		return NHMIALIMBEH.None;
	}

	public static string HEAKDELLBPK(NHMIALIMBEH NJLELAOLJLP)
	{
		return HELHIALOMCE.BHEOKIBOMJF(NJLELAOLJLP);
	}
}
