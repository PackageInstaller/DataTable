using UnityEngine;

public class CKDILANAPDK(FOLIEOFGDCF ENIPNLNMCMH, Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE, MEAGPCLNDAH LFNLGJMPDLO, AAONPFIMGLM MABCKMJCDCD) : JFKBMLOOCDE(ENIPNLNMCMH, OPADFCOKLIM, KJHBGFCCFCE, LFNLGJMPDLO, MABCKMJCDCD)
{
	private string CKICHMDLGDL = EGKLCIMIGDP.NCKJMBBKBOL.RunLoop.ToString();

	private string BCMINIJDFMN = EGKLCIMIGDP.NCKJMBBKBOL.RunStart.ToString();

	private string GGENNENMBNE = EGKLCIMIGDP.NCKJMBBKBOL.HighCoverRunStart.ToString();

	private string EFKIHHFCGBN = EGKLCIMIGDP.NCKJMBBKBOL.LowCoverRunStart.ToString();

	private bool OFMFCNEBAPP;

	private float PNHNFHEOKAA;

	private float NEHBEFCNBIA;

	private bool JPPDMMBGDPH;

	public override void DEOLKPJOOIJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public override void EBOAIFHGNCL()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)checked((long)/*Error near IL_0003: Stack underflow*/);
		/*Error near IL_0004: Invalid branch target*/;
	}

	public override void Start()
	{
		base.Start();
		OFMFCNEBAPP = !LFPPIPOANDF.MJHNAKGINED(CKICHMDLGDL);
		float num = LFPPIPOANDF.EMNDFIBKDBE("_TurnAngle");
		PNHNFHEOKAA = 0f;
		if (num < -90f)
		{
			NEHBEFCNBIA = num + 90f;
		}
		else if (num > 90f)
		{
			NEHBEFCNBIA = num - 90f;
		}
		else
		{
			NEHBEFCNBIA = 0f;
		}
		if (!OFMFCNEBAPP && GPHOCOICNAE > (float)LKPKEOCIFAI.CAHFMCNKGKL.JFLOIILMPNA * 0.001f)
		{
			LFPPIPOANDF.HOFNHGOGACB("IsLongLineRun", IMBDBDFDNLH: true);
			JPPDMMBGDPH = true;
		}
	}

	protected override void KBIEPEIGKDF()
	{
		if (!OFMFCNEBAPP)
		{
			base.KBIEPEIGKDF();
			return;
		}
		Vector3 vector = JOPHHGNACBO.BMPKMJAHGJB - NIAKMLFMAPG;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		INMCPJEEHJI += magnitude;
		if (magnitude <= Mathf.Epsilon)
		{
			AKEENILMFPA++;
			if (AKEENILMFPA > DAGOOPKAJFH)
			{
				Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 模型{JOPHHGNACBO.JLJJLHALGAD.name} 的RunLoop动作没有位移！！！！");
				INMCPJEEHJI = GPHOCOICNAE + 0.001f;
			}
		}
		if (!JPPDMMBGDPH && GPHOCOICNAE > (float)LKPKEOCIFAI.CAHFMCNKGKL.JFLOIILMPNA * 0.001f && LFPPIPOANDF.MJHNAKGINED(CKICHMDLGDL))
		{
			LFPPIPOANDF.HOFNHGOGACB("IsLongLineRun", IMBDBDFDNLH: true);
			JPPDMMBGDPH = true;
		}
		if (INMCPJEEHJI >= GPHOCOICNAE)
		{
			if (INMCPJEEHJI - GPHOCOICNAE > 0.3f)
			{
				JOPHHGNACBO.BMPKMJAHGJB = EIKJBOCFHBH;
				NMEMPNFCFNJ(FAIIENDDDAB);
			}
			return;
		}
		float num = INMCPJEEHJI / GPHOCOICNAE;
		Vector3 vector2 = NIAKMLFMAPG + GJBOCGHPPGH * magnitude;
		JOPHHGNACBO.BMPKMJAHGJB = vector2;
		NIAKMLFMAPG = vector2;
		if (FMJFCIHFOKE)
		{
			JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(JOPHHGNACBO.KEDKDBNFCJF, FAIIENDDDAB, num);
		}
		else if (num > 1f - CJNCEFOEOIC)
		{
			float t = (1f - num) / CJNCEFOEOIC;
			NMEMPNFCFNJ(Vector3.Slerp(FAIIENDDDAB, FEBEOGLHKPA, t));
		}
		else
		{
			NMEMPNFCFNJ(FEBEOGLHKPA);
		}
	}

	protected void NMEMPNFCFNJ(Vector3 KJHBGFCCFCE)
	{
		if (LFPPIPOANDF.MJHNAKGINED(BCMINIJDFMN))
		{
			if (LFPPIPOANDF.OIGOFJGGCIM())
			{
				AnimatorTransitionInfo animatorTransitionInfo = LFPPIPOANDF.BANHLIMPBEM();
				JOPHHGNACBO.KEDKDBNFCJF = Vector3.Slerp(JOPHHGNACBO.KEDKDBNFCJF, KJHBGFCCFCE, animatorTransitionInfo.normalizedTime);
			}
		}
		else if (LFPPIPOANDF.MJHNAKGINED(GGENNENMBNE) || LFPPIPOANDF.MJHNAKGINED(EFKIHHFCGBN))
		{
			AnimatorStateInfo animatorStateInfo = LFPPIPOANDF.KANFNBPGIFB();
			float num = NEHBEFCNBIA * animatorStateInfo.normalizedTime;
			float y = num - PNHNFHEOKAA;
			PNHNFHEOKAA = num;
			Vector3 iMBDBDFDNLH = Quaternion.Euler(0f, y, 0f) * JOPHHGNACBO.KEDKDBNFCJF;
			JOPHHGNACBO.KEDKDBNFCJF = iMBDBDFDNLH;
		}
		else if (LFPPIPOANDF.MJHNAKGINED(CKICHMDLGDL))
		{
			JOPHHGNACBO.KEDKDBNFCJF = KJHBGFCCFCE;
		}
	}
}
