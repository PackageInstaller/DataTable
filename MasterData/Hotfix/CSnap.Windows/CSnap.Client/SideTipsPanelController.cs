using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class SideTipsPanelController : APanelController
{
	private MonoSideTipsPanelController monoData;

	private string[] aryScreenId = new string[5] { "LobbyMainWindowController", "RoleDetailsWindowController", "StoreWindowController", "BattleResultDisplayWindowController", "BattleResultMainWindowController" };

	private List<SideTipsItemView> _listShowSideTips;

	private List<SideTipData> _listFilterSideTips;

	private ModelTask _modelTask;

	private int _sideTipsMaxNum = 2;

	private string _curScreenId;

	private bool _bUpdate;

	protected override void OnOpen()
	{
		_listShowSideTips = CollectionPool<List<SideTipsItemView>, SideTipsItemView>.Get();
		_listFilterSideTips = CollectionPool<List<SideTipData>, SideTipData>.Get();
		_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		Signals.Get<SideTipSignal>().AddListener(AddSideTips);
		Signals.Get<OpenWindowOrPanelSignal>().AddListener(OnOpenWindowOrPanelSignal);
		OnOpenWindowOrPanelSignal(ScreenId);
		AddUpdate();
	}

	protected override void OnClose()
	{
		monoData.listTips.IdleAll();
		Signals.Get<SideTipSignal>().RemoveListener(AddSideTips);
		Signals.Get<OpenWindowOrPanelSignal>().RemoveListener(OnOpenWindowOrPanelSignal);
		if (_listShowSideTips != null)
		{
			CollectionPool<List<SideTipsItemView>, SideTipsItemView>.Release(_listShowSideTips);
			_listShowSideTips = null;
		}
		if (_listFilterSideTips != null)
		{
			CollectionPool<List<SideTipData>, SideTipData>.Release(_listFilterSideTips);
			_listFilterSideTips = null;
		}
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		float deltaTime = Time.deltaTime;
		for (int num = _listShowSideTips.Count - 1; num >= 0; num--)
		{
			SideTipsItemView sideTipsItemView = _listShowSideTips.get_Item(num);
			sideTipsItemView.DoRefresh(deltaTime);
			if (sideTipsItemView.state == 3)
			{
				_listShowSideTips.RemoveAt(num);
				monoData.listTips.IdleItem(sideTipsItemView.gameObject);
			}
		}
		if (!_bUpdate || MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LoadingPanelController") || _listShowSideTips.Count >= _sideTipsMaxNum || _listFilterSideTips.Count <= 0)
		{
			return;
		}
		SideTipData sideTipData = GetSideTipData(_curScreenId);
		if (sideTipData.Equals(default))
		{
			return;
		}
		SideTipsItemView sideTipsItemView2 = null;
		switch (sideTipData.Type)
		{
		case 1:
		case 2:
			sideTipsItemView2 = monoData.listTips.AddMultiItem("SideTipItem_1").GetComponent<SideTipsItemView>();
			break;
		case 3:
		{
			if (_modelTask.TryGetTaskInfo(sideTipData.iParam1, out var taskinfo))
			{
				sideTipsItemView2 = ((taskinfo.state != ACTIVITY_TASK_STATE.AtsDoing) ? monoData.listTips.AddMultiItem("SideTipItem_2").GetComponent<SideTipsItemView>() : monoData.listTips.AddMultiItem("SideTipItem_3").GetComponent<SideTipsItemView>());
			}
			break;
		}
		}
		if (sideTipsItemView2 != null)
		{
			sideTipsItemView2.OnCreate(sideTipData);
			_listShowSideTips.Add(sideTipsItemView2);
		}
	}

	private void AddSideTips(SideTipData obj)
	{
		if (obj.Type == 3)
		{
			Tables tables = PbConfigManager.GetTables();
			cfg.common.ActivityTask activityTask = tables.TbActivityTask.Get(obj.iParam1);
			if (activityTask == null || !activityTask.Ifshow || IsSideTipsPrefixInProcess(activityTask))
			{
				return;
			}
			int i = 0;
			for (int count = _listFilterSideTips.Count; i < count; i++)
			{
				SideTipData value = _listFilterSideTips.get_Item(i);
				if (value.Type != 3)
				{
					continue;
				}
				cfg.common.ActivityTask activityTask2 = tables.TbActivityTask.Get(value.iParam1);
				if (activityTask2 != null && activityTask2.RelatedTag.Count >= 2 && activityTask.RelatedTag.Count >= 2 && activityTask2.RelatedTag.get_Item(0) == activityTask.RelatedTag.get_Item(0))
				{
					if (activityTask2.RelatedTag.get_Item(1) < activityTask.RelatedTag.get_Item(1))
					{
						value.iParam1 = obj.iParam1;
						value.iParam2 = obj.iParam2;
						_listFilterSideTips.set_Item(i, value);
					}
					return;
				}
			}
			_listFilterSideTips.Add(obj);
		}
		else if (!_listFilterSideTips.Contains(obj))
		{
			_listFilterSideTips.Add(obj);
		}
	}

	private bool IsSideTipsPrefixInProcess(cfg.common.ActivityTask tbAcT)
	{
		Tables tables = PbConfigManager.GetTables();
		if (tbAcT != null)
		{
			if (tbAcT.Prefix == 0)
			{
				return false;
			}
			int prefix = tbAcT.Prefix;
			while (prefix != 0)
			{
				cfg.common.ActivityTask activityTask = tables.TbActivityTask.Get(prefix);
				if (activityTask != null)
				{
					foreach (SideTipData listFilterSideTip in _listFilterSideTips)
					{
						if (listFilterSideTip.Type == 3 && listFilterSideTip.iParam1 == activityTask.Id)
						{
							return true;
						}
					}
					prefix = activityTask.Prefix;
					continue;
				}
				return false;
			}
		}
		return false;
	}

	private SideTipData GetSideTipData(string screenId)
	{
		if (_listFilterSideTips.Count == 0)
		{
			return default;
		}
		switch (screenId)
		{
		case "LobbyMainWindowController":
		{
			SideTipData result = _listFilterSideTips.get_Item(0);
			_listFilterSideTips.RemoveAt(0);
			return result;
		}
		case "RoleDetailsWindowController":
		case "StoreWindowController":
		case "BattleResultDisplayWindowController":
		case "BattleResultMainWindowController":
		{
			SideTipData sideTipData = default;
			foreach (SideTipData listFilterSideTip in _listFilterSideTips)
			{
				if (listFilterSideTip.Type == 3)
				{
					sideTipData = listFilterSideTip;
				}
			}
			_listFilterSideTips.Remove(sideTipData);
			return sideTipData;
		}
		default:
			return default;
		}
	}

	private void OnOpenWindowOrPanelSignal(string openScreenId)
	{
		_bUpdate = false;
		int i = 0;
		for (int num = aryScreenId.Length; i < num; i++)
		{
			string text = aryScreenId[i];
			if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(text))
			{
				_curScreenId = text;
				_bUpdate = true;
				break;
			}
		}
		switch (openScreenId)
		{
		case "LobbyMainWindowController":
			_sideTipsMaxNum = 2;
			break;
		case "RoleDetailsWindowController":
			_sideTipsMaxNum = 2;
			break;
		case "StoreWindowController":
			_sideTipsMaxNum = 2;
			break;
		case "BattleResultDisplayWindowController":
		case "BattleResultMainWindowController":
			_sideTipsMaxNum = 99;
			break;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSideTipsPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
