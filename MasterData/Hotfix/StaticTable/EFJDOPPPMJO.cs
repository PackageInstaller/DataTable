public class EFJDOPPPMJO : HCJBDCOCNMO
{
	public NCIMMMOEJBO GNFCOGGNDKE;

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		GNFCOGGNDKE.GCOIBHGFMOC();
	}

	public EFJDOPPPMJO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		GNFCOGGNDKE = default;
		NLCEOGLCJCH = AGPGLEMOGIM[0].CDDOOMEOCPC<PJMGLJMCBAL>();
		HJJAGOCGLJB = BELBFACBIAH;
		OIHOGHDOJED = 0;
		string[] array = AGPGLEMOGIM[1].Split(FOLNGIKNDAM.BBGAPLBKDPF);
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			GNFCOGGNDKE.MAIBJGKKCIH |= 1 << num - 1;
		}
		string[] array2 = AGPGLEMOGIM[2].Split(FOLNGIKNDAM.BBGAPLBKDPF);
		GNFCOGGNDKE.PGNAPELLDMN = new int[array2.Length];
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j].Length > 0)
			{
				GNFCOGGNDKE.PGNAPELLDMN[j] = int.Parse(array2[j]);
			}
		}
		string[] array3 = AGPGLEMOGIM[3].Split(FOLNGIKNDAM.BBGAPLBKDPF);
		GNFCOGGNDKE.PMFAIGGLPPH = new int[array3.Length];
		for (int k = 0; k < array3.Length; k++)
		{
			if (array3[k].Length > 0)
			{
				GNFCOGGNDKE.PMFAIGGLPPH[k] = int.Parse(array3[k]);
			}
		}
	}
}
