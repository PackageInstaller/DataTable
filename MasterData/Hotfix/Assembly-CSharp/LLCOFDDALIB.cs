using UnityEngine;
using UnityEngine.UI;

[LEOAGHJNHIB(typeof(Slider))]
internal sealed class LLCOFDDALIB : EDGEICKCMLA
{
	private Slider GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.interactable = OMAAGMEDBMF("Interactable", GDLEOKDBOJD.interactable, 120);
		GDLEOKDBOJD.direction = (Slider.Direction)(object)DEMOGKPOMHH("Direction", GDLEOKDBOJD.direction);
		GDLEOKDBOJD.minValue = BHOMPMLGPDC("Min Value", GDLEOKDBOJD.minValue, 120);
		GDLEOKDBOJD.maxValue = BHOMPMLGPDC("Max Value", GDLEOKDBOJD.maxValue, 120);
		GDLEOKDBOJD.wholeNumbers = OMAAGMEDBMF("Whole Numbers", GDLEOKDBOJD.wholeNumbers, 120);
		GUILayout.BeginHorizontal();
		GUILayout.Label("Value", GUILayout.Width(120f));
		GDLEOKDBOJD.value = GUILayout.HorizontalSlider(GDLEOKDBOJD.value, GDLEOKDBOJD.minValue, GDLEOKDBOJD.maxValue);
		GUILayout.EndHorizontal();
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Slider;
	}
}
