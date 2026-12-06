using UnityEngine;
using UnityEngine.UI;

internal sealed class JHDENNOBIJM
{
	private readonly HHFBFDPJFDA AJEIKDPGGEK;

	private readonly Vector2 JJEODOELLON;

	private RectTransform MEEDMDMIPFM => AJEIKDPGGEK.CFMKNKEMMCP;

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	private float DEAFAAOLMBE => Mathf.Min(MEEDMDMIPFM.rect.width, MEEDMDMIPFM.rect.height) * 0.5f;

	public Vector2 KHIOEEGIGNG => RectTransformUtility.WorldToScreenPoint(NPDMJDHNAMK, MEEDMDMIPFM.TransformPoint(MEEDMDMIPFM.rect.center));

	private void AAKEFMHFNHJ()
	{
		AJEIKDPGGEK.BOHDINBLODK.enabled = false;
		Animation component = MEEDMDMIPFM.GetComponent<Animation>();
		if (component != null)
		{
			component.Stop();
			component.enabled = false;
		}
		MEEDMDMIPFM.localScale = Vector3.one;
		CanvasGroup[] componentsInChildren = MEEDMDMIPFM.GetComponentsInChildren<CanvasGroup>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].alpha = 1f;
		}
		Graphic[] componentsInChildren2 = AJEIKDPGGEK.AJEODDCKAGE.GetComponentsInChildren<Graphic>(includeInactive: true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].raycastTarget = false;
		}
	}

	public void FJCKNDEFDKB()
	{
		MEEDMDMIPFM.gameObject.SetActive(value: true);
		OAOOMBFGJJK(Vector2.zero);
	}

	public bool IFJABGMAMOB(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(MEEDMDMIPFM, HOCCILHDMBC, PKONBMECNDM, out var localPoint))
		{
			return (localPoint - MEEDMDMIPFM.rect.center).sqrMagnitude <= DEAFAAOLMBE * DEAFAAOLMBE;
		}
		return false;
	}

	public JHDENNOBIJM(HHFBFDPJFDA MPAEEPBKAFK)
	{
		AJEIKDPGGEK = MPAEEPBKAFK;
		JJEODOELLON = MEEDMDMIPFM.anchoredPosition;
		AAKEFMHFNHJ();
	}

	public void PDPOEGBNICF(Vector2 HOCCILHDMBC)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(AJEIKDPGGEK.AJEODDCKAGE, HOCCILHDMBC, NPDMJDHNAMK, out var localPoint);
		MEEDMDMIPFM.localPosition = localPoint;
	}

	private void OAOOMBFGJJK(Vector2 MKEMAJFGGCH)
	{
		RectTransform kGGHCPOOPJL = AJEIKDPGGEK.KGGHCPOOPJL;
		float magnitude = MEEDMDMIPFM.InverseTransformVector(kGGHCPOOPJL.TransformVector(new Vector3(kGGHCPOOPJL.rect.width * 0.5f, 0f, 0f))).magnitude;
		float magnitude2 = MEEDMDMIPFM.InverseTransformVector(kGGHCPOOPJL.TransformVector(new Vector3(0f, kGGHCPOOPJL.rect.height * 0.5f, 0f))).magnitude;
		float maxLength = Mathf.Max(0f, DEAFAAOLMBE - Mathf.Max(magnitude, magnitude2));
		Vector2 vector = MEEDMDMIPFM.rect.center + Vector2.ClampMagnitude(MKEMAJFGGCH, maxLength);
		kGGHCPOOPJL.localPosition = AJEIKDPGGEK.NLGHNHHHONL.InverseTransformPoint(MEEDMDMIPFM.TransformPoint(vector));
	}

	public bool HMAKBNFHHHK(Vector2 HOCCILHDMBC)
	{
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(MEEDMDMIPFM, HOCCILHDMBC, NPDMJDHNAMK, out var localPoint))
		{
			return false;
		}
		OAOOMBFGJJK(localPoint - MEEDMDMIPFM.rect.center);
		return true;
	}

	public void GGMBBFPLMHH(bool KGLHBNLBMMA)
	{
		MEEDMDMIPFM.anchoredPosition = JJEODOELLON;
		OAOOMBFGJJK(Vector2.zero);
		AJEIKDPGGEK.COPGOHCPAMA.gameObject.SetActive(value: false);
		AJEIKDPGGEK.NLGHNHHHONL.gameObject.SetActive(value: true);
		MEEDMDMIPFM.gameObject.SetActive(KGLHBNLBMMA);
	}
}
