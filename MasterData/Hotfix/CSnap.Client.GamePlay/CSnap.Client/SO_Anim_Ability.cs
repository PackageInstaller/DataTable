#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(menuName = "AnimationScriptObject/SO_Skill")]
public class SO_Anim_Ability : ScriptableObject
{
	[Header("引用的其他技能动画配置")]
	public List<SO_Anim_Ability> referenceAnimAbilities = new List<SO_Anim_Ability>();

	public AbilityAnimConfig abilityAnimConfig;

	public bool TryGetAbilityAnim(string abilityName, out MontageAnim montageAnim)
	{
		bool flag = abilityAnimConfig.TryGetAbilityAnimInfo(abilityName, out montageAnim);
		if (!flag && referenceAnimAbilities != null && referenceAnimAbilities.Count > 0)
		{
			foreach (SO_Anim_Ability referenceAnimAbility in referenceAnimAbilities)
			{
				if (referenceAnimAbility == null)
				{
					Log.Error(name + "存在空引用!@策划修正配置");
					continue;
				}
				if (referenceAnimAbility.name == name)
				{
					Log.Error(name + "循环引用自身!@策划修正配置");
					continue;
				}
				flag = referenceAnimAbility.TryGetAbilityAnim(abilityName, out montageAnim);
				if (!flag)
				{
					continue;
				}
				break;
			}
		}
		return flag;
	}
}
