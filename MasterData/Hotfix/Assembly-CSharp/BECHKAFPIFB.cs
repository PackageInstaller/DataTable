using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(RawImage))]
internal sealed class BECHKAFPIFB : EDGEICKCMLA
{
	private RawImage GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		FOBAMACEKJC("Texture", GDLEOKDBOJD.texture, 120);
		FOBAMACEKJC("Material", GDLEOKDBOJD.material, 120);
		GDLEOKDBOJD.raycastTarget = OMAAGMEDBMF("Raycast Target", GDLEOKDBOJD.raycastTarget, 120);
		GDLEOKDBOJD.maskable = OMAAGMEDBMF("Maskable", GDLEOKDBOJD.maskable, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as RawImage;
	}
}
