using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Model;

public class GrowupModel : IDataModel
{
	public BuddyUpgradeData BuddyUpgradeDataCache = new BuddyUpgradeData();

	private int _oriBuddyId;

	private List<GameData_CharacterPlayer> _listBuddy = new List<GameData_CharacterPlayer>();

	private SortType _sortType = SortType.Level;

	private SortOrder _sortOrder;

	private List<Buddy> _listOptionBuddy = new List<Buddy>();

	public int Current { get; set; }

	public int Ori => _oriBuddyId;

	public SortType SortType => _sortType;

	public SortOrder SortOrder => _sortOrder;

	public Buddy CurrentBuddy
	{
		get
		{
			Buddy buddy = GetOptionBuddy(Current);
			if (buddy == null)
			{
				buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(Current);
			}
			return buddy;
		}
	}

	public void SwitchBuddy(int current)
	{
		_oriBuddyId = Current;
		Current = current;
	}

	public void ResetOptionBuddy(List<Buddy> options)
	{
		_listOptionBuddy.Clear();
		if (options != null)
		{
			for (int i = 0; i < options.Count; i++)
			{
				_listOptionBuddy.Add(options.get_Item(i));
			}
		}
	}

	public Buddy GetOptionBuddy(int buddyId)
	{
		Buddy result = null;
		if (_listOptionBuddy != null)
		{
			for (int i = 0; i < _listOptionBuddy.Count; i++)
			{
				if (_listOptionBuddy.get_Item(i).ID == buddyId)
				{
					result = _listOptionBuddy.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public GameData_CharacterPlayer GetBuddyData(int buddyId)
	{
		GameData_CharacterPlayer result = null;
		if (_listBuddy.Count > 0)
		{
			for (int i = 0; i < _listBuddy.Count; i++)
			{
				if (_listBuddy.get_Item(i).ID == buddyId)
				{
					result = _listBuddy.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public int GetBuddyIndex(int buddyId)
	{
		int result = -1;
		if (_listBuddy != null)
		{
			for (int i = 0; i < _listBuddy.Count; i++)
			{
				if (_listBuddy.get_Item(i) != null && _listBuddy.get_Item(i).ID == buddyId)
				{
					result = i;
					break;
				}
			}
		}
		return result;
	}

	public GameData_CharacterPlayer GetBuddyDataByIndex(int index)
	{
		if (index < 0)
		{
			return null;
		}
		GameData_CharacterPlayer result = null;
		if (_listBuddy != null && index < _listBuddy.Count)
		{
			result = _listBuddy.get_Item(index);
		}
		return result;
	}

	public List<GameData_CharacterPlayer> GetBuddyList(bool isHave = false)
	{
		if (isHave)
		{
			List<GameData_CharacterPlayer> list = new List<GameData_CharacterPlayer>();
			for (int i = 0; i < _listBuddy.Count; i++)
			{
				if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(_listBuddy.get_Item(i).ID) != null)
				{
					list.Add(_listBuddy.get_Item(i));
				}
			}
			return list;
		}
		return _listBuddy;
	}

	public void SetSortType(SortType sortType, SortOrder order)
	{
		_sortType = sortType;
		_sortOrder = order;
		SortData();
	}

	public void UpdateListData()
	{
		_listBuddy.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterPlayer> dataList);
		if (_listOptionBuddy != null)
		{
			for (int i = 0; i < _listOptionBuddy.Count; i++)
			{
				_listBuddy.Add(_listOptionBuddy.get_Item(i).Data);
			}
		}
		for (int j = 0; j < dataList.Count; j++)
		{
			if ((Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(dataList.get_Item(j).ID) != null || GlobalConfig.OpendBuddyId.Contains(dataList.get_Item(j).ID)) && Singleton<DataHub>.Get().GetData<GameData_Character>(dataList.get_Item(j).ID) != null)
			{
				_listBuddy.Add(dataList.get_Item(j));
			}
		}
	}

	public void SortData()
	{
		int order = ((_sortOrder != SortOrder.Descend) ? 1 : (-1));
		Player self = Singleton<PlayerManager>.Get().Master;
		_listBuddy?.Sort((GameData_CharacterPlayer x, GameData_CharacterPlayer y) =>
		{
			Buddy optionBuddy = GetOptionBuddy(x.ID);
			Buddy optionBuddy2 = GetOptionBuddy(y.ID);
			if (optionBuddy != null && optionBuddy2 != null)
			{
				int compareFactor = GetCompareFactor(optionBuddy, _sortType);
				int compareFactor2 = GetCompareFactor(optionBuddy2, _sortType);
				if (compareFactor == compareFactor2)
				{
					return x.sortValue - y.sortValue;
				}
				return order * (compareFactor - compareFactor2);
			}
			if (optionBuddy != null && optionBuddy2 == null)
			{
				return -1;
			}
			if (optionBuddy == null && optionBuddy2 != null)
			{
				return 1;
			}
			optionBuddy = self.BuddySubSystem.GetBuddy(x.ID);
			optionBuddy2 = self.BuddySubSystem.GetBuddy(y.ID);
			int num = 0;
			int num2 = 0;
			if (optionBuddy != null)
			{
				num = GetCompareFactor(optionBuddy, _sortType);
				num2 = 1;
			}
			else
			{
				num = GetCompareFactor(x, _sortType);
			}
			int num3 = 0;
			int num4 = 0;
			if (optionBuddy2 != null)
			{
				num3 = GetCompareFactor(optionBuddy2, _sortType);
				num4 = 1;
			}
			else
			{
				num3 = GetCompareFactor(y, _sortType);
			}
			return (num4 == num2) ? ((num == num3) ? (x.sortValue - y.sortValue) : (order * (num - num3))) : (num4 - num2);
		});
	}

	public void Reset()
	{
		_oriBuddyId = 0;
		_listBuddy.Clear();
		_listOptionBuddy.Clear();
		SortData();
		if (_listBuddy.Count > 0)
		{
			Current = _listBuddy.get_Item(0).ID;
		}
		else
		{
			Current = 0;
		}
	}

	private int GetCompareFactor(Buddy buddy, SortType type)
	{
		int result = 0;
		if (buddy == null)
		{
			return result;
		}
		switch (type)
		{
		case SortType.Level:
			result = buddy.Level * 1000 + buddy.Stars;
			break;
		case SortType.Star:
			result = buddy.Stars * 1000 + buddy.Level;
			break;
		}
		return result;
	}

	private int GetCompareFactor(GameData_CharacterPlayer buddyData, SortType type)
	{
		int result = 0;
		if (buddyData == null)
		{
			return result;
		}
		switch (type)
		{
		case SortType.Level:
			result = 1000 + buddyData.buddyStar;
			break;
		case SortType.Star:
			result = buddyData.buddyStar;
			break;
		}
		return result;
	}

	public void Dispose()
	{
		_oriBuddyId = 0;
		Current = 0;
		_listBuddy.Clear();
		_listBuddy = null;
		_listOptionBuddy.Clear();
		_listOptionBuddy = null;
	}
}
