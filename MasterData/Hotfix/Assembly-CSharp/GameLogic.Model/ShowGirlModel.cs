using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class ShowGirlModel : IDataModel
{
	private List<Buddy> _listShowGirl = new List<Buddy>();

	private Buddy[] _cache = new Buddy[ShowGirlSystem.SHOWGIRL_MAX];

	private Buddy[] _arrBuddy = new Buddy[ShowGirlSystem.SHOWGIRL_MAX];

	public int CacheSchemaId { get; set; }

	public int Seat { get; set; }

	public Buddy Current
	{
		get
		{
			if (Seat >= _arrBuddy.Length)
			{
				return null;
			}
			return _arrBuddy[Seat];
		}
	}

	public Buddy Select
	{
		get
		{
			if (Seat >= _cache.Length)
			{
				return null;
			}
			return _cache[Seat];
		}
	}

	public List<Buddy> ListShowGirl => _listShowGirl;

	public Buddy[] Cache => _cache;

	public Buddy[] ShowGirl => _arrBuddy;

	public void UpdateShowGirlsList()
	{
		_listShowGirl.Clear();
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		if (collection == null)
		{
			return;
		}
		for (int i = 0; i < collection.Length; i++)
		{
			if (CheckShowGirlIsAdd(collection[i].BindChar.Data.ID))
			{
				_listShowGirl.Add(collection[i]);
			}
		}
	}

	public void RefreshShowGirlSeat()
	{
		for (int i = 0; i < _arrBuddy.Length; i++)
		{
			ShowGirl showGirl = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirl(i);
			if (showGirl != null && showGirl.Core != null)
			{
				_arrBuddy[i] = showGirl.Core.OwnerBuddy;
			}
			else
			{
				_arrBuddy[i] = null;
			}
		}
	}

	public void SelectShowGirl(Buddy select)
	{
		ResetCache();
		int num = -1;
		if (select != null)
		{
			for (int i = 0; i < _cache.Length; i++)
			{
				if (_cache[i] == select)
				{
					num = i;
					break;
				}
			}
		}
		if (Seat < _cache.Length)
		{
			if (num < _cache.Length && num >= 0)
			{
				_cache[num] = _cache[Seat];
			}
			_cache[Seat] = select;
		}
	}

	public void ConfirmCache()
	{
		for (int i = 0; i < _cache.Length; i++)
		{
			_arrBuddy[i] = _cache[i];
		}
	}

	public void ResetCache()
	{
		for (int i = 0; i < _arrBuddy.Length; i++)
		{
			_cache[i] = _arrBuddy[i];
		}
	}

	public bool CheckIsSameScene(int seat)
	{
		if (seat <= 1)
		{
			if (Seat <= 1)
			{
				return true;
			}
			return false;
		}
		return seat == Seat;
	}

	public bool CheckIsChange()
	{
		ShowGirlSystem showGirlSystem = Singleton<PlayerManager>.Get().Master.ShowGirlSystem;
		bool result = false;
		for (int i = 0; i < _arrBuddy.Length; i++)
		{
			ShowGirl showGirl = showGirlSystem.GetShowGirl(i);
			if ((_arrBuddy[i] == null && showGirl != null) || (_arrBuddy[i] != null && showGirl == null) || (_arrBuddy[i] != null && showGirl != null && _arrBuddy[i].ID != showGirl.Core.OwnerBuddy.ID))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void Dispose()
	{
		_listShowGirl.Clear();
		_listShowGirl = null;
		for (int i = 0; i < _arrBuddy.Length; i++)
		{
			_arrBuddy[i] = null;
		}
		_arrBuddy = null;
		for (int j = 0; j < _cache.Length; j++)
		{
			_cache[j] = null;
		}
		_cache = null;
	}

	public void Reset()
	{
		Seat = 0;
		UpdateShowGirlsList();
	}

	private bool CheckShowGirlIsAdd(int girlId)
	{
		bool result = false;
		for (int i = 0; i < GlobalConfig.OpenShowGirlId.Count; i++)
		{
			if (GlobalConfig.OpenShowGirlId.get_Item(i) == girlId)
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
