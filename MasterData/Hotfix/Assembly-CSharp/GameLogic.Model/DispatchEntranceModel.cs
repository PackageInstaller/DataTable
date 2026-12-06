using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.Model;

public class DispatchEntranceModel : IDataModel
{
	private CompDispatch _current = CompDispatch.Default;

	private List<Buddy> _listBuddy = new List<Buddy>();

	private List<Buddy> _team = new List<Buddy>();

	private List<Buddy> _copyTeam = new List<Buddy>();

	public CompDispatch Current => _current;

	public List<Buddy> BuddyList => _listBuddy;

	public List<Buddy> Team => _team;

	public List<Buddy> CopyTeam => _copyTeam;

	public void RefreshBuddyList(bool shard)
	{
		_listBuddy.Clear();
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		for (int i = 0; i < collection.Length; i++)
		{
			if ((!shard || !_current.Valid() || _current.DispatchCharacter == null || collection[i].Stars <= _current.DispatchCharacter.rare) && (!shard || !Singleton<DispatchManager>.Get().CheckIsJoinShardDispatch(collection[i].ID)) && !Singleton<DispatchManager>.Get().CheckBuddyInDispatch(collection[i].ID))
			{
				_listBuddy.Add(collection[i]);
			}
		}
		_listBuddy.Sort((Buddy x, Buddy y) => (x.Stars != y.Stars) ? (y.Stars - x.Stars) : (x.ID - y.ID));
	}

	public void SetCurrent(CompDispatch select)
	{
		_current = select;
		if (_current.DispatchCharacter != null)
		{
			RefreshBuddyList(shard: true);
		}
		else
		{
			RefreshBuddyList(shard: false);
		}
	}

	public void ResetTeam()
	{
		_team.Clear();
		if (_current.Valid() && _current.Team != null)
		{
			for (int i = 0; i < _current.Team.Count; i++)
			{
				_team.Add(_current.Team.get_Item(i));
			}
		}
		_copyTeam.Clear();
	}

	public void PrepareTeam()
	{
		_copyTeam.Clear();
		for (int i = 0; i < _team.Count; i++)
		{
			_copyTeam.Add(_team.get_Item(i));
		}
	}

	public void QuickAdjustTeam()
	{
		_copyTeam.Clear();
		List<GameData_DispatchCondition> dispatchCond = GetDispatchCond();
		for (int i = 0; i < dispatchCond.Count; i++)
		{
			if (_copyTeam.Count >= _current.Dispatch.characterNumMax)
			{
				break;
			}
			GameData_DispatchCondition gameData_DispatchCondition = dispatchCond.get_Item(i);
			if (gameData_DispatchCondition == null)
			{
				continue;
			}
			if (gameData_DispatchCondition.type == 1)
			{
				int num = 0;
				for (int j = 0; j < _copyTeam.Count; j++)
				{
					if (_copyTeam.get_Item(j) != null && _copyTeam.get_Item(j).Trait == gameData_DispatchCondition.key)
					{
						num++;
					}
				}
				for (int k = 0; k < _listBuddy.Count; k++)
				{
					if (num >= gameData_DispatchCondition.value)
					{
						break;
					}
					if (_copyTeam.Count >= _current.Dispatch.characterNumMax)
					{
						break;
					}
					if (_listBuddy.get_Item(k).Trait == gameData_DispatchCondition.key && !_copyTeam.Contains(_listBuddy.get_Item(k)))
					{
						_copyTeam.Add(_listBuddy.get_Item(k));
						num++;
					}
				}
			}
			else if (gameData_DispatchCondition.type == 2)
			{
				int num2 = 0;
				for (int l = 0; l < _copyTeam.Count; l++)
				{
					if (_copyTeam.get_Item(l) != null && _copyTeam.get_Item(l).ElementType == gameData_DispatchCondition.key.ToString())
					{
						num2++;
					}
				}
				for (int m = 0; m < _listBuddy.Count; m++)
				{
					if (num2 >= gameData_DispatchCondition.value)
					{
						break;
					}
					if (_copyTeam.Count >= _current.Dispatch.characterNumMax)
					{
						break;
					}
					if (_listBuddy.get_Item(m).ElementType == gameData_DispatchCondition.key.ToString() && !_copyTeam.Contains(_listBuddy.get_Item(m)))
					{
						_copyTeam.Add(_listBuddy.get_Item(m));
						num2++;
					}
				}
			}
			else if (gameData_DispatchCondition.type == 3)
			{
				int num3 = 0;
				for (int n = 0; n < _copyTeam.Count; n++)
				{
					if (_copyTeam.get_Item(n) != null && _copyTeam.get_Item(n).Data.gender == gameData_DispatchCondition.key)
					{
						num3++;
					}
				}
				for (int num4 = 0; num4 < _listBuddy.Count; num4++)
				{
					if (num3 >= gameData_DispatchCondition.value)
					{
						break;
					}
					if (_copyTeam.Count >= _current.Dispatch.characterNumMax)
					{
						break;
					}
					if (_listBuddy.get_Item(num4).Data.gender == gameData_DispatchCondition.key && !_copyTeam.Contains(_listBuddy.get_Item(num4)))
					{
						_copyTeam.Add(_listBuddy.get_Item(num4));
						num3++;
					}
				}
			}
			else if (gameData_DispatchCondition.type == 4)
			{
				int num5 = 0;
				for (int num6 = 0; num6 < _copyTeam.Count; num6++)
				{
					if (_copyTeam.get_Item(num6) != null && _copyTeam.get_Item(num6).Level >= gameData_DispatchCondition.key)
					{
						num5++;
					}
				}
				for (int num7 = 0; num7 < _listBuddy.Count; num7++)
				{
					if (num5 >= gameData_DispatchCondition.value)
					{
						break;
					}
					if (_copyTeam.Count >= _current.Dispatch.characterNumMax)
					{
						break;
					}
					if (_listBuddy.get_Item(num7).Level >= gameData_DispatchCondition.key && !_copyTeam.Contains(_listBuddy.get_Item(num7)))
					{
						_copyTeam.Add(_listBuddy.get_Item(num7));
						num5++;
					}
				}
			}
			else
			{
				if (gameData_DispatchCondition.type != 7)
				{
					continue;
				}
				bool flag = false;
				for (int num8 = 0; num8 < _copyTeam.Count; num8++)
				{
					if (_copyTeam.get_Item(num8) != null && _copyTeam.get_Item(num8).ID == gameData_DispatchCondition.value)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
				for (int num9 = 0; num9 < _listBuddy.Count; num9++)
				{
					if (_listBuddy.get_Item(num9).ID == gameData_DispatchCondition.value)
					{
						_copyTeam.Add(_listBuddy.get_Item(num9));
						break;
					}
				}
			}
		}
		if (_copyTeam.Count == 0 && _listBuddy.Count > 0)
		{
			if (_current.DispatchCharacter != null)
			{
				_copyTeam.Add(_listBuddy.get_Item(0));
			}
			else
			{
				_copyTeam.Add(_listBuddy.get_Item(_listBuddy.Count - 1));
			}
		}
		ConfirmTeam();
	}

	public bool AdjustTeam(Buddy select)
	{
		bool result = true;
		if (select == null)
		{
			return result;
		}
		bool flag = false;
		for (int i = 0; i < _copyTeam.Count; i++)
		{
			if (_copyTeam.get_Item(i).ID == select.ID)
			{
				flag = true;
				_copyTeam.RemoveAt(i);
				break;
			}
		}
		if (!flag)
		{
			int num = 1;
			if (_current.Dispatch != null)
			{
				num = _current.Dispatch.characterNumMax;
			}
			if (_copyTeam.Count < num)
			{
				_copyTeam.Add(select);
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	public void ConfirmTeam()
	{
		_team.Clear();
		for (int i = 0; i < _copyTeam.Count; i++)
		{
			_team.Add(_copyTeam.get_Item(i));
		}
	}

	public List<GameData_DispatchCondition> GetDispatchCond()
	{
		List<GameData_DispatchCondition> list = new List<GameData_DispatchCondition>();
		if (_current.Conds != null)
		{
			for (int i = 0; i < _current.Conds.Length; i++)
			{
				GameData_DispatchCondition data = Singleton<DataHub>.Get().GetData<GameData_DispatchCondition>(_current.Conds[i]);
				if (data != null)
				{
					list.Add(data);
				}
			}
		}
		return list;
	}

	public void Reset()
	{
		_current = CompDispatch.Default;
		RefreshBuddyList(shard: false);
		_team.Clear();
		_copyTeam.Clear();
	}

	public void Dispose()
	{
		_current = CompDispatch.Default;
		_listBuddy.Clear();
		_listBuddy = null;
		_team.Clear();
		_team = null;
		_copyTeam.Clear();
		_copyTeam = null;
	}
}
