using UnityEngine;

[LEOAGHJNHIB(typeof(Light))]
internal sealed class EAHMMLEAJGN : EDGEICKCMLA
{
	private Light GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.type = (LightType)(object)DEMOGKPOMHH("Type", GDLEOKDBOJD.type);
		if (GDLEOKDBOJD.type != LightType.Directional)
		{
			GDLEOKDBOJD.range = BHOMPMLGPDC("Range", GDLEOKDBOJD.range, 120);
		}
		if (GDLEOKDBOJD.type == LightType.Spot)
		{
			GDLEOKDBOJD.spotAngle = BHOMPMLGPDC("Spot Angle", GDLEOKDBOJD.spotAngle, 120);
		}
		GDLEOKDBOJD.intensity = BHOMPMLGPDC("Intensity", GDLEOKDBOJD.intensity, 120);
		GDLEOKDBOJD.shadows = (LightShadows)(object)DEMOGKPOMHH("Shadow Type", GDLEOKDBOJD.shadows);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Light;
	}
}
