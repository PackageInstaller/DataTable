using System.Runtime.CompilerServices;

public class EBIOPCOGKMC
{
	private uint FDPAMIGNPFC;

	private OOEDOMCFFAM LPLIOKIMENJ;

	private KDBMMHFJHPO GFEPGFCNHGG;

	[CompilerGenerated]
	private readonly uint KMFDFGCLFKL__BackingField;

	public uint LCGJGHODNLB => FDPAMIGNPFC;

	public OOEDOMCFFAM JKBFIAPPDKF => LPLIOKIMENJ;

	public uint NBEKPNOJLFO
	{
		get
		{
			if (GFEPGFCNHGG != null)
			{
				return GFEPGFCNHGG.BBJNAOOGEPD;
			}
			return 0u;
		}
	}

	public uint FENBAALOJCE
	{
		get
		{
			if (GFEPGFCNHGG != null)
			{
				return GFEPGFCNHGG.KPADBLELODA;
			}
			return 0u;
		}
	}

	public uint HJAMBANEMFE
	{
		[CompilerGenerated]
		get
		{
			return KMFDFGCLFKL__BackingField;
		}
	}

	public DPAAPGDMIKK KANONCMHDLH()
	{
		return DPAAPGDMIKK.HOHCDIKOPPK(LCGJGHODNLB, HJAMBANEMFE);
	}

	public EBIOPCOGKMC(uint JACONMNICNN, uint JFFCBKFJCGF, bool GNBPJLNCKHF = false)
	{
		FDPAMIGNPFC = JACONMNICNN;
		LPLIOKIMENJ = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(FDPAMIGNPFC, ignoreEmpty: true);
		if (LPLIOKIMENJ != null)
		{
			uint num = LPLIOKIMENJ.DHHOFLAJEIH;
			if (GNBPJLNCKHF)
			{
				num = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(LPLIOKIMENJ.DHHOFLAJEIH)?.HBEGGIDJPLC?.BJHIGAPDGBP ?? LPLIOKIMENJ.DHHOFLAJEIH;
			}
			GFEPGFCNHGG = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(num);
		}
		KMFDFGCLFKL__BackingField = JFFCBKFJCGF;
	}
}
