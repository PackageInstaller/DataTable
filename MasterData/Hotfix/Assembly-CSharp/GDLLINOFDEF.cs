using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class GDLLINOFDEF : BFBGKPLCHHB
{
	private OJAFOIIABDA KPGMLMMPJFP;

	private GLIINMBDFHA HLEIGDNEJGK;

	private string DFLCIGJFBBN;

	private bool KDKLNLILNJP;

	private bool PJFFNGBOIEO;

	private const float FOPNBMHHBHP = 0.25f;

	private bool MIKOELPFPGO;

	protected override bool Update()
	{
		if (!KDKLNLILNJP)
		{
			if (LFPPIPOANDF.MJHNAKGINED(DFLCIGJFBBN))
			{
				KDKLNLILNJP = true;
			}
			if (++FGBDJEOILHE > DAGOOPKAJFH)
			{
				Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {GetType()} 状态异常.预期进入动画状态机{DFLCIGJFBBN} 当前信息 {LFPPIPOANDF}");
				JOPHHGNACBO.KEDKDBNFCJF = FAIIENDDDAB;
				JOPHHGNACBO.BMPKMJAHGJB = EIKJBOCFHBH;
				return true;
			}
			return false;
		}
		bool flag = !LFPPIPOANDF.MJHNAKGINED(DFLCIGJFBBN);
		if (!MIKOELPFPGO & flag)
		{
			CLOEALKFFOF.NHPOFICHDFB(HLEIGDNEJGK);
		}
		return flag;
	}

	public GDLLINOFDEF(FOLIEOFGDCF ENIPNLNMCMH, OJAFOIIABDA FPCFALPHDAP, GLIINMBDFHA ONNELPALJIH, bool MOBHLOMHDDG, AAONPFIMGLM MABCKMJCDCD)
		: base(ENIPNLNMCMH, MABCKMJCDCD)
	{
		HLEIGDNEJGK = ONNELPALJIH;
		KPGMLMMPJFP = FPCFALPHDAP;
		PJFFNGBOIEO = MOBHLOMHDDG;
	}

	public override void Start()
	{
		base.Start();
		JOPHHGNACBO.LHMFELNJBPH?.JLDODGDMNFG(0f, KOIOGLNOFPH: false, 0.1f);
		if (PJFFNGBOIEO)
		{
			LFPPIPOANDF.CIAEDPEJOJI("LargeAngleStop");
		}
		LFPPIPOANDF.CIAEDPEJOJI((KPGMLMMPJFP == OJAFOIIABDA.eLeft) ? "CornerTurnL" : "CornerTurnR");
		DFLCIGJFBBN = ((KPGMLMMPJFP == OJAFOIIABDA.eLeft) ? EGKLCIMIGDP.NCKJMBBKBOL.CornerTurnL.ToString() : EGKLCIMIGDP.NCKJMBBKBOL.CornerTurnR.ToString());
		KDKLNLILNJP = false;
		FAIIENDDDAB = HLEIGDNEJGK.PGBPKIDOLAC;
		EIKJBOCFHBH = HLEIGDNEJGK.EMIPJPODKKC;
		Singleton<MessageSystemEx>.Instance.SendMessage(680u, CLOEALKFFOF);
	}

	protected override void KBIEPEIGKDF()
	{
		if (LFPPIPOANDF.MJHNAKGINED(DFLCIGJFBBN))
		{
			if (!MIKOELPFPGO)
			{
				CLOEALKFFOF.NHPOFICHDFB(HLEIGDNEJGK);
				MIKOELPFPGO = true;
			}
			if (LFPPIPOANDF.OIGOFJGGCIM())
			{
				AnimatorTransitionInfo animatorTransitionInfo = LFPPIPOANDF.BANHLIMPBEM();
				JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(JOPHHGNACBO.KEDKDBNFCJF, FAIIENDDDAB, animatorTransitionInfo.normalizedTime);
			}
			float t = (LFPPIPOANDF.KANFNBPGIFB().normalizedTime - 0.25f) / 0.75f;
			JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(JOPHHGNACBO.BMPKMJAHGJB, EIKJBOCFHBH, t);
		}
	}
}
