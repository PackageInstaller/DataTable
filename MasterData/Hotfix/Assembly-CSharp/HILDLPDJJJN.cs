using System.Runtime.CompilerServices;
using CommonFrameWork;
using ProtoCsmsg;
using UnityEngine;

public class HILDLPDJJJN : NPJHBDMNFLC
{
	private StageOther NPDEIBECEIN;

	private uint GNMEAMLADBP;

	private bool KENDHBLOKBB;

	[CompilerGenerated]
	private readonly uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private readonly uint MLJJMNGIDJM__BackingField;

	public uint PHFCPKNENHD => NPDEIBECEIN.WorldBoss.PHFCPKNENHD;

	public uint KPHCPDGPJBC => NPDEIBECEIN.WorldBoss.KPHCPDGPJBC;

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
	}

	public uint NEHAAJCANMG
	{
		[CompilerGenerated]
		get
		{
			return MLJJMNGIDJM__BackingField;
		}
	}

	public HILDLPDJJJN(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		NPDEIBECEIN = IAFDJEGAPCB.CBPPBBIJIFP<StageOther>("StageOther");
		KENDHBLOKBB = IAFDJEGAPCB.CBPPBBIJIFP<bool>("TestMode");
		KBJKMABMGCE__BackingField = IAFDJEGAPCB.CBPPBBIJIFP<uint>("WorldBossGunId");
		MLJJMNGIDJM__BackingField = IAFDJEGAPCB.CBPPBBIJIFP<uint>("WorldBossSeasonId");
		GNMEAMLADBP = DMLAAAJAFLL.BJHIGAPDGBP;
	}

	private void FHCPHPNNBPC()
	{
		if (PLIAKPIMEOB != null && BPGBGHNBPBI != null && BPGBGHNBPBI.WorldBoss != null)
		{
			LEADNIFHFPD.FKNAHMKGDBC(PLIAKPIMEOB.PAPJDGEPNMB, BPGBGHNBPBI.WorldBoss.KPHCPDGPJBC);
		}
	}

	protected override void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FHCPHPNNBPC();
		base.KPGMIPEDLLD(IHIJNGMLPPK);
	}

	protected override void IHNICLNKPGL()
	{
		Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PLIAKPIMEOB.IHCHOJFOAAJ, KENDHBLOKBB, NPDEIBECEIN);
	}

	protected override void ECPMPKNEJGB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FHCPHPNNBPC();
		base.ECPMPKNEJGB(DKMPBDOFJNA);
	}
}
