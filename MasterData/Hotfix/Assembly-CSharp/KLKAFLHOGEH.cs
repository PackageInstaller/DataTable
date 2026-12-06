using UnityEngine;

[LEOAGHJNHIB(typeof(Rigidbody))]
internal sealed class KLKAFLHOGEH : EDGEICKCMLA
{
	private Rigidbody GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Rigidbody;
	}

	public override void BEGKLNCAFOL()
	{
		GDLEOKDBOJD.mass = BHOMPMLGPDC("Mass", GDLEOKDBOJD.mass, 120);
		GDLEOKDBOJD.drag = BHOMPMLGPDC("Drag", GDLEOKDBOJD.drag, 120);
		GDLEOKDBOJD.angularDrag = BHOMPMLGPDC("Angular Drag", GDLEOKDBOJD.angularDrag, 120);
		GDLEOKDBOJD.useGravity = OMAAGMEDBMF("Use Gravity", GDLEOKDBOJD.useGravity, 120);
		GDLEOKDBOJD.isKinematic = OMAAGMEDBMF("Is Kinematic", GDLEOKDBOJD.isKinematic, 120);
		GDLEOKDBOJD.velocity = BKANKAOPEDN("Velocity", GDLEOKDBOJD.velocity, 120);
	}
}
