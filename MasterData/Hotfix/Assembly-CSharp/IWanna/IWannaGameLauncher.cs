using System;
using CommonFrameWork;

namespace IWanna;

[Serializable]
public class IWannaGameLauncher
{
	private IWannaStage mStartStage;

	private GameWorld mGameWorld;

	public static IWannaGameLauncher Instance;

	private BCEJMPBBNAB Bridge;

	private IWannaGameSave GameSave;

	public IWannaStage Stage => mStartStage;

	public void HFAMEIABOFL(IWannaStage ILNNHDBMNMF)
	{
		mStartStage = ILNNHDBMNMF;
	}

	public void HBGHGKJEBNF(bool FBGAJJKBFBK, Action NBMEINEPCOJ = null, Action AKLFEFENDJA = null, PLKNBCMFIPE.DBBDMJHGHCK MOCNOCHBIGD = PLKNBCMFIPE.DBBDMJHGHCK.Default)
	{
		if (FBGAJJKBFBK)
		{
			BCEJMPBBNAB.IMEHFOJFKKB.IFEGFFBNLGJ(3u);
			BCEJMPBBNAB.IMEHFOJFKKB.ECDHPKPEJLA(OMLFDMBPECE: false);
		}
		else
		{
			BCEJMPBBNAB.IMEHFOJFKKB.IFEGFFBNLGJ(4u);
		}
		BCEJMPBBNAB.IMEHFOJFKKB.JGJHDKEPGHE();
		OMHFLFCDAJI(NBMEINEPCOJ, AKLFEFENDJA, CNGDKBAHIJF: true, MOCNOCHBIGD);
	}

	public void KBECHKOOGKI(uint OHGEKFONHHP)
	{
		Instance = this;
		mGameWorld = GameWorld.JPMJBDBCNOO();
		mGameWorld.HHBGOHMOGNK(new JALNGJCIDDI());
		Bridge = new BCEJMPBBNAB();
		Bridge.LPGHBBNLIFA();
		GameSave = new IWannaGameSave();
		GameSave.LPGHBBNLIFA(OHGEKFONHHP);
		Bridge.JGJHDKEPGHE();
	}

	public IWannaGameLauncher()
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

	public void OMHFLFCDAJI(Action NBMEINEPCOJ = null, Action AKLFEFENDJA = null, bool CNGDKBAHIJF = false, PLKNBCMFIPE.DBBDMJHGHCK MOCNOCHBIGD = PLKNBCMFIPE.DBBDMJHGHCK.Default)
	{
		PLKNBCMFIPE.KIOMHMGBHLJ(NBMEINEPCOJ, AKLFEFENDJA, CNGDKBAHIJF, MOCNOCHBIGD).DGFCIHCNDKP();
	}

	public void OLFGIFGBBLJ()
	{
		Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(LODPNJFOIBN.UIPlatformLoadingPanel, KLPOLAPCBLG: false);
		Instance = null;
	}

	public void NPLKMDMMOAF()
	{
	}
}
