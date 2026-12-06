using System;

public class HAFHLDCAIKB : HCJBDCOCNMO
{
	public MINEPBMKGEL GNFCOGGNDKE;

	public HAFHLDCAIKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		GNFCOGGNDKE.GCOIBHGFMOC();
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		GNFCOGGNDKE = default;
		NLCEOGLCJCH = AGPGLEMOGIM[0].CDDOOMEOCPC<PJMGLJMCBAL>();
		HJJAGOCGLJB = BELBFACBIAH;
		OIHOGHDOJED = 0;
		GNFCOGGNDKE.KBNKFGLPKGM = int.Parse(AGPGLEMOGIM[1]);
		GNFCOGGNDKE.NFFKJPBFJEF = ulong.Parse(AGPGLEMOGIM[2]);
		if (string.IsNullOrEmpty(AGPGLEMOGIM[3]))
		{
			GNFCOGGNDKE.DOCNJLCGCPJ = Array.Empty<int>();
		}
		else
		{
			string[] array = AGPGLEMOGIM[3].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			GNFCOGGNDKE.DOCNJLCGCPJ = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length > 0)
				{
					GNFCOGGNDKE.DOCNJLCGCPJ[i] = int.Parse(array[i]);
				}
			}
		}
		if (string.IsNullOrEmpty(AGPGLEMOGIM[4]))
		{
			GNFCOGGNDKE.FJJMEGJIIOG = Array.Empty<int>();
		}
		else
		{
			string[] array2 = AGPGLEMOGIM[4].Split(FOLNGIKNDAM.BBGAPLBKDPF);
			GNFCOGGNDKE.FJJMEGJIIOG = new int[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				if (array2[j].Length > 0)
				{
					GNFCOGGNDKE.FJJMEGJIIOG[j] = int.Parse(array2[j]);
				}
			}
		}
		if (AGPGLEMOGIM.Length > 5)
		{
			GNFCOGGNDKE.KGNHMMBIPBI = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[5].BBIDCLOJABF());
		}
	}
}
