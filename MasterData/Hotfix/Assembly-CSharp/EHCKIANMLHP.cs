using System.Runtime.CompilerServices;
using CommonFrameWork;

public class EHCKIANMLHP
{
	[CompilerGenerated]
	private uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private int IGPCFGLEFOE__BackingField;

	[CompilerGenerated]
	private OIJFLKHENML FABBNOFIIHG__BackingField;

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHMKNKEHHPN__BackingField = value;
		}
	}

	public int DLNMMODBIIJ
	{
		[CompilerGenerated]
		get
		{
			return IGPCFGLEFOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGPCFGLEFOE__BackingField = value;
		}
	}

	public OIJFLKHENML PLNOKHGIEKN
	{
		[CompilerGenerated]
		get
		{
			return FABBNOFIIHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FABBNOFIIHG__BackingField = value;
		}
	}

	public bool BGGEFGGENIO => string.IsNullOrEmpty(PLNOKHGIEKN.LOJFGIKBHAF);

	public void GGMBBFPLMHH(int INBEPFFJIJG)
	{
		DLNMMODBIIJ = INBEPFFJIJG;
	}

	public bool JCEFHCDAINC(uint OCFOPBKDHDE)
	{
		if (PLNOKHGIEKN.IHCHOJFOAAJ != LKPKEOCIFAI.HJEOEEHIBHG.DICKKNLHLFO)
		{
			return false;
		}
		if (Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(OCFOPBKDHDE).ANDKGHBJPCN)
		{
			return false;
		}
		return true;
	}

	public EHCKIANMLHP(BBIPLPPPFFN OIAPNLFMIFI)
	{
		HFECNFHCGGM = OIAPNLFMIFI.CICBJAGANKJ;
		GGMBBFPLMHH(OIAPNLFMIFI.KPLBBCMGMKJ);
		LIFPHPNPADC(HFECNFHCGGM);
	}

	private void LIFPHPNPADC(uint GHOANJEJADK)
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(GHOANJEJADK);
		if (oIJFLKHENML != null)
		{
			PLNOKHGIEKN = oIJFLKHENML;
		}
	}
}
