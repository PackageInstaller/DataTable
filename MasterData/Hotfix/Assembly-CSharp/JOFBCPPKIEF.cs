using System;
using System.Runtime.CompilerServices;

public sealed class JOFBCPPKIEF
{
	public static readonly JOFBCPPKIEF IMEHFOJFKKB = new JOFBCPPKIEF();

	[CompilerGenerated]
	private BMGKFEAFHMN EHDCMBGGBOA__BackingField;

	[CompilerGenerated]
	private IAFBHCLJLMJ NFCDLJDJFDG__BackingField;

	[CompilerGenerated]
	private AFCGFOIOHDA CLJDIKNJJOJ__BackingField;

	[CompilerGenerated]
	private AMPFPDBOBKN DBFNLHCAKKJ__BackingField;

	[CompilerGenerated]
	private PAHJOIAJDPK IKFMEMOCHIO__BackingField;

	[CompilerGenerated]
	private ICGLLALGJHK KDEGJAKIKJE__BackingField;

	public BMGKFEAFHMN CMBHBJJEGFM
	{
		[CompilerGenerated]
		get
		{
			return EHDCMBGGBOA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHDCMBGGBOA__BackingField = value;
		}
	}

	public IAFBHCLJLMJ CMLCGNBEPAD
	{
		[CompilerGenerated]
		get
		{
			return NFCDLJDJFDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NFCDLJDJFDG__BackingField = value;
		}
	}

	public AFCGFOIOHDA MICGBNKMJKE
	{
		[CompilerGenerated]
		get
		{
			return CLJDIKNJJOJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CLJDIKNJJOJ__BackingField = value;
		}
	}

	public AMPFPDBOBKN JMNPCDMKOOI
	{
		[CompilerGenerated]
		get
		{
			return DBFNLHCAKKJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBFNLHCAKKJ__BackingField = value;
		}
	}

	public PAHJOIAJDPK MBCCGBJCCKM
	{
		[CompilerGenerated]
		get
		{
			return IKFMEMOCHIO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKFMEMOCHIO__BackingField = value;
		}
	}

	public ICGLLALGJHK HPNPFLMJFMH
	{
		[CompilerGenerated]
		get
		{
			return KDEGJAKIKJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDEGJAKIKJE__BackingField = value;
		}
	}

	public COOLCLKCIHO CDGPMDLIMEO => COOLCLKCIHO.IMEHFOJFKKB;

	public void FJCLBCNJKKF(uint BELEJMIPJMO, string AJNPHCGIAKE, string DMLAAAJAFLL, bool BOAGOHBBDAA)
	{
		if (string.IsNullOrEmpty(AJNPHCGIAKE))
		{
			JMNPCDMKOOI.JKJNKFEFBEJ(BELEJMIPJMO, AJNPHCGIAKE, DMLAAAJAFLL, BOAGOHBBDAA);
		}
		else if (AJNPHCGIAKE.StartsWith("ani.", StringComparison.Ordinal) || AJNPHCGIAKE.StartsWith("fsm.", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "run.evt", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "move.anim", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "move.branch", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "turn.seg", StringComparison.Ordinal) || string.Equals(AJNPHCGIAKE, "turn.segEnd", StringComparison.Ordinal))
		{
			MBCCGBJCCKM.JKJNKFEFBEJ(BELEJMIPJMO, AJNPHCGIAKE, DMLAAAJAFLL, BOAGOHBBDAA);
		}
		else if (AJNPHCGIAKE.StartsWith("move.", StringComparison.Ordinal))
		{
			HPNPFLMJFMH.JKJNKFEFBEJ(BELEJMIPJMO, AJNPHCGIAKE, DMLAAAJAFLL, BOAGOHBBDAA);
		}
		else if (AJNPHCGIAKE.StartsWith("bt.", StringComparison.Ordinal))
		{
			COOLCLKCIHO.IMEHFOJFKKB.CFAGEAGKLIM(BELEJMIPJMO, BHOCEFCGHKB.Decision, CIMGEFIEKLF.TurnMoveProbe, AJNPHCGIAKE, DMLAAAJAFLL, BOAGOHBBDAA ? CGAGGOOPBHF.Warning : CGAGGOOPBHF.Info);
		}
		else
		{
			JMNPCDMKOOI.JKJNKFEFBEJ(BELEJMIPJMO, AJNPHCGIAKE, DMLAAAJAFLL, BOAGOHBBDAA);
		}
	}

	private JOFBCPPKIEF()
	{
		CMLCGNBEPAD = new IAFBHCLJLMJ(new NGPJNLGKCKG());
		MICGBNKMJKE = new AFCGFOIOHDA(new MHMHFLIPFFC());
		JMNPCDMKOOI = new AMPFPDBOBKN(new GAOAIPNKFLK());
		MBCCGBJCCKM = new PAHJOIAJDPK(new AHEOKJHDBFF());
		HPNPFLMJFMH = new ICGLLALGJHK(new DPFOAJKEAPN());
		CMBHBJJEGFM = new BMGKFEAFHMN(new PNIFGICNBDJ(CMLCGNBEPAD, MICGBNKMJKE));
	}
}
