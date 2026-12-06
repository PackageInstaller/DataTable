using UnityEngine;

[LEOAGHJNHIB(typeof(Animator))]
internal sealed class PIFPKHJDKPK : EDGEICKCMLA
{
	private Animator GDLEOKDBOJD;

	public override void KEINKKPOJNL()
	{
		GDLEOKDBOJD = KKGEHCPMFDC as Animator;
	}

	public override void BEGKLNCAFOL()
	{
		GUI.contentColor = (GDLEOKDBOJD.enabled ? Color.white : Color.gray);
		GDLEOKDBOJD.enabled = OMAAGMEDBMF("Enabled", GDLEOKDBOJD.enabled, 120);
		FOBAMACEKJC("Controller", GDLEOKDBOJD.runtimeAnimatorController, 120);
		FOBAMACEKJC("Avatar", GDLEOKDBOJD.avatar, 120);
		GDLEOKDBOJD.applyRootMotion = OMAAGMEDBMF("Apply Root Motion", GDLEOKDBOJD.applyRootMotion, 120);
		GDLEOKDBOJD.updateMode = (AnimatorUpdateMode)(object)DEMOGKPOMHH("Update Mode", GDLEOKDBOJD.updateMode);
		GDLEOKDBOJD.cullingMode = (AnimatorCullingMode)(object)DEMOGKPOMHH("Culling Mode", GDLEOKDBOJD.cullingMode);
		GDLEOKDBOJD.speed = BHOMPMLGPDC("Speed", GDLEOKDBOJD.speed, 120);
	}
}
