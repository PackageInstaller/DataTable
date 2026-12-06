using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Model;

public class TeamModel : IDataModel
{
	private static readonly float TEAM_POWER_COMPARE_RATE = 1.3f;

	private Buddy[] _standings = new Buddy[TeamSystem.TEAM_COUNT_MAX];

	private int CurrentRotationGroup;

	private List<Buddy> _listAll = new List<Buddy>();

	private List<Buddy> _listFilted = new List<Buddy>();

	private List<int> _listLocked = new List<int>();

	private List<int> _listUsed = new List<int>();

	private TeamFilterData _filterData;

	private List<int> _listTraitGain = new List<int>();

	private STeamCondition _cond = STeamCondition.Default;

	public Buddy Select { get; set; }

	public Buddy[] Standings => _standings;

	public GameData_Dungeon DungeonData { get; private set; }

	public GameData_Rogue RogueData { get; private set; }

	public GameData_AbyssStage AbyssStageData { get; private set; }

	public GameData_RotationDungeon RotationDungeonData { get; private set; }

	public EnumDungeonType DungeonType { get; private set; }

	public int DungeonId
	{
		get
		{
			if (DungeonData == null)
			{
				return 0;
			}
			return DungeonData.ID;
		}
	}

	public int OriIndex { get; set; }

	public List<int> TraitGainList => _listTraitGain;

	public List<Buddy> ListAll => _listAll;

	public List<Buddy> ListFilted => _listFilted;

	public List<int> ListLocked => _listLocked;

	public List<int> ListUsed => _listUsed;

	public TeamFilterData FilterData => _filterData;

	public void InitStandings()
	{
		if (DungeonType == EnumDungeonType.Rogue)
		{
			if (RogueData == null)
			{
				return;
			}
			Buddy[] rogueTeamMember = Singleton<RogueManager>.Get().GetRogueTeamMember(RogueData.Area, RogueData.Difficulty);
			if (rogueTeamMember == null)
			{
				return;
			}
			for (int i = 0; i < rogueTeamMember.Length; i++)
			{
				if (i < _standings.Length)
				{
					_standings[i] = rogueTeamMember[i];
				}
			}
			return;
		}
		if (DungeonType == EnumDungeonType.Abyss)
		{
			ClearStandings();
			if (AbyssStageData == null)
			{
				return;
			}
			ProtoData_NewAbyss_StageRecord abyssDungeonInfo = Singleton<AbyssManager>.Get().GetAbyssDungeonInfo(AbyssStageData.ID);
			if (abyssDungeonInfo.charaList == null || abyssDungeonInfo.charaList.Length == 0)
			{
				return;
			}
			for (int j = 0; j < abyssDungeonInfo.charaList.Length; j++)
			{
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(abyssDungeonInfo.charaList[j]);
				if (j < _standings.Length)
				{
					_standings[j] = buddy;
				}
			}
			return;
		}
		if (DungeonType == EnumDungeonType.Rotation)
		{
			ClearStandings();
			if (RotationDungeonData == null)
			{
				return;
			}
			int dungeonId = RotationDungeonData.GetDungeonId(CurrentRotationGroup);
			List<int> rotationDungeonTeam = Singleton<RotateActivityManager>.Get().GetRotationDungeonTeam(dungeonId);
			for (int k = 0; k < rotationDungeonTeam.Count; k++)
			{
				Buddy buddy2 = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(rotationDungeonTeam.get_Item(k));
				if (buddy2 == null)
				{
					buddy2 = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(rotationDungeonTeam.get_Item(k));
				}
				if (k < _standings.Length)
				{
					_standings[k] = buddy2;
				}
			}
			return;
		}
		ClearStandings();
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(DungeonId);
		if (team == null)
		{
			return;
		}
		for (int l = 0; l < team.Standings.Length; l++)
		{
			if (l < _standings.Length)
			{
				_standings[l] = team.Standings[l];
			}
		}
	}

	public int CheckInTeam(int buddyId)
	{
		int result = -1;
		for (int i = 0; i < _standings.Length; i++)
		{
			if (_standings[i] != null && _standings[i].ID == buddyId)
			{
				result = i;
			}
		}
		return result;
	}

	public bool CheckAdjusted()
	{
		bool result = false;
		if (DungeonType == EnumDungeonType.Rogue)
		{
			Buddy[] rogueTeamMember = Singleton<RogueManager>.Get().GetRogueTeamMember(RogueData.Area, RogueData.Difficulty);
			for (int i = 0; i < TeamSystem.TEAM_COUNT_MAX; i++)
			{
				if ((rogueTeamMember[i] != null && _standings[i] != null && rogueTeamMember[i].ID != _standings[i].ID) || (rogueTeamMember[i] != null && _standings[i] == null) || (rogueTeamMember[i] == null && _standings[i] != null))
				{
					result = true;
					break;
				}
			}
		}
		else
		{
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(DungeonId);
			if (team != null)
			{
				for (int j = 0; j < TeamSystem.TEAM_COUNT_MAX; j++)
				{
					if ((team.Standings[j] != null && _standings[j] != null && team.Standings[j].ID != _standings[j].ID) || (team.Standings[j] != null && _standings[j] == null) || (team.Standings[j] == null && _standings[j] != null))
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	public bool CheckTeamEmpty()
	{
		bool result = true;
		for (int i = 0; i < _standings.Length; i++)
		{
			if (_standings[i] != null)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public void AddStandings(Buddy buddy)
	{
		if (buddy == null)
		{
			return;
		}
		for (int i = 0; i < _standings.Length; i++)
		{
			if (_standings[i] == null)
			{
				_standings[i] = buddy;
				break;
			}
		}
	}

	public void RemoveStandings(int buddyId)
	{
		for (int i = 0; i < _standings.Length; i++)
		{
			if (_standings[i] != null && _standings[i].ID == buddyId)
			{
				_standings[i] = null;
			}
		}
	}

	public void ReplaceStandings(int index, Buddy buddy)
	{
		if (buddy == null || index < 0 || index >= _standings.Length)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < _standings.Length; i++)
		{
			if (_standings[i] != null && _standings[i].ID == buddy.ID)
			{
				num = i;
			}
		}
		Buddy buddy2 = _standings[index];
		_standings[index] = buddy;
		if (num >= 0 && num < _standings.Length)
		{
			_standings[num] = buddy2;
		}
	}

	public void AutoAdjustStandings()
	{
		GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_ELEMENT_CONVERT_LEVEL_RATE);
		ClearStandings();
		List<Buddy> list = new List<Buddy>();
		for (int i = 0; i < _listAll.Count; i++)
		{
			list.Add(_listAll.get_Item(i));
		}
		list.Sort((Buddy x, Buddy y) =>
		{
			int combatPower = x.BindChar.GetCombatPower();
			int combatPower2 = y.BindChar.GetCombatPower();
			if (combatPower != combatPower2)
			{
				return combatPower2 - combatPower;
			}
			if (x.Stars != y.Stars)
			{
				return y.Stars - x.Stars;
			}
			return (x.Level != y.Level) ? (y.Level - x.Level) : (x.ID - y.ID);
		});
		List<int> list2 = new List<int>();
		if (DungeonData != null)
		{
			for (int num = 0; num < DungeonData.DungeonWeak.Count; num++)
			{
				list2.Add(DungeonData.DungeonWeak.get_Item(num));
			}
		}
		else if (RogueData != null)
		{
			for (int num2 = 0; num2 < RogueData.DungeonWeak.Count; num2++)
			{
				list2.Add(RogueData.DungeonWeak.get_Item(num2));
			}
		}
		Buddy[] array = new Buddy[_standings.Length];
		Buddy[] array2 = new Buddy[_standings.Length];
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			if (list2 == null || list2.Count <= 0)
			{
				continue;
			}
			bool flag = false;
			for (int num4 = 0; num4 < list.Count; num4++)
			{
				int.TryParse(list.get_Item(num4).ElementType, out var result);
				if (list2.Contains(result) && !CheckSameBuddyInTeam(list.get_Item(num4), array))
				{
					array[num3] = list.get_Item(num4);
					list2.Remove(result);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			for (int num5 = 0; num5 < list.Count; num5++)
			{
				if (!CheckSameBuddyInTeam(list.get_Item(num5), array))
				{
					array[num3] = list.get_Item(num5);
					break;
				}
			}
		}
		for (int num6 = 0; num6 < array2.Length; num6++)
		{
			for (int num7 = 0; num7 < list.Count; num7++)
			{
				if (!CheckSameBuddyInTeam(list.get_Item(num7), array2))
				{
					array2[num6] = list.get_Item(num7);
					break;
				}
			}
		}
		int teamPower = GetTeamPower(array);
		if ((float)GetTeamPower(array2) >= (float)teamPower * TEAM_POWER_COMPARE_RATE)
		{
			for (int num8 = 0; num8 < _standings.Length; num8++)
			{
				_standings[num8] = array2[num8];
			}
		}
		else
		{
			for (int num9 = 0; num9 < _standings.Length; num9++)
			{
				_standings[num9] = array[num9];
			}
		}
	}

	public int GetTeamEmpty()
	{
		int result = -1;
		for (int i = 0; i < _standings.Length; i++)
		{
			if (_standings[i] == null && i < TeamSystem.TEAM_COUNT_MAX - _cond.banNum)
			{
				result = i;
			}
		}
		return result;
	}

	public bool CheckCanAdjust()
	{
		int num = 0;
		num += ((_cond.listLockBuddy != null) ? _cond.listLockBuddy.Count : 0);
		num += ((_cond.listVirtualBuddy != null) ? _cond.listVirtualBuddy.Count : 0);
		return TeamSystem.TEAM_COUNT_MAX > _cond.banNum + num;
	}

	public void ParseDungeonTraitGain(string recommend)
	{
		_listTraitGain.Clear();
		string[] array = GLMisc.ParseCsvContent(recommend);
		if (array == null || array.Length == 0 || string.IsNullOrEmpty(array[0]))
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && result > 0 && !_listTraitGain.Contains(result))
			{
				_listTraitGain.Add(result);
			}
		}
	}

	public Buddy GetBuddy(int buddyId)
	{
		Buddy result = null;
		if (_listAll != null && _listAll.Count > 0)
		{
			for (int i = 0; i < _listAll.Count; i++)
			{
				if (_listAll.get_Item(i) != null && _listAll.get_Item(i).ID == buddyId)
				{
					result = _listAll.get_Item(i);
					break;
				}
			}
		}
		return result;
	}

	public void InitData(GameData_Rogue rogueData)
	{
		DungeonType = EnumDungeonType.Rogue;
		RogueData = rogueData;
		_cond.Dispose();
		_cond = Singleton<TeamManager>.Get().GetDungeonCondition(RogueData);
		_listLocked.Clear();
		_listUsed.Clear();
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		_listAll.Clear();
		for (int i = 0; i < collection.Length; i++)
		{
			if (collection[i] != null && (_cond.listBanBuddy == null || !_cond.listBanBuddy.Contains(collection[i].ID)) && (_cond.listLockBuddy == null || !_cond.listLockBuddy.Contains(collection[i].ID)) && (_cond.listVirtualBuddy == null || !_cond.listVirtualBuddy.Contains(collection[i].ID)))
			{
				_listAll.Add(collection[i]);
			}
		}
		_filterData.Reset();
		InitStandings();
		FiltData();
		SortData();
	}

	public void InitData(GameData_AbyssStage abyssStage)
	{
		AbyssStageData = abyssStage;
		DungeonType = EnumDungeonType.Abyss;
		DungeonData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(abyssStage.DungeonId);
		_cond.Dispose();
		_cond = Singleton<TeamManager>.Get().GetDungeonCondition(abyssStage);
		_listLocked.Clear();
		_listUsed.Clear();
		if (abyssStage != null)
		{
			List<int> allUsedCharacterId = Singleton<AbyssManager>.Get().GetAllUsedCharacterId(abyssStage);
			_listUsed = allUsedCharacterId;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		_listAll.Clear();
		for (int i = 0; i < collection.Length; i++)
		{
			if (collection[i] != null && (_cond.listBanBuddy == null || !_cond.listBanBuddy.Contains(collection[i].ID)) && (_cond.listLockBuddy == null || !_cond.listLockBuddy.Contains(collection[i].ID)) && (_cond.listVirtualBuddy == null || !_cond.listVirtualBuddy.Contains(collection[i].ID)))
			{
				_listAll.Add(collection[i]);
			}
		}
		if (_cond.listOptionBuddy != null)
		{
			for (int j = 0; j < _cond.listOptionBuddy.Count; j++)
			{
				Buddy virtualBuddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(_cond.listOptionBuddy.get_Item(j));
				if (virtualBuddy != null)
				{
					_listAll.Add(virtualBuddy);
				}
			}
		}
		_filterData.Reset();
		InitStandings();
		FiltData();
		SortData();
	}

	public void InitData(GameData_RotationDungeon rotationDungeon, int group)
	{
		RotationDungeonData = rotationDungeon;
		DungeonType = EnumDungeonType.Rotation;
		CurrentRotationGroup = group;
		_cond.Dispose();
		_cond = Singleton<TeamManager>.Get().GetDungeonCondition(rotationDungeon);
		_listLocked.Clear();
		_listUsed.Clear();
		if (rotationDungeon != null)
		{
			int dungeonId = rotationDungeon.GetDungeonId(CurrentRotationGroup);
			DungeonData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
			int otherDungeonId = rotationDungeon.GetOtherDungeonId(CurrentRotationGroup);
			List<int> rotationDungeonTeam = Singleton<RotateActivityManager>.Get().GetRotationDungeonTeam(otherDungeonId);
			_listUsed = rotationDungeonTeam;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		_listAll.Clear();
		for (int i = 0; i < collection.Length; i++)
		{
			if (collection[i] != null && (_cond.listBanBuddy == null || !_cond.listBanBuddy.Contains(collection[i].ID)) && (_cond.listLockBuddy == null || !_cond.listLockBuddy.Contains(collection[i].ID)) && (_cond.listVirtualBuddy == null || !_cond.listVirtualBuddy.Contains(collection[i].ID)))
			{
				_listAll.Add(collection[i]);
			}
		}
		if (_cond.listOptionBuddy != null)
		{
			for (int j = 0; j < _cond.listOptionBuddy.Count; j++)
			{
				Buddy virtualBuddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(_cond.listOptionBuddy.get_Item(j));
				if (virtualBuddy != null && virtualBuddy.Data != null)
				{
					_listAll.Add(virtualBuddy);
					int opposed = virtualBuddy.Data.opposed;
					if (_listUsed.Contains(virtualBuddy.ID))
					{
						_listLocked.Add(opposed);
					}
					else if (_listUsed.Contains(opposed))
					{
						_listLocked.Add(virtualBuddy.ID);
					}
				}
			}
		}
		_filterData.Reset();
		InitStandings();
		FiltData();
		SortData();
	}

	public void InitData(int dungeonId, EnumDungeonType dungeonType)
	{
		DungeonData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
		DungeonType = dungeonType;
		_listLocked.Clear();
		_listUsed.Clear();
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		_cond = Singleton<TeamManager>.Get().GetDungeonCondition(dungeonId);
		_listAll.Clear();
		for (int i = 0; i < collection.Length; i++)
		{
			if ((_cond.listBanBuddy == null || !_cond.listBanBuddy.Contains(collection[i].ID)) && (_cond.listLockBuddy == null || !_cond.listLockBuddy.Contains(collection[i].ID)) && (_cond.listVirtualBuddy == null || !_cond.listVirtualBuddy.Contains(collection[i].ID)))
			{
				_listAll.Add(collection[i]);
			}
		}
		if (_cond.listOptionBuddy != null)
		{
			for (int j = 0; j < _cond.listOptionBuddy.Count; j++)
			{
				Buddy virtualBuddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(_cond.listOptionBuddy.get_Item(j));
				if (virtualBuddy != null)
				{
					_listAll.Add(virtualBuddy);
				}
			}
		}
		_filterData.Reset();
		InitStandings();
		FiltData();
		SortData();
	}

	public void FiltData()
	{
		Dictionary<FiltType, List<int>> filters = _filterData.Filters;
		_listFilted.Clear();
		for (int i = 0; i < _listAll.Count; i++)
		{
			Buddy buddy = _listAll.get_Item(i);
			if (buddy != null && (!filters.ContainsKey(FiltType.Trait) || filters.get_Item(FiltType.Trait).Count <= 0 || filters.get_Item(FiltType.Trait).Contains(buddy.Trait)))
			{
				int item = Convert.ToInt32(buddy.ElementType);
				if (!filters.ContainsKey(FiltType.Element) || filters.get_Item(FiltType.Element).Count <= 0 || filters.get_Item(FiltType.Element).Contains(item))
				{
					_listFilted.Add(buddy);
				}
			}
		}
	}

	public void SortData()
	{
		int order = ((_filterData.Order != SortOrder.Descend) ? 1 : (-1));
		_listFilted?.Sort((Buddy x, Buddy y) =>
		{
			int result = 0;
			if (CheckInTeam(x.ID) > -1 && CheckInTeam(y.ID) == -1)
			{
				result = -1;
			}
			else if (CheckInTeam(y.ID) > -1 && CheckInTeam(x.ID) == -1)
			{
				result = 1;
			}
			else if (x.IsVirtual && !y.IsVirtual)
			{
				result = -1;
			}
			else if (!x.IsVirtual && y.IsVirtual)
			{
				result = 1;
			}
			else
			{
				for (int i = 0; i < _filterData.Types.Count; i++)
				{
					int compareFactor = GetCompareFactor(x, _filterData.Types.get_Item(i));
					int compareFactor2 = GetCompareFactor(y, _filterData.Types.get_Item(i));
					if (compareFactor != compareFactor2)
					{
						result = order * (compareFactor - compareFactor2);
						break;
					}
				}
			}
			return result;
		});
	}

	public void Reset()
	{
		OriIndex = Singleton<PlayerManager>.Get().Master.TeamSubSystem.GetCurrent();
		_listTraitGain.Clear();
		ClearStandings();
		Select = null;
		if (_filterData == null)
		{
			_filterData = new TeamFilterData(new SortType[2]
			{
				SortType.Level,
				SortType.Star
			}, new FiltType[2]
			{
				FiltType.Element,
				FiltType.Trait
			}, () =>
			{
				SortData();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateSelectList>()?.Invoke(_listFilted, _listLocked, _listUsed, show: true);
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_SetState>()?.Invoke();
			}, () =>
			{
				FiltData();
				SortData();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_UpdateSelectList>()?.Invoke(_listFilted, _listLocked, _listUsed, show: true);
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_SetState>()?.Invoke();
			});
		}
		_listAll.Clear();
		_listFilted.Clear();
		_listLocked.Clear();
		_listUsed.Clear();
	}

	public void Dispose()
	{
		_listTraitGain.Clear();
		_listTraitGain = null;
		ClearStandings();
		_standings = null;
		_listAll.Clear();
		_listAll = null;
		_listFilted.Clear();
		_listFilted = null;
		OriIndex = 1;
		_cond.Dispose();
		Select = null;
		_filterData.Dispose();
		_listLocked.Clear();
		_listLocked = null;
		_listUsed.Clear();
		_listUsed = null;
	}

	private void ClearStandings()
	{
		if (_standings != null)
		{
			for (int i = 0; i < _standings.Length; i++)
			{
				_standings[i] = null;
			}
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
			result = buddy.Level;
			break;
		case SortType.Star:
			result = buddy.Stars;
			break;
		case SortType.Power:
			result = buddy.BindChar.GetAttributes().ToPower(buddy.BindChar.Data.ID);
			break;
		case SortType.Awake:
			result = buddy.Awaken;
			break;
		}
		return result;
	}

	private bool CheckSameBuddyInTeam(Buddy buddy, Buddy[] standings)
	{
		bool result = false;
		if (buddy != null && standings != null)
		{
			for (int i = 0; i < standings.Length; i++)
			{
				if (standings[i] != null && (standings[i].ID == buddy.ID || standings[i].ID == buddy.Data.opposed || standings[i].Data.opposed == buddy.ID || (standings[i].Data.opposed == buddy.Data.opposed && buddy.Data.opposed > 0)))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private int GetTeamPower(Buddy[] standings)
	{
		int num = 0;
		if (standings != null)
		{
			for (int i = 0; i < standings.Length; i++)
			{
				if (standings[i] != null)
				{
					num += standings[i].Power;
				}
			}
		}
		return num;
	}
}
