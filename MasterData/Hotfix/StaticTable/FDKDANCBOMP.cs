using System;

public sealed class FDKDANCBOMP
{
	public readonly int NLCEOGLCJCH;

	public readonly ulong[] FICIBCCDIFG;

	public readonly int[] KMMCLMKEPGK;

	public readonly ulong[] NIIDDOIJLPC;

	public readonly int[] MJEBGKCLMMF;

	public FDKDANCBOMP(int PAPJDGEPNMB, string[] LNGNHBBKAFI)
	{
		NLCEOGLCJCH = PAPJDGEPNMB;
		FICIBCCDIFG = EIBFOHEFMLP(LNGNHBBKAFI.HEJGPLMDMNJ(5));
		KMMCLMKEPGK = LNGNHBBKAFI.HEJGPLMDMNJ(6).BDIDKHIJCNN(FOLNGIKNDAM.GLJPJKMCGDD);
		NIIDDOIJLPC = EIBFOHEFMLP(LNGNHBBKAFI.HEJGPLMDMNJ(7));
		MJEBGKCLMMF = LNGNHBBKAFI.HEJGPLMDMNJ(8).BDIDKHIJCNN(FOLNGIKNDAM.GLJPJKMCGDD);
	}

	private static ulong[] EIBFOHEFMLP(string FCMKJABEDAA)
	{
		if (string.IsNullOrEmpty(FCMKJABEDAA))
		{
			return Array.Empty<ulong>();
		}
		string[] array = FCMKJABEDAA.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return Array.Empty<ulong>();
		}
		ulong[] array2 = new ulong[num];
		int j = 0;
		int num2 = 0;
		for (; j < array.Length; j++)
		{
			if (array[j].Length != 0)
			{
				array2[num2++] = ulong.Parse(array[j]);
			}
		}
		return array2;
	}

	public static bool IFFPPDILBLP(ulong[] AFGENGNGGDF, int[] CJNGNFKPNBF, ulong PGPGFOKIHLM, uint CMIJCFHPPEM)
	{
		foreach (ulong num in AFGENGNGGDF)
		{
			if ((num & PGPGFOKIHLM) == num)
			{
				return true;
			}
		}
		for (int j = 0; j < CJNGNFKPNBF.Length; j++)
		{
			if (CJNGNFKPNBF[j] == (int)CMIJCFHPPEM)
			{
				return true;
			}
		}
		return false;
	}
}
