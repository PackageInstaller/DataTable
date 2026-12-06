using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MapTargetController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PFPKOHJJOFC
	{
		public MapTargetController _003C_003E4__this;

		public Vector2 startLocalPosition;

		public Vector2 targetLocalPosition;

		public PFPKOHJJOFC()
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

		internal void HFLHLMOACGE(MapTargetController a)
		{
			_003C_003E4__this.FPHNKDEMCDG(startLocalPosition, targetLocalPosition, _003C_003E4__this.OLOGAJCFGGI());
		}
	}

	[CompilerGenerated]
	private sealed class EGNPCPMNLDJ
	{
		public MapTargetController _003C_003E4__this;

		public Vector2 startLocalPosition;

		public Vector2 targetLocalPosition;

		internal void ABAOMEMKKLC(MapTargetController a)
		{
			_003C_003E4__this.EKMABBEIMNO(startLocalPosition, targetLocalPosition, _003C_003E4__this.OLOGAJCFGGI());
		}

		public EGNPCPMNLDJ()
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

	public AnimationCurve m_Curve;

	public RectTransform selfPos;

	public float m_Duration;

	public float m_Delay;

	public AnimationCurve m_CurveToExplore;

	private float KFPENCBOHID;

	private float MOODHJBAIGF;

	private float EGPAFLAIMMP;

	private Action<MapTargetController> DNNBCNHFHEF;

	public void INEBGIIEAPC(Vector2 MOOPABDNGOD, Vector2 HGMKCJGKMEC)
	{
		PFPKOHJJOFC CS_0024_003C_003E8__locals7 = new PFPKOHJJOFC();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.startLocalPosition = MOOPABDNGOD;
		CS_0024_003C_003E8__locals7.targetLocalPosition = HGMKCJGKMEC;
		DNNBCNHFHEF = (MapTargetController a) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.FPHNKDEMCDG(CS_0024_003C_003E8__locals7.startLocalPosition, CS_0024_003C_003E8__locals7.targetLocalPosition, CS_0024_003C_003E8__locals7._003C_003E4__this.OLOGAJCFGGI());
		};
		KFPENCBOHID = 0f;
		EGPAFLAIMMP = m_Duration;
		MOODHJBAIGF = m_Delay;
	}

	private float OLOGAJCFGGI()
	{
		if (KFPENCBOHID > MOODHJBAIGF)
		{
			return (KFPENCBOHID - MOODHJBAIGF) * 1f / EGPAFLAIMMP;
		}
		return 0f;
	}

	public MapTargetController()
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

	private void EKMABBEIMNO(Vector2 MOOPABDNGOD, Vector2 HGMKCJGKMEC, float HNCOOLDLPDC)
	{
		selfPos.anchoredPosition = MOOPABDNGOD + m_CurveToExplore.Evaluate(HNCOOLDLPDC) * (HGMKCJGKMEC - MOOPABDNGOD);
	}

	public bool LHHNLIMKJJO(float GCNNILCAMAF, bool MANLMKFOFMD)
	{
		KFPENCBOHID += GCNNILCAMAF;
		if (KFPENCBOHID - MOODHJBAIGF - EGPAFLAIMMP > 0f)
		{
			return true;
		}
		if (DNNBCNHFHEF != null)
		{
			DNNBCNHFHEF(this);
		}
		return false;
	}

	private void FPHNKDEMCDG(Vector2 MOOPABDNGOD, Vector2 HGMKCJGKMEC, float HNCOOLDLPDC)
	{
		selfPos.anchoredPosition = MOOPABDNGOD + m_Curve.Evaluate(HNCOOLDLPDC) * (HGMKCJGKMEC - MOOPABDNGOD);
	}

	public void DBMGNEBGPGC(Vector2 MOOPABDNGOD, Vector2 HGMKCJGKMEC, float MKLGCENPBKL = 1f)
	{
		EGNPCPMNLDJ CS_0024_003C_003E8__locals7 = new EGNPCPMNLDJ();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.startLocalPosition = MOOPABDNGOD;
		CS_0024_003C_003E8__locals7.targetLocalPosition = HGMKCJGKMEC;
		DNNBCNHFHEF = (MapTargetController a) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.EKMABBEIMNO(CS_0024_003C_003E8__locals7.startLocalPosition, CS_0024_003C_003E8__locals7.targetLocalPosition, CS_0024_003C_003E8__locals7._003C_003E4__this.OLOGAJCFGGI());
		};
		KFPENCBOHID = 0f;
		EGPAFLAIMMP = m_Duration;
		EGPAFLAIMMP = MKLGCENPBKL;
		MOODHJBAIGF = m_Delay;
	}
}
