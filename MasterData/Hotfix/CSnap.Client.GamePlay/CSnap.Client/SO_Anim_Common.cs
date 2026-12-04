using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AnimationScriptObject/SO_Anim_Common")]
public class SO_Anim_Common : ScriptableObject
{
	[SerializeField]
	public SerializableDictionary<string, CommonAnimInfo> AnimDictionary = new SerializableDictionary<string, CommonAnimInfo>();

	public bool TryGetAnim(string clipName, out CommonAnimInfo animInfo)
	{
		return AnimDictionary.TryGetValue(clipName, out animInfo);
	}
}
