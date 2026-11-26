using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public abstract class ModuleDungeonEntrustEntranceBase : UIModule
{
	protected List<Transform> entranceTranList = new List<Transform>();

	private TDDungeonEntrustToggle m_config;

	private List<CellDungeonEntrustEntrance> m_entranceCellList;

	public override void Created()
	{
	}

	public void SetParam(int toggleConfigId, Action<Action<Action<bool>>> onClickEntrance, Func<int, string> getEntranceImg)
	{
		m_config = TDBaseTable<TDDungeonEntrustToggleTable, TDDungeonEntrustToggle, int>.GetData(toggleConfigId);
		if (!(m_config == null))
		{
			SetEntranceTranList();
			int num = math.min(entranceTranList.Count, m_config.dungeonEntrustType.Count);
			if (m_entranceCellList == null)
			{
				m_entranceCellList = new List<CellDungeonEntrustEntrance>(num);
			}
			for (int i = 0; i < num && i >= m_entranceCellList.Count; i++)
			{
				_CreateEntrance(m_config.dungeonEntrustType.get_Item(i), entranceTranList.get_Item(i), onClickEntrance, getEntranceImg(m_config.dungeonEntrustType.get_Item(i)));
			}
		}
	}

	private void _CreateEntrance(int typeId, Transform transform, Action<Action<Action<bool>>> onClickEntrance, string entranceImg)
	{
		CellDungeonEntrustEntrance cellDungeonEntrustEntrance = typeId switch
		{
			1 => AddModule<CellDungeonEntrustEntranceMainEntrust, GameObject>(this, transform.gameObject), 
			3 => AddModule<CellDungeonEntrustEntranceIntroductoryTraining, GameObject>(this, transform.gameObject), 
			6 => AddModule<CellDungeonEntrustEntranceWeeklyBoss, GameObject>(this, transform.gameObject), 
			7 => AddModule<CellDungeonEntrustEntranceDailyEntrust, GameObject>(this, transform.gameObject), 
			8 => AddModule<CellDungeonEntrustEntranceRogue, GameObject>(this, transform.gameObject), 
			9 => AddModule<CellDungeonEntrustEntranceAbyss, GameObject>(this, transform.gameObject), 
			10 => AddModule<CellDungeonEntrustEntranceTower, GameObject>(this, transform.gameObject), 
			11 => AddModule<CellDungeonEntrustEntranceNestCoop, GameObject>(this, transform.gameObject), 
			12 => AddModule<CellDungeonEntrustEntranceParty, GameObject>(this, transform.gameObject), 
			13 => AddModule<CellDungeonEntrustEntranceKiboArena, GameObject>(this, transform.gameObject), 
			_ => AddModule<CellDungeonEntrustEntrance, GameObject>(this, transform.gameObject), 
		};
		cellDungeonEntrustEntrance?.SetData(typeId, onClickEntrance, entranceImg);
		m_entranceCellList.Add(cellDungeonEntrustEntrance);
	}

	public abstract void EnterOtherPage();

	public abstract void ReturnToEntrancePage();

	protected abstract void SetEntranceTranList();

	public abstract void PlayTabChange(bool isLeft);

	public abstract void PlayLifeCycle(EUIStatus status);

	public abstract void InitAnim();
}
