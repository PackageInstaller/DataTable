using UnityEngine;
using UnityEngine.Rendering;

[LEOAGHJNHIB(typeof(MeshRenderer))]
internal sealed class JAEMBCLEMGA : EDGEICKCMLA
{
	private MeshRenderer GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.receiveShadows = OMAAGMEDBMF("Receive Shadows", GDLEOKDBOJD.receiveShadows, 120);
		GDLEOKDBOJD.shadowCastingMode = (ShadowCastingMode)(object)DEMOGKPOMHH("Cast Shadows", GDLEOKDBOJD.shadowCastingMode);
		EKPONHFMPAI("Materials", GDLEOKDBOJD.sharedMaterials, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as MeshRenderer;
	}
}
