using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class HCPMOJKAJKN : BFBGKPLCHHB
{
	private string MADJPLMNLGC = EGKLCIMIGDP.NCKJMBBKBOL.WalkLoop.ToString();

	private Vector3 FEBEOGLHKPA;

	public override void DEOLKPJOOIJ()
	{
		base.DEOLKPJOOIJ();
		LFPPIPOANDF.EHMDJBPDNHP("WalkStart");
		LFPPIPOANDF.Update();
	}

	public override void Start()
	{
		base.Start();
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(221040u, CLOEALKFFOF, GFKBKBMMPCO.IFNOJDHHMIP);
		dNJBEJGCEKM.HPBNKJPDKIC("SkillMoveDir", (object)FEBEOGLHKPA);
		dNJBEJGCEKM.HPBNKJPDKIC("CameraArgs", (object)GFKBKBMMPCO.DGFKBOADKAA);
		Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM);
		LFPPIPOANDF.CIAEDPEJOJI("WalkStart");
	}

	protected override bool Update()
	{
		if (NFAHIIDBCIJ(MADJPLMNLGC))
		{
			return true;
		}
		if (LCKAMNFPNGG(DAGOOPKAJFH))
		{
			Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {GetType()} 状态异常.预期进入{MADJPLMNLGC}状态 当前信息 {LFPPIPOANDF}");
			return true;
		}
		return false;
	}

	public HCPMOJKAJKN(FOLIEOFGDCF ENIPNLNMCMH, AAONPFIMGLM MABCKMJCDCD, Vector3 NFCIPBMPPDE)
		: base(ENIPNLNMCMH, MABCKMJCDCD)
	{
		FEBEOGLHKPA = NFCIPBMPPDE;
	}
}
