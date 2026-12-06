using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;

namespace App.GameLogic.Model;

public class RogueTalentModel : IDataModel
{
	private Dictionary<int, bool> _activedInfoDic = new Dictionary<int, bool>();

	public List<List<int>> _groupList = new List<List<int>>();

	private int _talentPoint;

	private int _leftTalentPoint;

	public Dictionary<int, bool> ActivedInfoDic => _activedInfoDic;

	public List<List<int>> GroupList => _groupList;

	public int LeftTalentPoint => _leftTalentPoint;

	public void Reset()
	{
		_activedInfoDic.Clear();
		_groupList.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_RogueTalent> dataList);
		List<int> list = new List<int>();
		_groupList.Add(list);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_RogueTalent gameData_RogueTalent = dataList.get_Item(i);
			if (i > 0 && i % 4 == 0)
			{
				list = new List<int>();
				_groupList.Add(list);
			}
			list.Add(gameData_RogueTalent.ID);
			_activedInfoDic.Add(gameData_RogueTalent.ID, value: false);
		}
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		RefreshTalentActiveInfo(rogueBase.info.talents);
		RefreshTalentPoint(rogueBase.info.talentPoint);
	}

	public void RefreshTalentInfo()
	{
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		RefreshTalentActiveInfo(rogueBase.info.talents);
		RefreshTalentPoint(rogueBase.info.talentPoint);
	}

	private void RefreshTalentActiveInfo(int[] activedIds)
	{
		if (activedIds == null)
		{
			return;
		}
		foreach (int key in activedIds)
		{
			if (_activedInfoDic.ContainsKey(key))
			{
				_activedInfoDic.set_Item(key, true);
			}
		}
	}

	private void RefreshTalentPoint(int talentPoint)
	{
		_talentPoint = talentPoint;
		int num = 0;
		foreach (KeyValuePair<int, bool> item in _activedInfoDic)
		{
			if (item.Value)
			{
				GameData_RogueTalent data = Singleton<DataHub>.Get().GetData<GameData_RogueTalent>(item.Key);
				num += data.cost;
			}
		}
		_leftTalentPoint = _talentPoint - num;
	}

	public bool IsActived(int id)
	{
		if (_activedInfoDic.TryGetValue(id, out var value))
		{
			return value;
		}
		return false;
	}

	public int GetTalentStatus(int id)
	{
		if (IsActived(id))
		{
			return 3;
		}
		GameData_RogueTalent data = Singleton<DataHub>.Get().GetData<GameData_RogueTalent>(id);
		foreach (int item in data.parent.ParseIntFromStr_cache())
		{
			if (!IsActived(item))
			{
				return 0;
			}
		}
		if (data.cost <= LeftTalentPoint)
		{
			return 2;
		}
		return 1;
	}

	public void Dispose()
	{
	}
}
