using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleKiBoList : UIModule
{
	private const string PLAYER_LIST = "playerList";

	private const string ENEMY_LIST = "enemyList";

	private LListBinderModuleWrap<CellKiBoOnDuel> m_playerList;

	private LListBinderModuleWrap<CellKiBoOnDuel> m_enemyList;

	private List<RuntimeKiboduelPetData> playerKiBoList;

	private List<RuntimeKiboduelPetData> enemyKiBoList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_playerList = new LListBinderModuleWrap<CellKiBoOnDuel>("playerList", bind, this);
		m_enemyList = new LListBinderModuleWrap<CellKiBoOnDuel>("enemyList", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_playerList.Dispose();
		m_enemyList.Dispose();
	}

	public override void Created()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshKiboList, RefreshKiboList);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestart);
		playerKiBoList = AzurWorld.KiboDuelSystemMgr.playerKiBo;
		enemyKiBoList = AzurWorld.KiboDuelSystemMgr.enemyKiBo;
		m_playerList.SetOnAddAction(AddPlayerCell);
		m_enemyList.SetOnAddAction(AddEnemyCell);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshKiboList, RefreshKiboList);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestart);
	}

	public void OnRestart(EKiboDuelEvent e, VarList v)
	{
		m_playerList.Count = 0;
		m_enemyList.Count = 0;
	}

	public void RefreshKiboList(EKiboDuelEvent e, VarList v)
	{
		if (v.GetBool(2))
		{
			RefreshPlayerKiboList();
		}
		else
		{
			RefreshEnemyKiboList();
		}
	}

	public void RefreshPlayerKiboList()
	{
		if (playerKiBoList != null)
		{
			m_playerList.Count = playerKiBoList.Count;
		}
	}

	public void RefreshEnemyKiboList()
	{
		if (enemyKiBoList != null)
		{
			m_enemyList.Count = enemyKiBoList.Count;
		}
	}

	public void AddPlayerCell(GameObject go, int index, bool isAnimation, CellKiBoOnDuel cell)
	{
		if (go != null && playerKiBoList.Count > 0 && index >= 0 && index < playerKiBoList.Count)
		{
			RuntimeKiboduelPetData data = playerKiBoList.get_Item(index);
			cell.SetData(data, isPlayerPet: true);
		}
	}

	public void AddEnemyCell(GameObject go, int index, bool isAnimation, CellKiBoOnDuel cell)
	{
		if (go != null && enemyKiBoList.Count > 0 && index >= 0 && index < enemyKiBoList.Count)
		{
			RuntimeKiboduelPetData data = enemyKiBoList.get_Item(index);
			cell.SetData(data, isPlayerPet: false);
		}
	}
}
