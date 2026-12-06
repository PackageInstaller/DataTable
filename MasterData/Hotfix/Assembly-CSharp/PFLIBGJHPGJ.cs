using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PFLIBGJHPGJ : BFBGKPLCHHB
{
	private Vector3 FCBMCBAMOAG;

	private string KBNIMJEFHLC = EGKLCIMIGDP.NCKJMBBKBOL.WalkStartTurn.ToString();

	private bool MBGNONBOINM;

	private bool DMDGGAMDPHA;

	public override void Start()
	{
		base.Start();
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(221040u, CLOEALKFFOF, GFKBKBMMPCO.IFNOJDHHMIP);
		dNJBEJGCEKM.HPBNKJPDKIC("SkillMoveDir", (object)FCBMCBAMOAG);
		dNJBEJGCEKM.HPBNKJPDKIC("CameraArgs", (object)GFKBKBMMPCO.DGFKBOADKAA);
		Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		LFPPIPOANDF.CIAEDPEJOJI("WalkStartRotate");
		LFPPIPOANDF.Update();
	}

	public PFLIBGJHPGJ(FOLIEOFGDCF ENIPNLNMCMH, Vector3 KJHBGFCCFCE, AAONPFIMGLM MABCKMJCDCD)
		: base(ENIPNLNMCMH, MABCKMJCDCD)
	{
		FCBMCBAMOAG = KJHBGFCCFCE;
		DMDGGAMDPHA = false;
	}

	public override void DEOLKPJOOIJ()
	{
		base.DEOLKPJOOIJ();
		LFPPIPOANDF.EHMDJBPDNHP("WalkStartRotate");
		LFPPIPOANDF.Update();
	}

	protected override bool Update()
	{
		if (!DMDGGAMDPHA)
		{
			if (NFAHIIDBCIJ(KBNIMJEFHLC))
			{
				DMDGGAMDPHA = true;
			}
			else if (LCKAMNFPNGG(DAGOOPKAJFH))
			{
				Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {GetType()} 状态异常.预期进入{KBNIMJEFHLC}状态 当前信息 {LFPPIPOANDF}");
				DMDGGAMDPHA = true;
			}
			if (DMDGGAMDPHA)
			{
				float iMBDBDFDNLH = GLOHNDDICHG.OEOEOIIONHD(JOPHHGNACBO.KEDKDBNFCJF, FCBMCBAMOAG);
				LFPPIPOANDF.MGHDDJJGMBG("_TurnAngle", iMBDBDFDNLH);
			}
			return false;
		}
		return !NFAHIIDBCIJ(KBNIMJEFHLC);
	}

	public override bool AMCHCGGPHAC(float GDNJPCENNJF)
	{
		if (LFPPIPOANDF.MJHNAKGINED(KBNIMJEFHLC))
		{
			return PIEIHFHJEPA(GDNJPCENNJF);
		}
		return false;
	}
}
