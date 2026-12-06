using UnityEngine;

[LEOAGHJNHIB(typeof(RectTransform))]
internal sealed class LIIPLDAHAOM : EDGEICKCMLA
{
	private RectTransform GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		AOAMDNMCKCN("Child Count", GDLEOKDBOJD.childCount, 120);
		GDLEOKDBOJD.position = BKANKAOPEDN("Position", GDLEOKDBOJD.position, 120);
		GDLEOKDBOJD.rotation = Quaternion.Euler(BKANKAOPEDN("Rotation", GDLEOKDBOJD.eulerAngles, 120));
		GDLEOKDBOJD.localPosition = BKANKAOPEDN("Local Position", GDLEOKDBOJD.localPosition, 120);
		GDLEOKDBOJD.localRotation = Quaternion.Euler(BKANKAOPEDN("Local Rotation", GDLEOKDBOJD.localEulerAngles, 120));
		GDLEOKDBOJD.localScale = BKANKAOPEDN("Scale", GDLEOKDBOJD.localScale, 120);
		GDLEOKDBOJD.anchoredPosition3D = BKANKAOPEDN("AnchoredPosition", GDLEOKDBOJD.anchoredPosition3D, 120);
		GDLEOKDBOJD.sizeDelta = CAGHHNJAFCB("SizeDelta", GDLEOKDBOJD.sizeDelta, 120);
		GDLEOKDBOJD.pivot = CAGHHNJAFCB("Pivot", GDLEOKDBOJD.pivot, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as RectTransform;
	}
}
