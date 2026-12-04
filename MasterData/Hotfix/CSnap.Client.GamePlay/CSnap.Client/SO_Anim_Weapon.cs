using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(fileName = "SO_OverrideWeaponAnim_", menuName = "AnimationScriptObject/SO_Anim_Weapon")]
public class SO_Anim_Weapon : ScriptableObject
{
	public FWeaponAnim Anims;
}
