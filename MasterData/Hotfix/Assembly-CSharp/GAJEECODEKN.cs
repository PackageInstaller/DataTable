using UnityEngine;
using UnityEngine.Rendering;

[LEOAGHJNHIB(typeof(SkinnedMeshRenderer))]
internal sealed class GAJEECODEKN : EDGEICKCMLA
{
	private SkinnedMeshRenderer GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.receiveShadows = OMAAGMEDBMF("Receive Shadows", GDLEOKDBOJD.receiveShadows, 120);
		GDLEOKDBOJD.shadowCastingMode = (ShadowCastingMode)(object)DEMOGKPOMHH("Cast Shadows", GDLEOKDBOJD.shadowCastingMode);
		FOBAMACEKJC("Mesh", GDLEOKDBOJD.sharedMesh, 120);
		DOLDBKNDMDD("Bones", GDLEOKDBOJD.bones.Length.ToString(), 120);
		EKPONHFMPAI("Materials", GDLEOKDBOJD.sharedMaterials, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as SkinnedMeshRenderer;
	}
}
