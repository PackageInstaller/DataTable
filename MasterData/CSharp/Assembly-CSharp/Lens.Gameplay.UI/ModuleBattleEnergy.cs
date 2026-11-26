using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleEnergy : UIModule
{
	protected class Const
	{
		public static string list_cellEnergy = "list_cellEnergy";
	}

	private PlayerData _playerData;

	private int _curEnergyPoint;

	private int _maxEnergyPoint;

	private TimerComponent _timer;

	private TableComponent<CellBattleEnergy> m_list;

	private LList _lList;

	public override void Created()
	{
		m_list = AddComponent<TableComponent<CellBattleEnergy>>();
		_timer = AddComponent<TimerComponent>();
		_lList = bind.Get<LList>(Const.list_cellEnergy);
		_lList.onAddHandler = OnList_AddCell;
		_lList.onDeleteHandler = OnList_DeleteCell;
	}

	public override void OnOpen()
	{
		RegisterListeners();
		_playerData = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data;
		InitEnergyNode();
		_timer.AddTimer("ModuleBattleEnergy", SetTime, 0.1f);
	}

	private void InitEnergyNode()
	{
		_maxEnergyPoint = _playerData.maxSwitchEnergyPoint;
		_curEnergyPoint = 0;
		_lList.totalCount = _playerData.maxSwitchEnergyPoint;
		_lList.ReloadData();
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		CellBattleEnergy cellBattleEnergy = m_list.Spawn(go, index);
		cellBattleEnergy.index = index;
		cellBattleEnergy.SetCDFillCount(0f);
	}

	private void OnList_DeleteCell(GameObject go, int index, bool isAnim)
	{
		m_list.Despawn(index);
	}

	private void SetTime(float deltaTime)
	{
		if (_maxEnergyPoint != _playerData.maxSwitchEnergyPoint)
		{
			InitEnergyNode();
		}
		if (_playerData.switchEnergyPoint < _curEnergyPoint)
		{
			for (int i = _playerData.switchEnergyPoint + 1; i <= _curEnergyPoint; i++)
			{
				if (i >= 1)
				{
					DoUseEffectEnergyPoint(i);
				}
			}
			_curEnergyPoint = _playerData.switchEnergyPoint;
		}
		else if (_playerData.switchEnergyPoint > _curEnergyPoint)
		{
			_curEnergyPoint = _playerData.switchEnergyPoint;
			DoEffectEnergyPoint(_playerData.switchEnergyPoint);
		}
		foreach (CellBattleEnergy value in m_list.GetCells().Values)
		{
			if (value.index + 1 <= _curEnergyPoint)
			{
				value.SetNodeActive(active: true);
				value.SetCDNodeActive(active: false);
			}
			else
			{
				value.SetNodeActive(active: false);
				value.SetCDNodeActive(active: true);
				value.SetCDFillCount(0f);
			}
		}
		if (_curEnergyPoint < _maxEnergyPoint)
		{
			m_list.GetCellByIndex(_curEnergyPoint)?.SetCDFillCount(Mathf.Lerp(0f, 0.8f, _playerData.lastEnergyPointRecoverTime / _playerData.switchEnergyRecoverTime));
		}
	}

	public override void OnShow()
	{
		foreach (CellBattleEnergy value in m_list.GetCells().Values)
		{
			value.StopAnim();
			value.ResetNodeScale();
			value.ResetCdNodeScale();
		}
		SetTime(0f);
	}

	private void DoUseEffectEnergyPoint(int index)
	{
		CellBattleEnergy cellByIndex = m_list.GetCellByIndex(index - 1);
		if (cellByIndex != null)
		{
			cellByIndex.StopAnim();
			cellByIndex.PlayAnim("anim_point_out");
		}
	}

	private void DoEffectEnergyPoint(int index)
	{
		CellBattleEnergy cellByIndex = m_list.GetCellByIndex(index - 1);
		if (cellByIndex != null)
		{
			cellByIndex.StopAnim();
			cellByIndex.PlayAnim("anim_point_in");
		}
	}

	private void DoHighLightTipEffect()
	{
		foreach (CellBattleEnergy value in m_list.GetCells().Values)
		{
			if (value.index - 1 <= _curEnergyPoint)
			{
				value.SetHighNodeActive(active: true);
			}
		}
	}

	public override void OnClose()
	{
		RemoveListeners();
		_timer.RemoveTimer("ModuleBattleEnergy");
	}

	private void OnFormationNoEnergy()
	{
		foreach (CellBattleEnergy value in m_list.GetCells().Values)
		{
			value.PlayAnim("anim_point_nopower");
		}
	}

	private void OnSetMainControl()
	{
		foreach (CellBattleEnergy value in m_list.GetCells().Values)
		{
			value.SetHighNodeActive(active: false);
		}
	}

	private void OnBattleHeroWarningLock(ulong heroId)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null || controllingHeroEntity.GetEntity<HeroEntity>().data.UUID != heroId)
		{
			return;
		}
		ulong num = 0uL;
		foreach (FormationHero value in AzurWorld.playerMgr.myPlayerData.formationHeroes.Values)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(value.heroEntityId);
			if (aliveEntity?.GetEntity<HeroEntity>() != null && aliveEntity?.GetEntity<HeroEntity>().data != null && !EntityManager.IsEntityDead(aliveEntity.GetEntity<HeroEntity>().data.entityId) && aliveEntity.GetEntity<HeroEntity>().data.aliveProperty.hp > 0f && value.createData.heroGuid == heroId)
			{
				num = heroId;
				break;
			}
		}
		if (LuaShitManager.BattleDataManager.DoFunc<ulong, bool>("getHeroWarningLock", heroId))
		{
			if (num != 0 && _curEnergyPoint >= 1)
			{
				DoHighLightTipEffect();
			}
			return;
		}
		foreach (CellBattleEnergy value2 in m_list.GetCells().Values)
		{
			value2.SetHighNodeActive(active: false);
		}
	}

	private void RegisterListeners()
	{
		LuaShitManager.FormationManager.DoMgrAddListenerFunc("formationNoEnergy", OnFormationNoEnergy);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("setMainControl", OnSetMainControl);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<ulong>("battleHeroWaringLock", OnBattleHeroWarningLock);
	}

	private void RemoveListeners()
	{
		LuaShitManager.FormationManager.DoMgrRemoveListenerFunc("formationNoEnergy", OnFormationNoEnergy);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("setMainControl", OnSetMainControl);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<ulong>("battleHeroWaringLock", OnBattleHeroWarningLock);
	}
}
