using ProtoCsmsg;
using UnityEngine;

public class IOPFGAFMMPO : NPJHBDMNFLC
{
	private uint IBKIJJMJFDA;

	private uint ANCNOBJHBNL;

	public uint FHIJJKLFAHG => IBKIJJMJFDA;

	public uint NNBEKCIJEKK => ANCNOBJHBNL;

	public IOPFGAFMMPO(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		StageOther stageOther = IAFDJEGAPCB.CBPPBBIJIFP<StageOther>("StageOther");
		if (stageOther != null && stageOther.Score != null)
		{
			IBKIJJMJFDA = stageOther.Score.FHIJJKLFAHG;
			ANCNOBJHBNL = stageOther.Score.NDCNCJIHOED;
		}
		else
		{
			Debug.LogError("EventScoreBattleStage StageData Error");
		}
	}

	protected override void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LEADNIFHFPD.FKNAHMKGDBC(PLIAKPIMEOB.PAPJDGEPNMB, NNBEKCIJEKK);
		base.KPGMIPEDLLD(IHIJNGMLPPK);
	}
}
