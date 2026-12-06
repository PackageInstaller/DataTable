using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class HGMFEIEDOKA
{
	public uint AEBGIGLHENM;

	public uint IOFBOFCAMEM;

	public int MLCNICPDMMA;

	public AOKOAENIODH HNOBDDMAMNP;

	public OMIONEBGOJB AAPHKFHNEPB;

	public MKHGICGKFKH NLCEOGLCJCH;

	[CompilerGenerated]
	private int LOCHEKIGDCP__BackingField;

	public uint BJHIGAPDGBP => AEBGIGLHENM;

	public int NAEJIDJEDKH
	{
		[CompilerGenerated]
		get
		{
			return LOCHEKIGDCP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOCHEKIGDCP__BackingField = value;
		}
	}

	public GDFEHAAFFIP GCPILAHJJLL()
	{
		return Singleton<FOPPEEBGHKL>.Instance.LIKDBGDOEIO(IOFBOFCAMEM);
	}

	public void EFNODPDPDBH(int DEFOAMHMDLH)
	{
		NAEJIDJEDKH = DEFOAMHMDLH;
	}

	public HGMFEIEDOKA(uint IHCHOJFOAAJ, uint AIEFGODBHDD, int CJLEIJCNHFO)
	{
		AEBGIGLHENM = IHCHOJFOAAJ;
		IOFBOFCAMEM = AIEFGODBHDD;
		HNOBDDMAMNP = LKPKEOCIFAI.NEEDPLDMGCG.GetDataById(IHCHOJFOAAJ);
		AAPHKFHNEPB = LKPKEOCIFAI.DPDEIFLOINK.GetDataById(HNOBDDMAMNP.LOAHMCHNFJN);
		NLCEOGLCJCH = AAPHKFHNEPB.PAPJDGEPNMB;
		MLCNICPDMMA = CJLEIJCNHFO;
		NAEJIDJEDKH = -1;
	}

	public bool ANCLLGMIGPE()
	{
		if (NAEJIDJEDKH < 0)
		{
			return false;
		}
		switch (NLCEOGLCJCH)
		{
		case MKHGICGKFKH.None:
			return true;
		case MKHGICGKFKH.EsTargetEnemyKill:
		case MKHGICGKFKH.EsTargetItemGet:
		case MKHGICGKFKH.EsTargetInteractSuccess:
		case MKHGICGKFKH.EsTargetItemSubmit:
		case MKHGICGKFKH.EsTargetInteractiveState:
		case MKHGICGKFKH.EsTargetEnemyGroupAllDead:
		case MKHGICGKFKH.EsTargetNpcInteraction:
			return NAEJIDJEDKH >= AAPHKFHNEPB.CCFNJIAIHMB;
		case MKHGICGKFKH.EsTargetPositionIn:
			return NAEJIDJEDKH >= 1;
		default:
			Debug.LogWarning($"ESQuestTargetData: 未知的任务目标类型，id={AEBGIGLHENM}, type={NLCEOGLCJCH}");
			return NAEJIDJEDKH >= AAPHKFHNEPB.CCFNJIAIHMB;
		}
	}
}
