using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AI/动画/AnimationTest")]
public class AnimationTest : ScriptableObject
{
	public NonSerializedObject<AnimationClip> Clip;

	public NonSerializedObject<AnimationClip> CombatIdle;
}
