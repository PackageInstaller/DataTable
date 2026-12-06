using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffGroupSetter : MonoBehaviour
{
	[TextArea(5, 10)]
	public string ids;

	[TextArea(5, 10)]
	public string ids2;

	public string awaken;

	public string talent;

	public string str;

	public bool isTestMagic;

	public float Hue = 1f;

	public float Saturation = 1f;

	public float Intensity = 1f;

	private void OnEnter()
	{
		List<int> list = ids.ParseIntFromStr_noCache(';');
		List<int> list2 = ids2.ParseIntFromStr_noCache(';');
		foreach (DCombater combater in Singleton<DCombatManager>.Get().GetCampCombaters())
		{
			if (!combater.Alive)
			{
				continue;
			}
			list2.ForEach((int x) =>
			{
				combater.CreateBuffGroup(x);
			});
			if (combater.IsPlayer)
			{
				list.ForEach((int x) =>
				{
					combater.CreateBuffGroup(x);
				});
			}
			combater.CheckSkillAux(1, combater, null);
		}
	}

	private void SetAT()
	{
		if (!awaken.IsNullOrEmpty())
		{
			string[] array = awaken.Split(' ');
			if (array.Length == 2)
			{
				int result = 0;
				int result2 = 0;
				int.TryParse(array[0], out result);
				int.TryParse(array[1], out result2);
				Singleton<CharacterManager>.Get().SetCharacterAwakenLevel(result, result2);
			}
		}
		if (!talent.IsNullOrEmpty())
		{
			string[] array2 = talent.Split(' ');
			if (array2.Length == 3)
			{
				int result3 = 0;
				int result4 = 0;
				bool result5 = false;
				int.TryParse(array2[0], out result3);
				int.TryParse(array2[1], out result4);
				bool.TryParse(array2[2], out result5);
				Singleton<CharacterManager>.Get().SetCharacterTalentState(result3, result4, result5);
			}
		}
	}

	private void Jump()
	{
		HelperGotoUI.Go(str);
	}

	private void SetTestEffect()
	{
		Singleton<DCombatEffectManager>.Get().isTestMagic = isTestMagic;
		if (isTestMagic)
		{
			DoEffect();
		}
	}

	private void DoEffect()
	{
		Shader.EnableKeyword("_MAGIC_COLOR");
		Shader.SetGlobalVector("_DyeValue", new Vector3(Hue, Saturation, Intensity));
	}
}
