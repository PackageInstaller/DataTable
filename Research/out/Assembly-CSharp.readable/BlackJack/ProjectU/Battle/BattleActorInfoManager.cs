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
		Singleton<EventManager>.Instance._0024yob<int, SkillTypeEnum, int, bool>(EventID.Formation_OnActorSkillChange, OnActorSkillChange);
		Singleton<EventManager>.Instance._0024yob<int, SkillTypeEnum, int, int>(EventID.CombatFlow_OnActorSwapSkill, OnActorSwapSkill);
	}

	public static BattleActorInfoManager CreateBattleActorInfoManager()
	{
		if (Instance == null)
		{
			Instance = new BattleActorInfoManager();
		}
		return Instance;
	}

	public void InitBattleActorInfos(BattleBase p1, BattleCamp p2 = BattleCamp.Invalid)
	{
		m_battleActorInfoDict.Clear();
		foreach (BattleTeamBase item in (IEnumerable<BattleTeamBase>)p1._0024kVC())
		{
			if (item._0024ciA() == p2)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024yHA(p1: true))
			{
				if (item2 is BattleActorChar battleActorChar && !(battleActorChar is BattleActorEnclosureBuf))
				{
					UpdateBattleActorInfo(item2 as BattleActorChar);
				}
			}
		}
	}

	public void InitBattleActorInfosWithBattleCamp(BattleBase p1, BattleCamp p2)
	{
		foreach (BattleTeamBase item in (IEnumerable<BattleTeamBase>)p1._0024kVC())
		{
			if (item._0024ciA() != p2)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024yHA(p1: true))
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
		Singleton<EventManager>.Instance._0024AOb<int, SkillTypeEnum, int, bool>(EventID.Formation_OnActorSkillChange, OnActorSkillChange);
		Singleton<EventManager>.Instance._0024AOb<int, SkillTypeEnum, int, int>(EventID.CombatFlow_OnActorSwapSkill, OnActorSwapSkill);
		Instance = null;
	}

	public void UpdateBattleActorVisibleState(List<Grid2D> p1 = null)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			bool? p2 = null;
			if (TeamUtility.IsHostCamp(value.ActorId) && (value._0024gub(SceneActorType.Facility) || value._0024gub(SceneActorType.GroundBuff)))
			{
				p2 = true;
			}
			else if (p1 != null && p1.Count > 0)
			{
				List<BattleGrid> list = value._0024dUb();
				if (value.CharacterInfo.IsGiantism || list.Count > 0)
				{
					foreach (BattleGrid item2 in list)
					{
						if (p1.Contains(item2._0024DH()))
						{
							p2 = true;
							break;
						}
					}
				}
				else
				{
					p2 = p1.Contains(value.RawLocation);
				}
			}
			value._0024gUb(p2);
		}
	}

	public BattleActorInfo UpdateBattleActorInfo(BattleActorChar p1, int p2 = 0)
	{
		int key = p1._0024wgC();
		if (!m_battleActorInfoDict.TryGetValue(key, out var value))
		{
			value = Singleton<BattleObjectPool>.Instance.Fetch<BattleActorInfo>();
			m_battleActorInfoDict.Add(key, value);
		}
		value._0024QTb(p1, p2);
		return value;
	}

	public void RemoveBattleActorInfo(int p1)
	{
		if (m_battleActorInfoDict.ContainsKey(p1))
		{
			BattleActorInfo battleActorInfo = m_battleActorInfoDict.get_Item(p1);
			battleActorInfo._0024rTb();
			m_battleActorInfoDict.Remove(p1);
			Singleton<BattleObjectPool>.Instance.Recycle(battleActorInfo);
		}
		else
		{
			Debug.LogWarningFormat("Dont Exist this Actor ID {0}", p1);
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

	public BattleActorInfo GetActor(int p1)
	{
		BattleActorInfo value = null;
		m_battleActorInfoDict.TryGetValue(p1, out value);
		return value;
	}

	public BattleActorInfo GetActor(ControllerId p1, int p2, CharInstanceSourceFrom p3)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.ControllerId == p1 && item.Value.BattleActor != null && item.Value.BattleActor._0024mI() != null && item.Value.BattleActor._0024mI().SourceFrom == p3 && item.Value.CharacterId == p2)
			{
				return item.Value;
			}
		}
		return null;
	}

	public BattleActorInfo GetActor(Grid2D p1, bool p2)
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p1);
			if (battleGrid != null && battleGrid._0024kH())
			{
				battleGrid = battleGrid._0024KH();
				p1 = battleGrid._0024DH();
			}
		}
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			if (p2)
			{
				if (Grid2D._0024hFb(value.Location, p1) && value._0024gub(SceneActorType.Character))
				{
					return value;
				}
			}
			else if (value._0024gub(SceneActorType.Facility))
			{
				foreach (BattleGrid occupyGrid in ((BattleActorFacilitie)value.BattleActor).OccupyGrids)
				{
					if (Grid2D._0024hFb(occupyGrid._0024DH(), p1))
					{
						return value;
					}
				}
			}
			else if (Grid2D._0024hFb(value.Location, p1))
			{
				return value;
			}
		}
		return null;
	}

	public BattleActorInfo GetFaBaoActorInfo(int p1, bool p2 = false)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			if ((!p2 || ControllerUtility.HasControllerPermission(value)) && value._0024gub(SceneActorType.FaBaoActor) && value.BattleActor is BattleActorFaBao battleActorFaBao && battleActorFaBao._0024Hj() == p1)
			{
				return value;
			}
		}
		return null;
	}

	public BattleActorInfo GetRefinerActorInfo(ControllerId p1)
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.ControllerId == p1 && item.Value._0024Hub())
			{
				return item.Value;
			}
		}
		return null;
	}

	public BattleActorInfo GetActorWithRawLocation(Grid2D p1, bool p2)
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p1);
			if (battleGrid != null && battleGrid._0024kH())
			{
				battleGrid = battleGrid._0024KH();
				p1 = battleGrid._0024DH();
			}
		}
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			BattleActorInfo value = item.Value;
			if (p2)
			{
				if (Grid2D._0024hFb(value.RawLocation, p1) && value._0024gub(SceneActorType.Character))
				{
					return value;
				}
			}
			else if (value._0024gub(SceneActorType.Facility))
			{
				foreach (BattleGrid occupyGrid in ((BattleActorFacilitie)value.BattleActor).OccupyGrids)
				{
					if (Grid2D._0024hFb(occupyGrid._0024DH(), p1))
					{
						return value;
					}
				}
				if (Grid2D._0024hFb(value.Location, p1))
				{
					return value;
				}
			}
			else if (Grid2D._0024hFb(value.Location, p1))
			{
				return value;
			}
		}
		return null;
	}

	public List<BattleActorInfo> GetActorsWithSceneActorType(SceneActorType p1)
	{
		List<BattleActorInfo> list = new List<BattleActorInfo>();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value._0024Fub() == p1 && ControllerUtility.HasControllerPermission(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public List<BattleActorInfo> GetAllActor(bool p1 = false)
	{
		List<BattleActorInfo> list = new List<BattleActorInfo>();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (!p1 || ControllerUtility.HasControllerPermission(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public List<BattleActorInfo> GetAllActorByTeam(BattleTeamBase p1)
	{
		List<BattleActorInfo> list = new List<BattleActorInfo>();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.TeamId == p1._0024vHA() && ControllerUtility.HasControllerPermission(item.Value))
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void GetActorWithControllerId(ControllerId p1, ref List<BattleActorInfo> p2)
	{
		p2.Clear();
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			if (item.Value.ControllerId == p1)
			{
				p2.Add(item.Value);
			}
		}
	}

	public void UpdateActorHp(int p1, int p2, int p3)
	{
		if (m_battleActorInfoDict.ContainsKey(p1))
		{
			m_battleActorInfoDict.get_Item(p1).Hp = Mathf.Clamp(m_battleActorInfoDict.get_Item(p1).Hp + p2, 0, m_battleActorInfoDict.get_Item(p1).MaxHp);
			m_battleActorInfoDict.get_Item(p1).Shield = Mathf.Clamp(m_battleActorInfoDict.get_Item(p1).Shield + p3, 0, m_battleActorInfoDict.get_Item(p1).MaxShield);
		}
	}

	public void UpdateRiderShi(int p1, int p2, int p3)
	{
		if (m_battleActorInfoDict.ContainsKey(p1))
		{
			BattleActorInfo battleActorInfo = m_battleActorInfoDict.get_Item(p1);
			if (p3 < 0)
			{
				p3 = battleActorInfo.RiderShi + p2;
			}
			battleActorInfo.RiderShi = Mathf.Clamp(p3, 0, ConfigDataBattleActorRiderInfo.GetCharacterMaxShiLevel(battleActorInfo.CharacterId));
		}
	}

	public void UpdateActorHp(BattleActorChar p1)
	{
		int key = p1._0024wgC();
		if (m_battleActorInfoDict.ContainsKey(key))
		{
			m_battleActorInfoDict.get_Item(key).Hp = p1.GetCurrHp();
			m_battleActorInfoDict.get_Item(key).MaxHp = p1._0024UGC();
			m_battleActorInfoDict.get_Item(key).Shield = p1._0024VkC();
			m_battleActorInfoDict.get_Item(key).MaxShield = p1._0024xkC();
		}
	}

	public void AttachActorBuf(int p1, int p2, int p3, int p4, int p5)
	{
		if (m_battleActorInfoDict.ContainsKey(p1))
		{
			m_battleActorInfoDict.get_Item(p1)._0024jub(p2, p3, p4, p5);
		}
	}

	public void DetachBuf(int p1, int p2, int p3)
	{
		if (m_battleActorInfoDict.ContainsKey(p1))
		{
			m_battleActorInfoDict.get_Item(p1)._0024Jub(p2);
		}
	}

	public void UpdateActorInfoPerTeam()
	{
		foreach (KeyValuePair<int, BattleActorInfo> item in m_battleActorInfoDict)
		{
			item.Value._0024RTb();
		}
	}

	private void OnActorSkillChange(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		GetActor(p1)?._0024HUb(p1, p2, p3, p4);
	}

	private void OnActorSwapSkill(int p1, SkillTypeEnum p2, int p3, int p4)
	{
		GetActor(p1)?._0024iUb(p1, p2, p3, p4);
	}
}
