using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class OKKDOICKDMO : BFBGKPLCHHB
{
	private Vector3 FCBMCBAMOAG;

	private string KBNIMJEFHLC;

	public override void Start()
	{
		base.Start();
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(221040u, CLOEALKFFOF, GFKBKBMMPCO.IFNOJDHHMIP);
		dNJBEJGCEKM.HPBNKJPDKIC("SkillMoveDir", (object)FCBMCBAMOAG);
		dNJBEJGCEKM.HPBNKJPDKIC("CameraArgs", (object)GFKBKBMMPCO.DGFKBOADKAA);
		Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		LFPPIPOANDF.CIAEDPEJOJI("StartRotate");
		LFPPIPOANDF.Update();
	}

	private void CIAEDPEJOJI()
	{
		float iMBDBDFDNLH = GLOHNDDICHG.OEOEOIIONHD(JOPHHGNACBO.KEDKDBNFCJF, FCBMCBAMOAG);
		LFPPIPOANDF.MGHDDJJGMBG("_TurnAngle", iMBDBDFDNLH);
		LFPPIPOANDF.CIAEDPEJOJI("RunStartEffect");
		LFPPIPOANDF.Update();
		LFPPIPOANDF.EHMDJBPDNHP("RunStartEffect");
		LFPPIPOANDF.MGHDDJJGMBG("RunTurnAngle", 0f);
	}

	protected override bool Update()
	{
		if (NFAHIIDBCIJ(KBNIMJEFHLC))
		{
			CIAEDPEJOJI();
			return true;
		}
		if (LCKAMNFPNGG(DAGOOPKAJFH))
		{
			CIAEDPEJOJI();
			Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {GetType()} 状态异常.预期进入{KBNIMJEFHLC}状态 当前信息 {LFPPIPOANDF}");
			return true;
		}
		return false;
	}

	public override void DEOLKPJOOIJ()
	{
		base.DEOLKPJOOIJ();
		LFPPIPOANDF.EHMDJBPDNHP("RunStartEffect");
		LFPPIPOANDF.MGHDDJJGMBG("RunTurnAngle", 0f);
		LFPPIPOANDF.Update();
	}

	public OKKDOICKDMO(FOLIEOFGDCF ENIPNLNMCMH, Vector3 KJHBGFCCFCE, AAONPFIMGLM MABCKMJCDCD)
		: base(ENIPNLNMCMH, MABCKMJCDCD)
	{
		FCBMCBAMOAG = KJHBGFCCFCE;
		switch (LFPPIPOANDF.ALABHKJBHIF("_LastStatus"))
		{
		case 1:
			KBNIMJEFHLC = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverRunStart.ToString();
			break;
		case 2:
			KBNIMJEFHLC = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverRunStart.ToString();
			break;
		default:
			KBNIMJEFHLC = EGKLCIMIGDP.NCKJMBBKBOL.RunStart.ToString();
			break;
		}
	}
}
