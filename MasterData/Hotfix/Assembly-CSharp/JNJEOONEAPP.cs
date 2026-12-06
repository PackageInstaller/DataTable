using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class JNJEOONEAPP : BFBGKPLCHHB
{
	private string MADJPLMNLGC = EGKLCIMIGDP.NCKJMBBKBOL.WalkLoop.ToString();

	private string MCAKGPADNJI = EGKLCIMIGDP.NCKJMBBKBOL.IdleToHC.ToString();

	private string LMMGJDDFCNO = EGKLCIMIGDP.NCKJMBBKBOL.IdleToLC.ToString();

	private string GBABBMEPNNL = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverIdle.ToString();

	private string BAICIMMFCIK = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverIdle.ToString();

	private string DFLCIGJFBBN;

	private string FEOMOCOOLMD;

	private GLIINMBDFHA HLEIGDNEJGK;

	private bool COAEJJOJEDN;

	private bool LAJHJCHALIG;

	private bool KCJIMCOLAHG = true;

	private float KAOPDEGNMNA;

	public override void EBOAIFHGNCL()
	{
		JOPHHGNACBO.KEDKDBNFCJF = FAIIENDDDAB;
		JOPHHGNACBO.BMPKMJAHGJB = EIKJBOCFHBH;
	}

	private void FMEPJDPMBFK(float ADMNLHCIEIB)
	{
		float t = Mathf.Clamp01(ADMNLHCIEIB * 2f);
		if (KCJIMCOLAHG)
		{
			KCJIMCOLAHG = false;
			MDCIBFIPOCF = JOPHHGNACBO.KEDKDBNFCJF;
			EODBMLMOJAP = JOPHHGNACBO.BMPKMJAHGJB;
		}
		else
		{
			JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(MDCIBFIPOCF, FAIIENDDDAB, t);
			JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(EODBMLMOJAP, EIKJBOCFHBH, t);
		}
	}

	public override void Start()
	{
		base.Start();
		MDCIBFIPOCF = JOPHHGNACBO.KEDKDBNFCJF;
		EODBMLMOJAP = JOPHHGNACBO.BMPKMJAHGJB;
		if (HLEIGDNEJGK != null)
		{
			CLOEALKFFOF.NHPOFICHDFB(HLEIGDNEJGK);
			LFPPIPOANDF.CIAEDPEJOJI("IdleTransition");
			JOPHHGNACBO.LHMFELNJBPH?.JLDODGDMNFG(0f);
			DFLCIGJFBBN = ((CLOEALKFFOF.HCNPPNMBPCP == HHICNJACKJF.kLean) ? MCAKGPADNJI : LMMGJDDFCNO);
			FEOMOCOOLMD = ((CLOEALKFFOF.HCNPPNMBPCP == HHICNJACKJF.kLean) ? GBABBMEPNNL : BAICIMMFCIK);
		}
		LFPPIPOANDF.CIAEDPEJOJI("WalkStop");
		LFPPIPOANDF.Update();
		Singleton<MessageSystemEx>.Instance.SendMessage(681u, CLOEALKFFOF);
	}

	protected override bool Update()
	{
		if (COAEJJOJEDN)
		{
			KAOPDEGNMNA += LFPPIPOANDF.JENMMJFKBCO;
			if (KAOPDEGNMNA >= 1f)
			{
				KAOPDEGNMNA--;
				FGBDJEOILHE++;
			}
			if (HLEIGDNEJGK != null)
			{
				if (!LAJHJCHALIG)
				{
					if (LFPPIPOANDF.MJHNAKGINED(DFLCIGJFBBN) || (LFPPIPOANDF.MJHNAKGINED(FEOMOCOOLMD) && !LFPPIPOANDF.OIGOFJGGCIM()))
					{
						LAJHJCHALIG = true;
					}
				}
				else if (!LFPPIPOANDF.MJHNAKGINED(DFLCIGJFBBN) || LFPPIPOANDF.OIGOFJGGCIM())
				{
					return true;
				}
				if (FGBDJEOILHE > DAGOOPKAJFH)
				{
					Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {GetType()} 状态异常.预期进入动画状态机{DFLCIGJFBBN} 当前信息 {LFPPIPOANDF.ToString()}");
					return true;
				}
				return false;
			}
			if (FGBDJEOILHE > DAGOOPKAJFH)
			{
				Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> {GetType()} 状态异常.预期离开动画状态机{MADJPLMNLGC} 当前信息 {LFPPIPOANDF.ToString()}");
				JOPHHGNACBO.KEDKDBNFCJF = FAIIENDDDAB;
				JOPHHGNACBO.BMPKMJAHGJB = EIKJBOCFHBH;
				return true;
			}
			if (!LFPPIPOANDF.MJHNAKGINED(MADJPLMNLGC) && FGBDJEOILHE > 1)
			{
				if (LFPPIPOANDF.OIGOFJGGCIM() && LFPPIPOANDF.DJPCDDEDMMM().IsName(MADJPLMNLGC))
				{
					return false;
				}
				JOPHHGNACBO.KEDKDBNFCJF = FAIIENDDDAB;
				JOPHHGNACBO.BMPKMJAHGJB = EIKJBOCFHBH;
				return true;
			}
			return false;
		}
		return true;
	}

	protected override void KBIEPEIGKDF()
	{
		if (HLEIGDNEJGK != null)
		{
			if (LFPPIPOANDF.MJHNAKGINED(DFLCIGJFBBN))
			{
				FMEPJDPMBFK(LFPPIPOANDF.KANFNBPGIFB().normalizedTime);
			}
			else if (LFPPIPOANDF.OIGOFJGGCIM())
			{
				AnimatorStateInfo animatorStateInfo = LFPPIPOANDF.DJPCDDEDMMM();
				if (animatorStateInfo.IsName(DFLCIGJFBBN))
				{
					FMEPJDPMBFK(animatorStateInfo.normalizedTime);
				}
			}
		}
		else if (LFPPIPOANDF.OIGOFJGGCIM() && LFPPIPOANDF.MJHNAKGINED(MADJPLMNLGC))
		{
			float normalizedTime = LFPPIPOANDF.BANHLIMPBEM().normalizedTime;
			JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(MDCIBFIPOCF, FAIIENDDDAB, normalizedTime);
			JOPHHGNACBO.BMPKMJAHGJB = Vector3.Lerp(EODBMLMOJAP, EIKJBOCFHBH, normalizedTime);
		}
	}

	public JNJEOONEAPP(FOLIEOFGDCF ENIPNLNMCMH, Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE, GLIINMBDFHA ONNELPALJIH, bool GHKBODMCNCP, AAONPFIMGLM MABCKMJCDCD)
		: base(ENIPNLNMCMH, MABCKMJCDCD)
	{
		FAIIENDDDAB = KJHBGFCCFCE;
		EIKJBOCFHBH = OPADFCOKLIM;
		HLEIGDNEJGK = ONNELPALJIH;
		COAEJJOJEDN = GHKBODMCNCP;
		LAJHJCHALIG = false;
		KCJIMCOLAHG = true;
	}
}
