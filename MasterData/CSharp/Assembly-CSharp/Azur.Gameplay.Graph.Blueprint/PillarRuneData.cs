using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Graph.Blueprint;

public class PillarRuneData
{
	public const string Lock = "Lock";

	public const string LeadTo = "LeadTo";

	public List<int> runeObjIds = new List<int>();

	public List<int> runeGuideObjIds = new List<int>();

	public List<int> prePuzzleObjIds = new List<int>();

	public Dictionary<int, bool> runeLockConfig = new Dictionary<int, bool>();

	public List<int> runeOrderConfig = new List<int>();

	public Dictionary<int, int> prePuzzleRelateConfig = new Dictionary<int, int>();

	public Dictionary<int, bool> runeStates = new Dictionary<int, bool>();

	public Dictionary<int, bool> runeLockStates = new Dictionary<int, bool>();

	public PlayableUnit playableUnit;

	public void InitPlayable()
	{
		runeStates.Clear();
		runeLockStates.Clear();
		if (runeObjIds.Count == 0 || runeObjIds.Count != runeGuideObjIds.Count)
		{
			MJLog.LogError("符文石柱 玩法配置错误! 请策划检查", ELogModule.Playable);
			return;
		}
		foreach (int runeObjId in runeObjIds)
		{
			runeStates.Add(runeObjId, value: false);
		}
		foreach (KeyValuePair<int, int> item in prePuzzleRelateConfig)
		{
			runeLockStates.Add(item.Value, value: true);
		}
	}

	public (PillarRuneInteractResult Result, bool AllDone, int TargetIndex) OnRuneInteract(int entityId)
	{
		int num = -1;
		if (playableUnit != null)
		{
			foreach (PlayableObject item3 in playableUnit.FindAllPlayableObject())
			{
				if (item3.entity.data.entityId == entityId)
				{
					num = item3.id;
					break;
				}
			}
		}
		if (num < 0)
		{
			MJLog.LogError("石柱符文 交互对象错误", ELogModule.Playable);
			return default;
		}
		PillarRuneInteractResult item = PillarRuneInteractResult.None;
		if (runeLockStates.ContainsKey(num) && runeLockStates.get_Item(num))
		{
			item = PillarRuneInteractResult.InValid;
		}
		foreach (int item4 in runeOrderConfig)
		{
			if (!runeStates.get_Item(item4))
			{
				if (num == item4)
				{
					runeStates.set_Item(num, true);
					item = PillarRuneInteractResult.Success;
				}
				else
				{
					item = PillarRuneInteractResult.Fail;
				}
				break;
			}
		}
		bool item2 = true;
		foreach (KeyValuePair<int, bool> runeState in runeStates)
		{
			if (!runeState.Value)
			{
				item2 = false;
				break;
			}
		}
		return (Result: item, AllDone: item2, TargetIndex: num);
	}

	public void Reset()
	{
		foreach (int runeObjId in runeObjIds)
		{
			runeStates.Add(runeObjId, value: false);
		}
	}
}
