using UnityEngine;

[LEOAGHJNHIB(typeof(CapsuleCollider))]
internal sealed class OLMMOEDENPM : EDGEICKCMLA
{
	private CapsuleCollider GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as CapsuleCollider;
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.isTrigger = OMAAGMEDBMF("Is Trigger", GDLEOKDBOJD.isTrigger, 120);
		FOBAMACEKJC("Material", GDLEOKDBOJD.sharedMaterial, 120);
		GDLEOKDBOJD.center = BKANKAOPEDN("Center", GDLEOKDBOJD.center, 120);
		GDLEOKDBOJD.radius = BHOMPMLGPDC("Radius", GDLEOKDBOJD.radius, 120);
		GDLEOKDBOJD.height = BHOMPMLGPDC("Height", GDLEOKDBOJD.height, 120);
	}
}
