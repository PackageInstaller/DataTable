using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(Text))]
internal sealed class KEOHBNIDABM : EDGEICKCMLA
{
	private Text GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.text = NCEMBHFFKDC("Text", GDLEOKDBOJD.text, 120);
		FOBAMACEKJC("Font", GDLEOKDBOJD.font, 120);
		GDLEOKDBOJD.fontStyle = (FontStyle)(object)DEMOGKPOMHH("Font Style", GDLEOKDBOJD.fontStyle);
		GDLEOKDBOJD.fontSize = AOAMDNMCKCN("Font Size", GDLEOKDBOJD.fontSize, 120);
		GDLEOKDBOJD.lineSpacing = BHOMPMLGPDC("Line Spacing", GDLEOKDBOJD.lineSpacing, 120);
		GDLEOKDBOJD.supportRichText = OMAAGMEDBMF("Rich Text", GDLEOKDBOJD.supportRichText, 120);
		FOBAMACEKJC("Material", GDLEOKDBOJD.material, 120);
		GDLEOKDBOJD.raycastTarget = OMAAGMEDBMF("Raycast Target", GDLEOKDBOJD.raycastTarget, 120);
		GDLEOKDBOJD.maskable = OMAAGMEDBMF("Maskable", GDLEOKDBOJD.maskable, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Text;
	}
}
