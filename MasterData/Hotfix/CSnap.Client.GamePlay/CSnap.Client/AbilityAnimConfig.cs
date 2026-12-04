using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Client;

[Serializable]
public class AbilityAnimConfig
{
	[FormerlySerializedAs("SkillAnimDictionary")]
	[SerializeField]
	public SerializableDictionary<string, MontageAnim> AbilityAnimDictionary;

	public bool TryGetAbilityAnimInfo(string name, out MontageAnim montageAnim)
	{
		if (AbilityAnimDictionary == null)
		{
			Debug.LogError("SkillAnimDictionary为空，请检查动画配置");
			montageAnim = default;
			return false;
		}
		bool result = AbilityAnimDictionary.TryGetValue(name, out montageAnim);
		montageAnim.Speed = 1f;
		return result;
	}
}
