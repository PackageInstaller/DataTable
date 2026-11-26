using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class Randomizer : ScriptableObject
{
	public List<RandomAvatar> RandomAvatars = new List<RandomAvatar>();

	public int RandomCount => RandomAvatars.Count;

	public RandomAvatar GetRandomAvatar()
	{
		if (RandomAvatars.Count == 1)
		{
			return RandomAvatars.get_Item(0);
		}
		if (RandomAvatars.Count == 0)
		{
			return null;
		}
		int num = 0;
		foreach (RandomAvatar randomAvatar in RandomAvatars)
		{
			num += randomAvatar.Chance;
		}
		foreach (RandomAvatar randomAvatar2 in RandomAvatars)
		{
			if (Random.Range(0, num) < randomAvatar2.Chance)
			{
				return randomAvatar2;
			}
		}
		return RandomAvatars.get_Item(RandomAvatars.Count - 1);
	}
}
