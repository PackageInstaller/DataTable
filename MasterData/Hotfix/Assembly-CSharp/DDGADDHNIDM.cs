using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class DDGADDHNIDM : JNBCJCLLOFI
{
	private bool JPKECEOACCD;

	[CompilerGenerated]
	private ACKAEOJBBJA LOJKNMKOPLM__BackingField;

	[CompilerGenerated]
	private uint IMFPFNLEADM__BackingField;

	[CompilerGenerated]
	private int KIGAFIKBBFM__BackingField;

	public ACKAEOJBBJA AEMIODFJKKJ
	{
		[CompilerGenerated]
		get
		{
			return LOJKNMKOPLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOJKNMKOPLM__BackingField = value;
		}
	}

	public uint BMIIGAFHLBN
	{
		[CompilerGenerated]
		get
		{
			return IMFPFNLEADM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMFPFNLEADM__BackingField = value;
		}
	}

	public int BNFMIPDHKBK
	{
		[CompilerGenerated]
		get
		{
			return KIGAFIKBBFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIGAFIKBBFM__BackingField = value;
		}
	}

	public void DPFICIBAILK(ACKAEOJBBJA FPGEFLMBLHH)
	{
		AEMIODFJKKJ = FPGEFLMBLHH;
	}

	public void FDCHEKJPFDJ(uint ADGAEJOCILH, bool CGPCOKLPMBO)
	{
		BMIIGAFHLBN = ADGAEJOCILH;
		AEMIODFJKKJ?.FDCHEKJPFDJ(CGPCOKLPMBO ? BOKGBPANEEH.Destruction : BOKGBPANEEH.Normal, AMCEBBACCPD.ENone, DDILEODAMJI.ENone, JDJMLAFMMEG: false);
		DMMLJAHGJGA(CGPCOKLPMBO);
	}

	public void BGEOHDGJPOC()
	{
		DMMLJAHGJGA(CGPCOKLPMBO: true);
		AEMIODFJKKJ?.JBGOKIKHMOD();
		Singleton<MessageSystemEx>.Instance.SendMessage(689u, EGFEGPBOOPE);
	}

	public bool NOELFLHBEIF()
	{
		return JPKECEOACCD;
	}

	public void FDCHEKJPFDJ(HNLPGDOLHCK MJCKAFAFJCH)
	{
		BMIIGAFHLBN = MJCKAFAFJCH.PPEDIIKHGLO.JEPIDDBKLIN;
		AEMIODFJKKJ?.FDCHEKJPFDJ(MJCKAFAFJCH.JPOCOLJJIHD ? BOKGBPANEEH.Destruction : BOKGBPANEEH.Normal, AMCEBBACCPD.ENone, DDILEODAMJI.ENone, JDJMLAFMMEG: false);
		DMMLJAHGJGA(MJCKAFAFJCH.JPOCOLJJIHD);
	}

	public void DMMLJAHGJGA(bool CGPCOKLPMBO)
	{
		JPKECEOACCD = CGPCOKLPMBO;
	}

	public DDGADDHNIDM(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, HNFAGCEDGDB CJHBDLIHIOM)
		: base(IHCHOJFOAAJ, CJHBDLIHIOM.JEPIDDBKLIN, CJHBDLIHIOM.KCEAIEALGNN)
	{
		BMIIGAFHLBN = CJHBDLIHIOM.JEPIDDBKLIN;
		BNFMIPDHKBK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.CPJBPFPLICC(BMIIGAFHLBN);
	}
}
