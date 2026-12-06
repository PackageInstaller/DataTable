using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class CCAGAOCHNBE
{
	[CompilerGenerated]
	private sealed class MCJHPNHNBNM
	{
		public int id;

		public CCAGAOCHNBE _003C_003E4__this;

		public MCJHPNHNBNM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void CPNDNLOENBC(float ptc)
		{
			_003C_003E4__this.EHLEGEAKBFL(id, (int)ptc);
		}
	}

	private static readonly int KGICCHCNBHP = 60;

	private readonly DFOIFJAPJLD JPFCMHEDDEJ;

	private readonly List<AMNFKBNDFOA> AFNGPMOHCIG = new List<AMNFKBNDFOA>();

	private static string GKEPLNDONPH(int IHCHOJFOAAJ)
	{
		return IHCHOJFOAAJ switch
		{
			60 => HOMJKCMHFCE.OEFJKLGKDEC(80379), 
			61 => HOMJKCMHFCE.OEFJKLGKDEC(80380), 
			62 => HOMJKCMHFCE.OEFJKLGKDEC(80381), 
			63 => HOMJKCMHFCE.OEFJKLGKDEC(80382), 
			64 => HOMJKCMHFCE.OEFJKLGKDEC(80383), 
			65 => HOMJKCMHFCE.OEFJKLGKDEC(80385), 
			66 => HOMJKCMHFCE.OEFJKLGKDEC(80386), 
			67 => HOMJKCMHFCE.OEFJKLGKDEC(80387), 
			68 => HOMJKCMHFCE.OEFJKLGKDEC(80388), 
			69 => HOMJKCMHFCE.OEFJKLGKDEC(80391), 
			70 => HOMJKCMHFCE.OEFJKLGKDEC(80392), 
			71 => HOMJKCMHFCE.OEFJKLGKDEC(399004), 
			72 => HOMJKCMHFCE.OEFJKLGKDEC(80404), 
			73 => HOMJKCMHFCE.OEFJKLGKDEC(80405), 
			74 => HOMJKCMHFCE.OEFJKLGKDEC(80409), 
			75 => HOMJKCMHFCE.OEFJKLGKDEC(80410), 
			76 => HOMJKCMHFCE.OEFJKLGKDEC(80411), 
			77 => HOMJKCMHFCE.OEFJKLGKDEC(825017), 
			78 => HOMJKCMHFCE.OEFJKLGKDEC(825018), 
			79 => HOMJKCMHFCE.OEFJKLGKDEC(825019), 
			80 => HOMJKCMHFCE.OEFJKLGKDEC(825020), 
			_ => string.Empty, 
		};
	}

	public void PCPEGGNLDLG()
	{
		bool flag = Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM(PLKEMDLEAEJ.All);
		for (int i = 0; i < AFNGPMOHCIG.Count; i++)
		{
			AMNFKBNDFOA aMNFKBNDFOA = AFNGPMOHCIG.get_Item(i);
			if (aMNFKBNDFOA.JMMIOGKNOAD != null)
			{
				aMNFKBNDFOA.JMMIOGKNOAD.IMBDBDFDNLH = (Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM((PLKEMDLEAEJ)(aMNFKBNDFOA.BJHIGAPDGBP - 60)) ? 1 : 0);
				aMNFKBNDFOA.IKIPLOOJEAF = (aMNFKBNDFOA.BJHIGAPDGBP == 60) | flag;
			}
		}
	}

	private void EHLEGEAKBFL(int IHCHOJFOAAJ, int IMBDBDFDNLH)
	{
		bool lNNJAJPDCIK = IMBDBDFDNLH == 1;
		Singleton<EDKIFPKEJCF>.Instance.ONJKDLINMNM((PLKEMDLEAEJ)(IHCHOJFOAAJ - 60), lNNJAJPDCIK);
		Singleton<EDKIFPKEJCF>.Instance.HHHJIEFHFPB();
		Singleton<EDKIFPKEJCF>.Instance.LMNOLKGBGCE();
		if (IHCHOJFOAAJ == 60)
		{
			PCPEGGNLDLG();
			JPFCMHEDDEJ.LHJOGKCFBBF();
		}
		if (IHCHOJFOAAJ == 71 || IHCHOJFOAAJ == 60)
		{
			Singleton<BJMKLHLNMJL>.Instance.NGNMNNJEEIP();
			Singleton<MessageSystemEx>.Instance.SendMessage(1608u, null);
		}
	}

	public void LCDPGLOIAGK(List<AMNFKBNDFOA> PIDKCNDGKEF, uint DONIJOKCEHD)
	{
		AFNGPMOHCIG.Clear();
		PIDKCNDGKEF.Add(AMNFKBNDFOA.LFCAACDEBMK(HOMJKCMHFCE.OEFJKLGKDEC(80377), DONIJOKCEHD));
		for (int i = KGICCHCNBHP; i <= MIPGMOJKKFA.HLBGCJFMJCK; i++)
		{
			MCJHPNHNBNM CS_0024_003C_003E8__locals6 = new MCJHPNHNBNM();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.id = i;
			AMNFKBNDFOA item = AMNFKBNDFOA.CMBOBBAAMAE(new MIPGMOJKKFA.GJLHJGOCJNJ
			{
				IHCHOJFOAAJ = CS_0024_003C_003E8__locals6.id,
				PAPJDGEPNMB = 2,
				FGNENDIPBHM = (float ptc) =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.EHLEGEAKBFL(CS_0024_003C_003E8__locals6.id, (int)ptc);
				},
				JPFCMHEDDEJ = new List<string>
				{
					HOMJKCMHFCE.OEFJKLGKDEC(80390),
					HOMJKCMHFCE.OEFJKLGKDEC(80389)
				},
				IMBDBDFDNLH = (Singleton<EDKIFPKEJCF>.Instance.OLAHHGMIAMM((PLKEMDLEAEJ)(i - 60)) ? 1 : 0),
				LOFOELMBDBM = GKEPLNDONPH(CS_0024_003C_003E8__locals6.id)
			}, i > 60);
			AFNGPMOHCIG.Add(item);
			PIDKCNDGKEF.Add(item);
		}
		PCPEGGNLDLG();
	}

	public CCAGAOCHNBE(DFOIFJAPJLD JPFCMHEDDEJ)
	{
		this.JPFCMHEDDEJ = JPFCMHEDDEJ;
	}
}
