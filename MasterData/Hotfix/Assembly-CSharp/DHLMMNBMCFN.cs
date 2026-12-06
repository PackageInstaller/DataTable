using UnityEngine;

[LEOAGHJNHIB(typeof(SphereCollider))]
internal sealed class DHLMMNBMCFN : EDGEICKCMLA
{
	private SphereCollider GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.isTrigger = OMAAGMEDBMF("Is Trigger", GDLEOKDBOJD.isTrigger, 120);
		FOBAMACEKJC("Material", GDLEOKDBOJD.sharedMaterial, 120);
		GDLEOKDBOJD.center = BKANKAOPEDN("Center", GDLEOKDBOJD.center, 120);
		GDLEOKDBOJD.radius = BHOMPMLGPDC("Radius", GDLEOKDBOJD.radius, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as SphereCollider;
	}
}
