using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Filter;

[Serializable]
public class FilterTargetData
{
	public EFilterTargetType filterTargetType;

	public int id = 300071;

	[GameplayTag("")]
	public GameplayTag gameplayTag;

	public void Deserialize(string str)
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		str.ToListString(list, ';');
		if (list.Count == 0)
		{
			filterTargetType = EFilterTargetType.None;
		}
		else
		{
			Converter.TryParseInt(list.get_Item(0), out var result);
			filterTargetType = (EFilterTargetType)result;
			switch (filterTargetType)
			{
			case EFilterTargetType.EnemyId:
				if (list.Count > 1)
				{
					Converter.TryParseInt(list.get_Item(1), out id);
				}
				break;
			case EFilterTargetType.GameplayTag:
				if (list.Count > 1)
				{
					gameplayTag = new GameplayTag(list.get_Item(1));
				}
				break;
			case EFilterTargetType.SpawnerId:
				if (list.Count > 1)
				{
					Converter.TryParseInt(list.get_Item(1), out id);
				}
				break;
			}
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
	}

	public string Serialize()
	{
		return filterTargetType switch
		{
			EFilterTargetType.EnemyId => $"{(int)filterTargetType};{id}", 
			EFilterTargetType.GameplayTag => $"{(int)filterTargetType};{gameplayTag}", 
			EFilterTargetType.AnyEnemy => $"{(int)filterTargetType}", 
			EFilterTargetType.SpawnerId => $"{(int)filterTargetType};{id}", 
			_ => "", 
		};
	}

	public FilterTargetData()
	{
		filterTargetType = EFilterTargetType.None;
	}

	public FilterTargetData(bool isTemplate)
	{
		if (isTemplate)
		{
			filterTargetType = EFilterTargetType.EnemyId;
		}
		else
		{
			filterTargetType = EFilterTargetType.None;
		}
	}
}
