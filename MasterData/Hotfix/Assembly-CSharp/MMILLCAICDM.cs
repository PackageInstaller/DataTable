using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(InputField))]
internal sealed class MMILLCAICDM : EDGEICKCMLA
{
	private InputField GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.interactable = OMAAGMEDBMF("Interactable", GDLEOKDBOJD.interactable, 120);
		GDLEOKDBOJD.readOnly = OMAAGMEDBMF("Read Only", GDLEOKDBOJD.readOnly, 120);
		GDLEOKDBOJD.text = NCEMBHFFKDC("Text", GDLEOKDBOJD.text, 120);
		GDLEOKDBOJD.characterLimit = AOAMDNMCKCN("Character Limit", GDLEOKDBOJD.characterLimit, 120);
		GDLEOKDBOJD.contentType = (InputField.ContentType)(object)DEMOGKPOMHH("Content Type", GDLEOKDBOJD.contentType);
		GDLEOKDBOJD.lineType = (InputField.LineType)(object)DEMOGKPOMHH("Line Type", GDLEOKDBOJD.lineType);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as InputField;
	}
}
