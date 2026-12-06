using UnityEngine;

[LEOAGHJNHIB(typeof(CharacterController))]
internal sealed class OALMLBGIDNH : EDGEICKCMLA
{
	private CharacterController GDLEOKDBOJD;

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		GDLEOKDBOJD.isTrigger = OMAAGMEDBMF("Is Trigger", GDLEOKDBOJD.isTrigger, 120);
		GDLEOKDBOJD.center = BKANKAOPEDN("Center", GDLEOKDBOJD.center, 120);
		GDLEOKDBOJD.radius = BHOMPMLGPDC("Radius", GDLEOKDBOJD.radius, 120);
		GDLEOKDBOJD.height = BHOMPMLGPDC("Height", GDLEOKDBOJD.height, 120);
		OMAAGMEDBMF("Is Grounded", GDLEOKDBOJD.isGrounded, 120);
		BKANKAOPEDN("Velocity", GDLEOKDBOJD.velocity, 120);
	}

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as CharacterController;
	}
}
