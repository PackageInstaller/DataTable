using IWanna;
using UnityEngine;

public static class CBGOEHPAFCL
{
	public static IWannaGameAbilityAttributeSet BKIFFJNGKJO(float CBLGHMBFBNA, float JLBFKMGDEGO, float CNFGFEDJNMB, float BKKACKICNBD, Vector4 PJNJHKBFNIF)
	{
		IWannaGameAbilityAttributeSet wannaGameAbilityAttributeSet = new IWannaGameAbilityAttributeSet();
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.Damage, 1f);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.WindupDuration, CBLGHMBFBNA);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.ActiveDuration, JLBFKMGDEGO);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.RecoveryDuration, CNFGFEDJNMB);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.EffectSpeed, BKKACKICNBD);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.HitboxCenterX, PJNJHKBFNIF.x);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.HitboxCenterY, PJNJHKBFNIF.y);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.HitboxSizeX, PJNJHKBFNIF.z);
		wannaGameAbilityAttributeSet.FEFCMDCNIAL(IWannaGameAbilityAttributeType.HitboxSizeY, PJNJHKBFNIF.w);
		return wannaGameAbilityAttributeSet;
	}
}
