using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

public class WorldTriggerArray : MonoBehaviourArray<WorldTrigger>
{
	private List<WorldTrigger> _list = new List<WorldTrigger>();

	protected override void Init()
	{
		_list.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			_list.Add(array[i]);
		}
	}

	protected override void Term()
	{
	}

	public int GetNowPlayerAffectedTriggerPriority()
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null && target.ActiveModel != null)
		{
			Collider component = target.ActiveModel.GetComponent<Collider>();
			if (component != null)
			{
				for (int i = 0; i < _list.Count; i++)
				{
					WorldTrigger worldTrigger = _list.get_Item(i);
					if (worldTrigger == null || !GLMisc.GetActive(worldTrigger) || worldTrigger.triggerEvent != "DramaSelector")
					{
						continue;
					}
					Collider component2 = worldTrigger.GetComponent<Collider>();
					if (!(component2 == null) && component2.bounds.Intersects(component.bounds) && worldTrigger.param.intParams.Length >= 3)
					{
						int num = worldTrigger.param.intParams[0];
						int result = worldTrigger.param.intParams[2];
						if (num == 0)
						{
							return result;
						}
					}
				}
			}
		}
		return -1;
	}

	public Dictionary<Transform, int> GetExploreTriggerInfo()
	{
		Dictionary<Transform, int> dictionary = new Dictionary<Transform, int>();
		for (int i = 0; i < _list.Count; i++)
		{
			WorldTrigger worldTrigger = _list.get_Item(i);
			if (!(worldTrigger == null) && !(worldTrigger.triggerEvent != "ExploreMark"))
			{
				int num = worldTrigger.param.GetInt(1);
				if (worldTrigger.param.GetInt(2) == 1 && (num == 1 || num == 2) && !dictionary.ContainsKey(worldTrigger.transform))
				{
					dictionary.Add(worldTrigger.transform, num);
				}
			}
		}
		return dictionary;
	}

	public int GetRandomNpcSpawnCounter()
	{
		int num = 0;
		for (int i = 0; i < _list.Count; i++)
		{
			WorldTrigger worldTrigger = _list.get_Item(i);
			if (worldTrigger == null || worldTrigger.triggerEvent != "EnableDDG")
			{
				continue;
			}
			string text = worldTrigger.param.GetAssetPath(0);
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			DungeonDesignGraph dungeonDesignGraph = Singleton<AssetsManager>.Get().Load<DungeonDesignGraph>(text);
			if (!(dungeonDesignGraph != null))
			{
				continue;
			}
			for (int j = 0; j < dungeonDesignGraph.nodes.Count; j++)
			{
				DDGN_do dDGN_do = dungeonDesignGraph.nodes.get_Item(j) as DDGN_do;
				if (dDGN_do == null)
				{
					continue;
				}
				for (int k = 0; k < dDGN_do.ListElement.Count; k++)
				{
					DDGN_doElement dDGN_doElement = dDGN_do.ListElement.get_Item(k);
					if (dDGN_doElement.MyType == EnumDDGN_doElement.GenMonster || dDGN_doElement.MyType == EnumDDGN_doElement.GenRandomMonster)
					{
						num++;
					}
				}
			}
		}
		if (num > 0)
		{
			num = Singleton<DCombatManager>.Get().Random(1, num + 1);
		}
		return num;
	}
}
