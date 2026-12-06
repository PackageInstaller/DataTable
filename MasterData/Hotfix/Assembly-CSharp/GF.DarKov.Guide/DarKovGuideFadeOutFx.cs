using UnityEngine;

namespace GF.DarKov.Guide;

public sealed class DarKovGuideFadeOutFx : MonoBehaviour
{
	private DarKovGuideCanvas DNCPDCJEAIG;

	private CanvasGroup FPONFEJOLFO;

	private float MAMHEBJEOJH;

	private void OnDestroy()
	{
		if (DNCPDCJEAIG != null)
		{
			DNCPDCJEAIG.KBHDFJKDHPN(this);
		}
	}

	public DarKovGuideFadeOutFx()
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

	private void Update()
	{
		if (FPONFEJOLFO == null)
		{
			Object.Destroy(gameObject);
			return;
		}
		FPONFEJOLFO.alpha = Mathf.MoveTowards(FPONFEJOLFO.alpha, 0f, Time.unscaledDeltaTime * MAMHEBJEOJH);
		if (!(FPONFEJOLFO.alpha > 0f))
		{
			Object.Destroy(gameObject);
		}
	}

	public void DPKIFEBIKEK(DarKovGuideCanvas AGFOOEIJDHF, float GBCDHGCNHLD)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		FPONFEJOLFO = gameObject.GetComponent<CanvasGroup>();
		if (FPONFEJOLFO == null)
		{
			FPONFEJOLFO = gameObject.AddComponent<CanvasGroup>();
		}
		FPONFEJOLFO.blocksRaycasts = false;
		FPONFEJOLFO.interactable = false;
		MAMHEBJEOJH = ((GBCDHGCNHLD > 0f) ? (1f / GBCDHGCNHLD) : float.MaxValue);
	}
}
