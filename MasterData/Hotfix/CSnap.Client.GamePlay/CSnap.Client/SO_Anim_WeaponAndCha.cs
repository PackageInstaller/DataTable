using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(fileName = "SO_OverrideWeaponAndChaAnim_", menuName = "AnimationScriptObject/SO_Anim_WeaponAndCha")]
public class SO_Anim_WeaponAndCha : ScriptableObject
{
	public FWeaponAndChaAnim Anims;
}
