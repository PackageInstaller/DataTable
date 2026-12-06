using UnityEngine;

public class JACKLKNMLLC : JFKBMLOOCDE
{
	public override void Start()
	{
		base.Start();
		FEBEOGLHKPA = GJBOCGHPPGH;
	}

	protected override void KBIEPEIGKDF()
	{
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
			}
		}
		if (INMCPJEEHJI >= GPHOCOICNAE)
		{
			JOPHHGNACBO.BMPKMJAHGJB = EIKJBOCFHBH;
			return;
		}
		Vector3 vector2 = NIAKMLFMAPG + FEBEOGLHKPA * magnitude;
		JOPHHGNACBO.BMPKMJAHGJB = vector2;
		NIAKMLFMAPG = vector2;
	}

	public JACKLKNMLLC(FOLIEOFGDCF ENIPNLNMCMH, Vector3 OPADFCOKLIM, Vector3 KJHBGFCCFCE, MEAGPCLNDAH LFNLGJMPDLO, AAONPFIMGLM MABCKMJCDCD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Invalid field token*/;
	}
}
