using UnityEngine;

namespace RootMotion.FinalIK;

public class HandPoser : Poser
{
	protected Transform[] CAAMAFJCLDL;

	private Transform LEJMHAPEAFG;

	private Transform[] EFFEMLMIPJL;

	private Vector3[] IAJBKPNECGB;

	private Quaternion[] KOFKEPNAIPE;

	protected override void MNDDLLLELFL()
	{
		CAAMAFJCLDL = GetComponentsInChildren<Transform>();
		POABCKDIHED();
	}

	protected void POABCKDIHED()
	{
		IAJBKPNECGB = new Vector3[CAAMAFJCLDL.Length];
		KOFKEPNAIPE = new Quaternion[CAAMAFJCLDL.Length];
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			IAJBKPNECGB[i] = CAAMAFJCLDL[i].localPosition;
			KOFKEPNAIPE[i] = CAAMAFJCLDL[i].localRotation;
		}
	}

	protected override void DFKMFAHCEEL()
	{
		if (weight <= 0f || (localPositionWeight <= 0f && localRotationWeight <= 0f))
		{
			return;
		}
		if (LEJMHAPEAFG != poseRoot)
		{
			FNLPLBONOIB();
		}
		if (poseRoot == null)
		{
			return;
		}
		if (CAAMAFJCLDL.Length != EFFEMLMIPJL.Length)
		{
			FBGGNGGLJNB.CMHFCBLMKEL("Number of children does not match with the pose", transform);
			return;
		}
		float t = localRotationWeight * weight;
		float t2 = localPositionWeight * weight;
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			if (CAAMAFJCLDL[i] != transform)
			{
				CAAMAFJCLDL[i].localRotation = Quaternion.Lerp(CAAMAFJCLDL[i].localRotation, EFFEMLMIPJL[i].localRotation, t);
				CAAMAFJCLDL[i].localPosition = Vector3.Lerp(CAAMAFJCLDL[i].localPosition, EFFEMLMIPJL[i].localPosition, t2);
			}
		}
	}

	public HandPoser()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}

	protected override void KHOLNMILCLH()
	{
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].localPosition = IAJBKPNECGB[i];
			CAAMAFJCLDL[i].localRotation = KOFKEPNAIPE[i];
		}
	}

	public override void FNLPLBONOIB()
	{
		if (poseRoot == null)
		{
			EFFEMLMIPJL = new Transform[0];
		}
		else
		{
			EFFEMLMIPJL = poseRoot.GetComponentsInChildren<Transform>();
		}
		LEJMHAPEAFG = poseRoot;
	}
}
