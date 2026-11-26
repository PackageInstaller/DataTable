using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleDuelTarget : UIModule
{
	public class DuelTargetData
	{
		public int id;

		public int value;
	}

	private const string TARGET_LIST = "targetList";

	private const string CONTENT_ACTIVE = "contentActive";

	private LListBinderModuleWrap<CellPetDuelTarget> m_targetList;

	private GameObjectBinderWrapBool m_contentActive;

	private List<DuelTargetData> targetData = new List<DuelTargetData>();

	private CellPetDuelTarget listCell;

	private DuelTargetData curData;

	private LuaTable PetDuelStore => LuaManager.GetTable("L_PetDuelStore");

	public override void BindComponent()
	{
		base.BindComponent();
		m_targetList = new LListBinderModuleWrap<CellPetDuelTarget>("targetList", bind, this);
		m_contentActive = new GameObjectBinderWrapBool("contentActive", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_targetList.Dispose();
	}

	public override void Created()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.TaskCompeleted, OnTaskComplete);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
		m_targetList.SetOnAddAction(AddCell);
	}

	private void AddCell(GameObject obj, int index, bool ani, CellPetDuelTarget cell)
	{
		if (curData != null)
		{
			listCell = cell;
			listCell.SetData(curData);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ResetData();
		InitTargetData();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.TaskCompeleted, OnTaskComplete);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
	}

	private void InitTargetData()
	{
		int key = PetDuelStore.DoFunc<int>("getCurChallengeLevelId");
		targetData.Clear();
		foreach (int item in TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(key).task)
		{
			targetData.Add(new DuelTargetData
			{
				id = item,
				value = 0
			});
		}
		m_contentActive.Value = targetData.Count > 0;
		if (targetData.Count != 0)
		{
			RefreshTargetList();
		}
	}

	private void RefreshTargetList()
	{
		if (targetData.Count <= 0)
		{
			return;
		}
		DuelTargetData duelTargetData = null;
		foreach (DuelTargetData targetDatum in targetData)
		{
			TDKiboDuelTask data = TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>.GetData(targetDatum.id);
			if (targetDatum.value < data.completionTimes)
			{
				duelTargetData = targetDatum;
				break;
			}
		}
		if (duelTargetData == null)
		{
			duelTargetData = targetData.get_Item(targetData.Count - 1);
		}
		curData = duelTargetData;
		if (listCell != null)
		{
			listCell.SetData(duelTargetData);
		}
		if (listCell == null)
		{
			m_targetList.Count = 1;
		}
	}

	private void OnTaskComplete(EKiboDuelEvent e, VarList v)
	{
		int num = v.GetInt(0);
		foreach (DuelTargetData targetDatum in targetData)
		{
			if (targetDatum.id == num)
			{
				targetDatum.value++;
			}
		}
		RefreshTargetList();
	}

	private void OnRestartKiboDuel(EKiboDuelEvent e, VarList v)
	{
		ResetData();
		InitTargetData();
	}

	private void ResetData()
	{
		listCell = null;
		curData = null;
		m_targetList.Count = 0;
		targetData.Clear();
	}
}
