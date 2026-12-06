using UnityEngine;

public class DACALDFJFML : GJELPCMCFPH
{
	private string JLBDBCHIJEC = EGKLCIMIGDP.NCKJMBBKBOL.RunStart.ToString();

	private readonly int CNJADBFPKIB = Animator.StringToHash("RunTurnAngle");

	protected override void NMEMPNFCFNJ(Vector3 KJHBGFCCFCE)
	{
		if (LFPPIPOANDF.MJHNAKGINED(JLBDBCHIJEC))
		{
			if (LFPPIPOANDF.OIGOFJGGCIM())
			{
				AnimatorTransitionInfo animatorTransitionInfo = LFPPIPOANDF.BANHLIMPBEM();
				base.NMEMPNFCFNJ(Vector3.Slerp(JOPHHGNACBO.KEDKDBNFCJF, KJHBGFCCFCE, animatorTransitionInfo.normalizedTime));
			}
		}
		else
		{
			base.NMEMPNFCFNJ(KJHBGFCCFCE);
		}
		float num = INMCPJEEHJI / HANAFJDEOAH;
		bool flag = num < 0.001f;
		num = (flag ? (num + 0.001f) : (num - 0.001f));
		Vector3 a = MLCJMIINKNN.NNANHFAGKBI(num);
		Vector3 vector = MLCJMIINKNN.OLCBLEHIDJI(num);
		float num2 = (flag ? Vector3.SignedAngle(KJHBGFCCFCE, vector, Vector3.up) : Vector3.SignedAngle(vector, KJHBGFCCFCE, Vector3.up));
		float num3 = Vector3.Distance(a, JOPHHGNACBO.BMPKMJAHGJB);
		float iMBDBDFDNLH = num2 / num3;
		if (DebugCenter.Instance.RunTest)
		{
			LFPPIPOANDF.MGHDDJJGMBG("RunTurnAngle", iMBDBDFDNLH, CNJADBFPKIB);
		}
	}

	public DACALDFJFML(FOLIEOFGDCF ENIPNLNMCMH, Vector3 DEBJFHPPMBI, Vector3 EGOOMCHELHO, AAONPFIMGLM MABCKMJCDCD)
		: base(ENIPNLNMCMH, DEBJFHPPMBI, EGOOMCHELHO, MABCKMJCDCD)
	{
	}
}
