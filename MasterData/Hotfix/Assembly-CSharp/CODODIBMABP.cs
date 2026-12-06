using UnityEngine;

public class CODODIBMABP : JFKBMLOOCDE
{
	private string CKICHMDLGDL = EGKLCIMIGDP.NCKJMBBKBOL.RunLoop.ToString();

	private string BCMINIJDFMN = EGKLCIMIGDP.NCKJMBBKBOL.RunStart.ToString();

	private bool OFMFCNEBAPP;

	private bool JPPDMMBGDPH;

	public override void Start()
	{
		base.Start();
		OFMFCNEBAPP = !LFPPIPOANDF.MJHNAKGINED(CKICHMDLGDL);
		if (!OFMFCNEBAPP && GPHOCOICNAE > (float)LKPKEOCIFAI.CAHFMCNKGKL.JFLOIILMPNA * 0.001f)
		{
			LFPPIPOANDF.HOFNHGOGACB("IsLongLineRun", IMBDBDFDNLH: true);
			JPPDMMBGDPH = true;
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
		else if (LFPPIPOANDF.MJHNAKGINED(CKICHMDLGDL))
		{
			JOPHHGNACBO.KEDKDBNFCJF = KJHBGFCCFCE;
		}
	}

	public CODODIBMABP(FOLIEOFGDCF ENIPNLNMCMH, Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE, MEAGPCLNDAH LFNLGJMPDLO, AAONPFIMGLM MABCKMJCDCD)
		: base(ENIPNLNMCMH, OPADFCOKLIM, KJHBGFCCFCE, LFNLGJMPDLO, MABCKMJCDCD)
	{
	}

	protected override void KBIEPEIGKDF()
	{
		if (!OFMFCNEBAPP)
		{
			base.KBIEPEIGKDF();
			return;
		}
		Vector3 vector = JOPHHGNACBO.BMPKMJAHGJB - NIAKMLFMAPG;
		if (JOPHHGNACBO is HCHPLKAFICM hCHPLKAFICM)
		{
			vector = hCHPLKAFICM.OIMEGPGIPKD - NIAKMLFMAPG;
		}
		vector.y = 0f;
		float magnitude = vector.magnitude;
		INMCPJEEHJI += magnitude;
		if (magnitude <= Mathf.Epsilon)
		{
			AKEENILMFPA++;
			if (AKEENILMFPA > DAGOOPKAJFH)
			{
				Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 模型{JOPHHGNACBO.JLJJLHALGAD.name} 的RunLoop动作没有位移！ {LFPPIPOANDF}");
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
			NMEMPNFCFNJ(Vector3.Slerp(JOPHHGNACBO.KEDKDBNFCJF, FAIIENDDDAB, num));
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
}
