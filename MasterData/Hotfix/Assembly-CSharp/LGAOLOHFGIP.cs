using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(Image))]
internal sealed class LGAOLOHFGIP : EDGEICKCMLA
{
	private Image GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		FOBAMACEKJC("Sprite", GDLEOKDBOJD.sprite, 120);
		FOBAMACEKJC("Material", GDLEOKDBOJD.material, 120);
		GDLEOKDBOJD.raycastTarget = OMAAGMEDBMF("Raycast Target", GDLEOKDBOJD.raycastTarget, 120);
		GDLEOKDBOJD.maskable = OMAAGMEDBMF("Maskable", GDLEOKDBOJD.maskable, 120);
		GDLEOKDBOJD.type = (Image.Type)(object)DEMOGKPOMHH("Image Type", GDLEOKDBOJD.type);
		GDLEOKDBOJD.fillCenter = OMAAGMEDBMF("Fill Center", GDLEOKDBOJD.fillCenter, 120);
		GDLEOKDBOJD.preserveAspect = OMAAGMEDBMF("Preserve Aspect", GDLEOKDBOJD.preserveAspect, 120);
		GDLEOKDBOJD.fillAmount = BHOMPMLGPDC("Fill Amount", GDLEOKDBOJD.fillAmount, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Image;
	}
}
