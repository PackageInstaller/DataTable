using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(Toggle))]
internal sealed class CADGIPPANMO : EDGEICKCMLA
{
	private Toggle GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.interactable = OMAAGMEDBMF("Interactable", GDLEOKDBOJD.interactable, 120);
		GDLEOKDBOJD.isOn = OMAAGMEDBMF("Is On", GDLEOKDBOJD.isOn, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Toggle;
	}
}
