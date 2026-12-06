using UnityEngine;

[LEOAGHJNHIB(typeof(Camera))]
internal sealed class MKJDAJONIAJ : EDGEICKCMLA
{
	private Camera GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Camera;
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.clearFlags = (CameraClearFlags)(object)DEMOGKPOMHH("Clear Flags", GDLEOKDBOJD.clearFlags);
		GDLEOKDBOJD.fieldOfView = BHOMPMLGPDC("Field Of View", GDLEOKDBOJD.fieldOfView, 120);
		GDLEOKDBOJD.nearClipPlane = BHOMPMLGPDC("Clipping Planes Near", GDLEOKDBOJD.nearClipPlane, 120);
		GDLEOKDBOJD.farClipPlane = BHOMPMLGPDC("Clipping Planes Far", GDLEOKDBOJD.farClipPlane, 120);
		GDLEOKDBOJD.depth = BHOMPMLGPDC("Depth", GDLEOKDBOJD.depth, 120);
		FOBAMACEKJC("Target Texture", GDLEOKDBOJD.targetTexture, 120);
		GDLEOKDBOJD.useOcclusionCulling = OMAAGMEDBMF("Occlusion Culling", GDLEOKDBOJD.useOcclusionCulling, 120);
	}
}
