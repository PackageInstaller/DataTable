using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.Model;

public class LikeModel : IDataModel
{
	private Buddy _currentBuddy;

	private List<(CompLikeGift gift, int count)> _listSelect = new List<(CompLikeGift, int)>();

	private List<CompLikeGift> _listGift = new List<CompLikeGift>();

	private Dictionary<int, List<GameData_CharacterLikeMake>> _dictPerformance = new Dictionary<int, List<GameData_CharacterLikeMake>>();

	public Buddy CurrentBuddy
	{
		get
		{
			return _currentBuddy;
		}
		set
		{
			_currentBuddy = value;
			UpdatePerformance();
		}
	}

	public List<(CompLikeGift, int)> Select => _listSelect;

	public List<CompLikeGift> GiftList => _listGift;

	public void AddGift(int cItemId, int count)
	{
		ProtoData_Item itemOfCsvId = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(cItemId);
		if (itemOfCsvId == null || _listSelect == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _listSelect.Count; i++)
		{
			if (_listSelect.get_Item(i).Item1.Valid() && _listSelect.get_Item(i).Item1.Proto.itemId == itemOfCsvId.itemId)
			{
				_listSelect.set_Item(i, (_listSelect.get_Item(i).Item1, Mathf.Min(itemOfCsvId.itemNum, _listSelect.get_Item(i).Item2 + count)));
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_listSelect.Add((new CompLikeGift(itemOfCsvId), Mathf.Min(itemOfCsvId.itemNum, count)));
		}
	}

	public void ReduceGift(int cItemId, int count)
	{
		ProtoData_Item itemOfCsvId = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfCsvId(cItemId);
		if (itemOfCsvId == null || _listSelect == null)
		{
			return;
		}
		for (int i = 0; i < _listSelect.Count; i++)
		{
			if (_listSelect.get_Item(i).Item1.Valid() && _listSelect.get_Item(i).Item1.Proto.itemId == itemOfCsvId.itemId)
			{
				_listSelect.set_Item(i, (_listSelect.get_Item(i).Item1, Mathf.Max(0, _listSelect.get_Item(i).Item2 - count)));
				break;
			}
		}
	}

	public void ClearGift()
	{
		if (_listSelect == null)
		{
			return;
		}
		for (int num = _listSelect.Count - 1; num >= 0; num--)
		{
			if (_listSelect.get_Item(num).Item1.Valid())
			{
				_listSelect.set_Item(num, (_listSelect.get_Item(num).Item1, 0));
			}
			else
			{
				_listSelect.RemoveAt(num);
			}
		}
	}

	public void CleanUpGift()
	{
		if (_listSelect == null)
		{
			return;
		}
		for (int num = _listSelect.Count - 1; num >= 0; num--)
		{
			if (_listSelect.get_Item(num).Item1.Valid())
			{
				_listSelect.set_Item(num, (_listSelect.get_Item(num).Item1, Mathf.Min(_listSelect.get_Item(num).Item1.Proto.itemNum, _listSelect.get_Item(num).Item2)));
			}
			else
			{
				_listSelect.RemoveAt(num);
			}
		}
	}

	public void UpdateGiftPool()
	{
		_listGift.Clear();
		List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(104);
		if (itemOfType != null)
		{
			for (int i = 0; i < itemOfType.Count; i++)
			{
				_listGift.Add(new CompLikeGift(itemOfType.get_Item(i)));
			}
		}
		if (CurrentBuddy == null)
		{
			return;
		}
		List<int> loveGifts = CurrentBuddy.Archive.LoveGifts;
		_listGift.Sort((CompLikeGift x, CompLikeGift y) =>
		{
			if (loveGifts.Contains(x.Item.ID) && !loveGifts.Contains(y.Item.ID))
			{
				return -1;
			}
			if (!loveGifts.Contains(x.Item.ID) && loveGifts.Contains(y.Item.ID))
			{
				return 1;
			}
			return (x.Item.rare != y.Item.rare) ? (y.Item.rare - x.Item.rare) : (x.Item.ID - y.Item.ID);
		});
	}

	public List<GameData_CharacterLikeMake> GetPerformaceList(int type)
	{
		if (_dictPerformance == null)
		{
			return null;
		}
		_dictPerformance.TryGetValue(type, out var value);
		return value;
	}

	private void UpdatePerformance()
	{
		ClearPerformanceData();
		if (CurrentBuddy == null)
		{
			return;
		}
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterLikeMake> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_CharacterLikeMake gameData_CharacterLikeMake = dataList.get_Item(i);
			if (gameData_CharacterLikeMake.charaId != CurrentBuddy.ID)
			{
				continue;
			}
			if (_dictPerformance.ContainsKey(gameData_CharacterLikeMake.type))
			{
				if (_dictPerformance.get_Item(gameData_CharacterLikeMake.type) == null)
				{
					_dictPerformance.set_Item(gameData_CharacterLikeMake.type, new List<GameData_CharacterLikeMake>());
				}
				_dictPerformance.get_Item(gameData_CharacterLikeMake.type).Add(gameData_CharacterLikeMake);
			}
			else
			{
				_dictPerformance.Add(gameData_CharacterLikeMake.type, new List<GameData_CharacterLikeMake> { gameData_CharacterLikeMake });
			}
		}
	}

	private void ClearPerformanceData()
	{
		if (_dictPerformance == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<GameData_CharacterLikeMake>> item in _dictPerformance)
		{
			if (item.Value != null)
			{
				item.Value.Clear();
			}
		}
		_dictPerformance.Clear();
	}

	public void Reset()
	{
		CurrentBuddy = null;
		_listSelect.Clear();
	}

	public void Dispose()
	{
		CurrentBuddy = null;
		_listGift.Clear();
		_listGift = null;
		_listSelect.Clear();
		_listSelect = null;
		ClearPerformanceData();
	}
}
