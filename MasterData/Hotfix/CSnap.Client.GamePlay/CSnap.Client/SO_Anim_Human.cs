using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AnimationScriptObject/SO_Human")]
public class SO_Anim_Human : ScriptableObject
{
	public SO_Anim_RoleCommon roleCommonAnimConfig;

	public FHumanAnim Anims;

	public FRoleCommonAnim GetRoleCommonAnim()
	{
		return roleCommonAnimConfig.Anims;
	}

	public FWeaponAnim GetWeaponAnim()
	{
		return Anims.WeaponAnim;
	}

	public FChaAnim GetChaAnim()
	{
		return Anims.ChaAnim;
	}

	public FWeaponAndChaAnim GetWeaponAndChaAnim()
	{
		return Anims.WeaponAndChaAnim;
	}
}
