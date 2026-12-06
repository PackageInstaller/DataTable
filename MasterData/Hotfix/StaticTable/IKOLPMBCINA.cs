using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class IKOLPMBCINA : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct MBAELNNNALN
	{
		public int index;

		public string[] argContent;
	}

	[CompilerGenerated]
	private int PFMEHBDLKDO__BackingField;

	[CompilerGenerated]
	private PPDNHDBFLLD CHIOPIFKIPH__BackingField;

	[CompilerGenerated]
	private OPGMFBFDJNC[] JIOIAEFCPNH__BackingField;

	[CompilerGenerated]
	private string NNIKDAEFKAC__BackingField;

	[CompilerGenerated]
	private int MEDCBNBNKBJ__BackingField;

	[CompilerGenerated]
	private AKOPEHJABGH IBIMJMAHNND__BackingField;

	[CompilerGenerated]
	private uint GHNABMBPCGI__BackingField;

	[CompilerGenerated]
	private int LLDJHGPDLLH__BackingField;

	public int MHHLKDKAEBA;

	public string NBCMJLEKOON;

	public int CGFGGEJIMMH
	{
		[CompilerGenerated]
		get
		{
			return PFMEHBDLKDO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PFMEHBDLKDO__BackingField = value;
		}
	}

	public PPDNHDBFLLD PPDNHDBFLLD
	{
		[CompilerGenerated]
		get
		{
			return CHIOPIFKIPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CHIOPIFKIPH__BackingField = value;
		}
	}

	public OPGMFBFDJNC[] GPCDPIAALKL
	{
		[CompilerGenerated]
		get
		{
			return JIOIAEFCPNH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JIOIAEFCPNH__BackingField = value;
		}
	}

	public string CAOCBGJGEKN
	{
		[CompilerGenerated]
		get
		{
			return NNIKDAEFKAC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NNIKDAEFKAC__BackingField = value;
		}
	}

	public int ECPHDCOPOIK
	{
		[CompilerGenerated]
		get
		{
			return MEDCBNBNKBJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MEDCBNBNKBJ__BackingField = value;
		}
	}

	public AKOPEHJABGH JFJCEDDDILD
	{
		[CompilerGenerated]
		get
		{
			return IBIMJMAHNND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IBIMJMAHNND__BackingField = value;
		}
	}

	public uint EJNJEKKMDMC
	{
		[CompilerGenerated]
		get
		{
			return GHNABMBPCGI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GHNABMBPCGI__BackingField = value;
		}
	}

	public int JNEFPJIHBAO
	{
		[CompilerGenerated]
		get
		{
			return LLDJHGPDLLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLDJHGPDLLH__BackingField = value;
		}
	}

	public IKOLPMBCINA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[CompilerGenerated]
	internal static string AIHGFICBLGI(ref MBAELNNNALN P_0)
	{
		if (P_0.index < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.index++];
		}
		return string.Empty;
	}

	public static OPGMFBFDJNC[] AOFCOLEDJDP(string HAEONLIFLGJ)
	{
		if (!string.IsNullOrEmpty(HAEONLIFLGJ))
		{
			string[] array = HAEONLIFLGJ.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length >= 1)
			{
				OPGMFBFDJNC[] array2 = new OPGMFBFDJNC[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					string[] array3 = array[i].TrimStart('[').TrimEnd(']').Split(FOLNGIKNDAM.JCPGMGCIBNJ);
					if (array3.Length == 2)
					{
						OPGMFBFDJNC oPGMFBFDJNC = KCHFIIMIFLP(array3[0], array3[1]);
						if (oPGMFBFDJNC != null)
						{
							array2[i] = oPGMFBFDJNC;
						}
					}
				}
				return array2;
			}
		}
		return Array.Empty<OPGMFBFDJNC>();
	}

	public static IKOLPMBCINA CPHAJOBJLKL(int DFPDKBMDPAK, PPDNHDBFLLD MIEDEBMLGDC, OPGMFBFDJNC[] HAEONLIFLGJ, string IJNPBGBNMII, int OELLPPEOGOG, AKOPEHJABGH MIMFAGADODM)
	{
		return new IKOLPMBCINA
		{
			CGFGGEJIMMH = DFPDKBMDPAK,
			PPDNHDBFLLD = MIEDEBMLGDC,
			GPCDPIAALKL = HAEONLIFLGJ,
			CAOCBGJGEKN = IJNPBGBNMII,
			ECPHDCOPOIK = OELLPPEOGOG,
			JFJCEDDDILD = MIMFAGADODM
		};
	}

	private static OPGMFBFDJNC KCHFIIMIFLP(string HOIEODCALBN, string IKDGIHMIINP)
	{
		string[] array = HOIEODCALBN.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (array.Length != 2)
		{
			NKPCJIMOOLG.HCACLDKOOCC("生成掩体的 Node 子信息错误：" + HOIEODCALBN);
			return null;
		}
		string[] array2 = IKDGIHMIINP.Split(FOLNGIKNDAM.GLJPJKMCGDD);
		if (array2.Length != 4)
		{
			NKPCJIMOOLG.HCACLDKOOCC("生成掩体的 Edge 子信息错误：" + IKDGIHMIINP);
			return null;
		}
		OPGMFBFDJNC oPGMFBFDJNC = new OPGMFBFDJNC();
		oPGMFBFDJNC.FFIBPHOMJGB = short.Parse(array[0]);
		oPGMFBFDJNC.OBMPDLACAKK = short.Parse(array[1]);
		oPGMFBFDJNC.HKCOCHLJKFH = new int[4]
		{
			int.Parse(array2[0]),
			int.Parse(array2[1]),
			int.Parse(array2[2]),
			int.Parse(array2[3])
		};
		OPGMFBFDJNC oPGMFBFDJNC2 = oPGMFBFDJNC;
		int[] hKCOCHLJKFH = oPGMFBFDJNC2.HKCOCHLJKFH;
		foreach (int num in hKCOCHLJKFH)
		{
			oPGMFBFDJNC2.OILDFIKKJBG += ((num == 1) ? 1 : 0);
		}
		if (oPGMFBFDJNC2.OILDFIKKJBG == 4)
		{
			oPGMFBFDJNC2.OILDFIKKJBG = 1;
		}
		return oPGMFBFDJNC2;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		MBAELNNNALN mBAELNNNALN = default;
		mBAELNNNALN.argContent = AGPGLEMOGIM;
		mBAELNNNALN.index = 1;
		base.MHNDHHHNDFB(mBAELNNNALN.argContent, BELBFACBIAH);
		CGFGGEJIMMH = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AIHGFICBLGI(ref mBAELNNNALN).BBIDCLOJABF());
		PPDNHDBFLLD = AIHGFICBLGI(ref mBAELNNNALN).CDDOOMEOCPC<PPDNHDBFLLD>();
		GPCDPIAALKL = AOFCOLEDJDP(AIHGFICBLGI(ref mBAELNNNALN));
		CAOCBGJGEKN = AIHGFICBLGI(ref mBAELNNNALN);
		ECPHDCOPOIK = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AIHGFICBLGI(ref mBAELNNNALN).BBIDCLOJABF());
		JFJCEDDDILD = AIHGFICBLGI(ref mBAELNNNALN).CDDOOMEOCPC<AKOPEHJABGH>();
		JNEFPJIHBAO = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AIHGFICBLGI(ref mBAELNNNALN).BBIDCLOJABF());
		MHHLKDKAEBA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AIHGFICBLGI(ref mBAELNNNALN).BBIDCLOJABF());
		NBCMJLEKOON = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AIHGFICBLGI(ref mBAELNNNALN).BBIDCLOJABF());
	}
}
