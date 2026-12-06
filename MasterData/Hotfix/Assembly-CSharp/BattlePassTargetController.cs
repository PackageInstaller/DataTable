using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattlePassTargetController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class OLLEKEOPDDF
	{
		public BattlePassTargetController _003C_003E4__this;

		public Vector3 startLocalPosition;

		public Quaternion startLocalRotation;

		public Vector3 targetLocalPosition;

		public Quaternion targetLocalRotation;

		public bool notBack;

		internal void HFLHLMOACGE(BattlePassTargetController a)
		{
			_003C_003E4__this.FPHNKDEMCDG(startLocalPosition, startLocalRotation, targetLocalPosition, targetLocalRotation, _003C_003E4__this.OLOGAJCFGGI(), notBack);
		}

		public OLLEKEOPDDF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[Header("In")]
	public AnimationCurve m_Curve;

	public float m_Duration;

	public float m_Delay;

	[Header("Out")]
	public AnimationCurve m_BackCurve;

	public float m_BackDuration;

	public float m_BackDelay;

	private bool GBEMFFPEMNO;

	private float KFPENCBOHID;

	private float MOODHJBAIGF;

	private float EGPAFLAIMMP;

	private Action<BattlePassTargetController> DNNBCNHFHEF;

	public void INEBGIIEAPC(Vector3 MOOPABDNGOD, Quaternion IMPFDKAKCMF, Vector3 HGMKCJGKMEC, Quaternion CJNEJFPCFEK, float MKLGCENPBKL, float LDFDKFBCNIF = 0f, bool CDDIEGPPJFL = false)
	{
		OLLEKEOPDDF CS_0024_003C_003E8__locals14 = new OLLEKEOPDDF();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.startLocalPosition = MOOPABDNGOD;
		CS_0024_003C_003E8__locals14.startLocalRotation = IMPFDKAKCMF;
		CS_0024_003C_003E8__locals14.targetLocalPosition = HGMKCJGKMEC;
		CS_0024_003C_003E8__locals14.targetLocalRotation = CJNEJFPCFEK;
		CS_0024_003C_003E8__locals14.notBack = CDDIEGPPJFL;
		DNNBCNHFHEF = (BattlePassTargetController a) =>
		{
			CS_0024_003C_003E8__locals14._003C_003E4__this.FPHNKDEMCDG(CS_0024_003C_003E8__locals14.startLocalPosition, CS_0024_003C_003E8__locals14.startLocalRotation, CS_0024_003C_003E8__locals14.targetLocalPosition, CS_0024_003C_003E8__locals14.targetLocalRotation, CS_0024_003C_003E8__locals14._003C_003E4__this.OLOGAJCFGGI(), CS_0024_003C_003E8__locals14.notBack);
		};
		KFPENCBOHID = 0f;
		if (CS_0024_003C_003E8__locals14.notBack)
		{
			EGPAFLAIMMP = m_Duration;
			MOODHJBAIGF = m_Delay;
		}
		else
		{
			EGPAFLAIMMP = m_BackDuration;
			MOODHJBAIGF = m_BackDelay;
		}
		GBEMFFPEMNO = false;
	}

	public BattlePassTargetController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private float OLOGAJCFGGI()
	{
		if (KFPENCBOHID > MOODHJBAIGF)
		{
			return (KFPENCBOHID - MOODHJBAIGF) * 1f / EGPAFLAIMMP;
		}
		return 0f;
	}

	private void Update()
	{
		LHHNLIMKJJO(Time.deltaTime);
	}

	private void LHHNLIMKJJO(float GCNNILCAMAF)
	{
		if (!GBEMFFPEMNO)
		{
			KFPENCBOHID += GCNNILCAMAF;
			if (KFPENCBOHID - MOODHJBAIGF - EGPAFLAIMMP > 0f)
			{
				GBEMFFPEMNO = true;
			}
			if (DNNBCNHFHEF != null)
			{
				DNNBCNHFHEF(this);
			}
		}
	}

	private void FPHNKDEMCDG(Vector3 MOOPABDNGOD, Quaternion IMPFDKAKCMF, Vector3 HGMKCJGKMEC, Quaternion CJNEJFPCFEK, float HNCOOLDLPDC, bool CDDIEGPPJFL)
	{
		if (CDDIEGPPJFL)
		{
			transform.parent.localPosition = Vector3.Slerp(MOOPABDNGOD, HGMKCJGKMEC, m_Curve.Evaluate(HNCOOLDLPDC));
			transform.parent.localRotation = Quaternion.Lerp(IMPFDKAKCMF, CJNEJFPCFEK, m_Curve.Evaluate(HNCOOLDLPDC));
		}
		else
		{
			transform.parent.localPosition = Vector3.Slerp(MOOPABDNGOD, HGMKCJGKMEC, m_BackCurve.Evaluate(HNCOOLDLPDC));
			transform.parent.localRotation = Quaternion.Lerp(IMPFDKAKCMF, CJNEJFPCFEK, m_BackCurve.Evaluate(HNCOOLDLPDC));
		}
	}
}
