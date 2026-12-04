using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(fileName = "SO_OverrideChaAnim_", menuName = "AnimationScriptObject/SO_Anim_Cha")]
public class SO_Anim_Character : ScriptableObject
{
	public FChaAnim Anims;
}
