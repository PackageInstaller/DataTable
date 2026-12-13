using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class BattleActorInfoManager
{
	private readonly Dictionary<int, BattleActorInfo> m_battleActorInfoDict = new Dictionary<int, BattleActorInfo>();

	public static BattleActorInfoManager Instance { get; private set; }

	private BattleActorInfoManager()
	{
		Singleton<EventManager>.Instance._0024sNb<int, SkillTypeEnum, int, bool>(EventID.Formation_OnActorSkillChange, OnActorSkillChange);
		Singleton<EventManager>.Instance._0024sNb<int, SkillTypeEnum, int, int>(EventID.CombatFlow_OnActorSwapSkill, OnActorSwapSkill);
	}

	public static BattleActorInfoManager CreateBattleActorInfoManager()
	{
		if (Instance == null)
		{
			Instance = new BattleActorInfoManager();
		}
		return Instance;
	}

	public void InitBattleActorInfos(BattleBase _1, BattleCamp _1 = BattleCamp.Invalid)
	{
		m_battleActorInfoDict.Clear();
		foreach (BattleTeamBase item in (IEnumerable<BattleTeamBase>)_1._0024JUC())
		{
			if (item._0024NHA() == _1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024JHA(_1: true))
			{
				if (item2 is BattleActorChar battleActorChar && !(battleActorChar is BattleActorEnclosureBuf))
				{
					UpdateBattleActorInfo(item2 as BattleActorChar);
				}
			}
		}
	}

	public void InitBattleActorInfosWithBattleCamp(BattleBase _1, BattleCamp _1)
	{
		foreach (BattleTeamBase item in (IEnumerable<BattleTeamBase>)_1._0024JUC())
		{
			if (item._0024NHA() != _1)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024JHA(_1: true))
			{
				if (item2 is BattleActorChar battleActorChar && !(battleActorChar is BattleActorEnclosureBuf))
				{
					UpdateBattleActorInfo(item2 as BattleActorChar);
				}
			}
		}
	}

	public void Clear()
	{
		RemoveAllBattleActorInfo();
		Singleton<EventManager>.Instance._0024UNb<int, SkillTypeEnum, int, bool>(EventID.Formation_OnActorSkillChange, OnActorSkillChange);
		Singleton<EventManager>.Instance._0024UNb<int, SkillTypeEnum, int, int>(EventID.CombatFlow_OnActorSwapSkill, OnActorSwapSkill);
		Instance = null;
	}

	public void UpdateBattleActorVisibleState(List<Grid2D> _1 = null)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			bool? flag = null;
			if (TeamUtility.IsHostCamp(value.ActorId) && (value._0024Ytb(SceneActorType.Facility) || value._0024Ytb(SceneActorType.GroundBuff)))
			{
				flag = true;
			}
			else if (_1 != null && _1.Count > 0)
			{
				List<BattleGrid> list = value._0024VTb();
				if (value.CharacterInfo.IsGiantism || list.Count > 0)
				{
					foreach (BattleGrid item2 in list)
					{
						if (_1.Contains(item2._0024DH()))
						{
							flag = true;
							break;
						}
					}
				}
				else
				{
					flag = _1.Contains(value.RawLocation);
				}
			}
			value._0024YTb(flag);
		}
	}

	public BattleActorInfo UpdateBattleActorInfo(BattleActorChar _1, int _1 = 0)
	{
		int key = _1._0024AFC();
		if (!m_battleActorInfoDict.TryGetValue(key, out var value))
		{
			value = Singleton<BattleObjectPool>.Instance.Fetch<BattleActorInfo>();
			m_battleActorInfoDict.Add(key, value);
		}
		value._0024jtb(_1, _1);
		return value;
	}

	public void RemoveBattleActorInfo(int _1)
	{
		if (m_battleActorInfoDict.ContainsKey(_1))
		{
			BattleActorInfo battleActorInfo = m_battleActorInfoDict.get_Item(_1);
			battleActorInfo._0024Jtb();
			m_battleActorInfoDict.Remove(_1);
			Singleton<BattleObjectPool>.Instance.Recycle(battleActorInfo);
		}
		else
		{
			Debug.LogWarningFormat("Dont Exist this Actor ID {0}", _1);
		}
	}

	public void RemoveAllBattleActorInfo()
	{
		List<BattleActorInfo> list = Singleton<BattleObjectPool>.Instance.Fetch<List<BattleActorInfo>>();
		list.Clear();
		foreach (BattleActorInfo value in m_battleActorInfoDict.Values)
		{
			list.Add(value);
		}
		foreach (BattleActorInfo item in list)
		{
			RemoveBattleActorInfo(item.ActorId);
		}
		m_battleActorInfoDict.Clear();
		Singleton<BattleObjectPool>.Instance.Recycle(list);
	}

	public BattleActorInfo GetActor(int _1)
	{
		BattleActorInfo value = null;
		m_battleActorInfoDict.TryGetValue(_1, out value);
		return value;
	}

	public BattleActorInfo GetActor(ControllerId _1, int _1, CharInstanceSourceFrom _1)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.ControllerId == _1 && item.Value.BattleActor != null && item.Value.BattleActor._0024mI() != null && item.Value.BattleActor._0024mI().SourceFrom == _1 && item.Value.CharacterId == _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public BattleActorInfo GetActor(Grid2D _1, bool _1)
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1);
			if (battleGrid != null && battleGrid._0024kH())
			{
				battleGrid = battleGrid._0024KH();
				_1 = battleGrid._0024DH();
			}
		}
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			if (_1)
			{
				if (Grid2D._0024bfb(value.Location, _1) && value._0024Ytb(SceneActorType.Character))
				{
					return value;
				}
			}
			else if (value._0024Ytb(SceneActorType.Facility))
			{
				foreach (BattleGrid occupyGrid in ((BattleActorFacilitie)value.BattleActor).OccupyGrids)
				{
					if (Grid2D._0024bfb(occupyGrid._0024DH(), _1))
					{
						return value;
					}
				}
			}
			else if (Grid2D._0024bfb(value.Location, _1))
			{
				return value;
			}
		}
		return null;
	}

	public BattleActorInfo GetFaBaoActorInfo(int _1, bool _1 = false)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			if ((!_1 || ControllerUtility.HasControllerPermission(value)) && value._0024Ytb(SceneActorType.FaBaoActor) && value.BattleActor is BattleActorFaBao battleActorFaBao && battleActorFaBao._0024Hj() == _1)
			{
				return value;
			}
		}
		return null;
	}

	public BattleActorInfo GetRefinerActorInfo(ControllerId _1)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.ControllerId == _1 && item.Value._0024aTb())
			{
				return item.Value;
			}
		}
		return null;
	}

	public BattleActorInfo GetActorWithRawLocation(Grid2D _1, bool _1)
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024YwA(_1);
			if (battleGrid != null && battleGrid._0024kH())
			{
				battleGrid = battleGrid._0024KH();
				_1 = battleGrid._0024DH();
			}
		}
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			if (_1)
			{
				if (Grid2D._0024bfb(value.RawLocation, _1) && value._0024Ytb(SceneActorType.Character))
				{
					return value;
				}
			}
			else if (value._0024Ytb(SceneActorType.Facility))
			{
				foreach (BattleGrid occupyGrid in ((BattleActorFacilitie)value.BattleActor).OccupyGrids)
				{
					if (Grid2D._0024bfb(occupyGrid._0024DH(), _1))
					{
						return value;
					}
				}
				if (Grid2D._0024bfb(value.Location, _1))
				{
					return value;
				}
			}
			else if (Grid2D._0024bfb(value.Location, _1))
			{
				return value;
			}
		}
		return null;
	}

	public List<BattleActorInfo> GetActorsWithSceneActorType(SceneActorType _1)
	{
		List<BattleActorInfo> list = new List<BattleActorInfo>();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value._0024ytb() == _1 && ControllerUtility.HasControllerPermission(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public List<BattleActorInfo> GetAllActor(bool _1 = false)
	{
		List<BattleActorInfo> list = new List<BattleActorInfo>();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (!_1 || ControllerUtility.HasControllerPermission(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public List<BattleActorInfo> GetAllActorByTeam(BattleTeamBase _1)
	{
		List<BattleActorInfo> list = new List<BattleActorInfo>();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.TeamId == _1._0024GHA() && ControllerUtility.HasControllerPermission(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void GetActorWithControllerId(ControllerId _1, ref List<BattleActorInfo> _1)
	{
		_1.Clear();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.ControllerId == _1)
			{
				_1.Add(item.Value);
			}
		}
	}

	public void UpdateActorHp(int _1, int _1, int _1)
	{
		if (m_battleActorInfoDict.ContainsKey(_1))
		{
			m_battleActorInfoDict.get_Item(_1).Hp = Mathf.Clamp(m_battleActorInfoDict.get_Item(_1).Hp + _1, 0, m_battleActorInfoDict.get_Item(_1).MaxHp);
			m_battleActorInfoDict.get_Item(_1).Shield = Mathf.Clamp(m_battleActorInfoDict.get_Item(_1).Shield + _1, 0, m_battleActorInfoDict.get_Item(_1).MaxShield);
		}
	}

	public void UpdateRiderShi(int _1, int _1, int _1)
	{
		if (m_battleActorInfoDict.ContainsKey(_1))
		{
			BattleActorInfo battleActorInfo = m_battleActorInfoDict.get_Item(_1);
			if (_1 < 0)
			{
				_1 = battleActorInfo.RiderShi + _1;
			}
			battleActorInfo.RiderShi = Mathf.Clamp(_1, 0, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(battleActorInfo.CharacterId));
		}
	}

	public void UpdateActorHp(BattleActorChar _1)
	{
		int key = _1._0024AFC();
		if (m_battleActorInfoDict.ContainsKey(key))
		{
			m_battleActorInfoDict.get_Item(key).Hp = _1.GetCurrHp();
			m_battleActorInfoDict.get_Item(key).MaxHp = _1._0024zFC();
			m_battleActorInfoDict.get_Item(key).Shield = _1._0024XjC();
			m_battleActorInfoDict.get_Item(key).MaxShield = _1._0024zjC();
		}
	}

	public void AttachActorBuf(int _1, int _1, int _1, int _1, int _1)
	{
		if (m_battleActorInfoDict.ContainsKey(_1))
		{
			m_battleActorInfoDict.get_Item(_1)._0024BTb(_1, _1, _1, _1);
		}
	}

	public void DetachBuf(int _1, int _1, int _1)
	{
		if (m_battleActorInfoDict.ContainsKey(_1))
		{
			m_battleActorInfoDict.get_Item(_1)._0024cTb(_1);
		}
	}

	public void UpdateActorInfoPerTeam()
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			item.Value._0024ktb();
		}
	}

	private void OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		GetActor(_1)?._0024aub(_1, _1, _1, _1);
	}

	private void OnActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1)
	{
		GetActor(_1)?._0024Aub(_1, _1, _1, _1);
	}
}
