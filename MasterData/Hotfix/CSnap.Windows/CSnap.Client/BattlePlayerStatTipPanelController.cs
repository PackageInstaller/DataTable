using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class BattlePlayerStatTipPanelController : APanelController
{
	private MonoBattlePlayerStatTipPanelController monoData;

	private Dictionary<string, InGameTipItemView> _dicTipsItemViePool = new Dictionary<string, InGameTipItemView>();

	private Dictionary<int, List<InGameTipData>> _dicTraceDataQueue = new Dictionary<int, List<InGameTipData>>();

	private List<InGameTipItemView> _activeItemLst = new List<InGameTipItemView>();

	private int idx;

	protected override void OnOpen()
	{
		Signals.Get<InGamePlayerStatTipsSignal>().AddListener(TryAddTips);
		AddLateUpdate();
	}

	protected override void OnClose()
	{
		Signals.Get<InGamePlayerStatTipsSignal>().RemoveListener(TryAddTips);
		RemoveLateUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnLateUpdate()
	{
		base.OnLateUpdate();
		if (_activeItemLst.Count > 0)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			for (int num = _activeItemLst.Count - 1; num >= 0; num--)
			{
				InGameTipItemView inGameTipItemView = _activeItemLst.get_Item(num);
				switch (inGameTipItemView.curStat)
				{
				case eTipStatType.None:
					TryHideTips(inGameTipItemView);
					_activeItemLst.RemoveAt(num);
					break;
				case eTipStatType.Enter:
					if (!inGameTipItemView.IsPlaying(inGameTipItemView.curStat))
					{
						inGameTipItemView.Duration();
					}
					break;
				case eTipStatType.Duration:
					if (!inGameTipItemView.OnDuration(world.CommandFrame))
					{
						inGameTipItemView.Exit();
					}
					break;
				case eTipStatType.Exit:
					if (!inGameTipItemView.IsPlaying(inGameTipItemView.curStat))
					{
						TryHideTips(inGameTipItemView);
						_activeItemLst.RemoveAt(num);
					}
					break;
				}
			}
		}
		foreach (List<InGameTipData> value in _dicTraceDataQueue.Values)
		{
			TryShowTips(value);
		}
	}

	private void TryAddTips(BroadcastParamData data, bool isAdd)
	{
		if (isAdd)
		{
			TryAddTips(data);
		}
		else
		{
			TryRemoveTips(data);
		}
	}

	private void TryAddTips(BroadcastParamData data)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(data.tipsConfigId);
		if (tipsConfig == null)
		{
			return;
		}
		if (!_dicTipsItemViePool.ContainsKey(tipsConfig.Prefab))
		{
			_dicTipsItemViePool.set_Item(tipsConfig.Prefab, (InGameTipItemView)null);
			AssetFacade4Battle.AsyncInstantiateGameObject(tipsConfig.Prefab, OnPrefabLoadCompleted, tipsConfig.Prefab, monoData.ChildItem);
		}
		if (!_dicTraceDataQueue.TryGetValue(tipsConfig.Queue, out var value))
		{
			value = CollectionPool<List<InGameTipData>, InGameTipData>.Get();
			_dicTraceDataQueue.Add(tipsConfig.Queue, value);
		}
		int num = -1;
		int i = 0;
		for (int count = value.Count; i < count; i++)
		{
			InGameTipData inGameTipData = value.get_Item(i);
			if (inGameTipData.tipsConfig.Priority < tipsConfig.Priority)
			{
				num = i;
				break;
			}
			if (inGameTipData.tipsConfig.Priority != tipsConfig.Priority)
			{
				continue;
			}
			if (inGameTipData.tipsConfig.ConflictType > 0 && inGameTipData.tipsConfig.ConflictType == tipsConfig.ConflictType)
			{
				if (inGameTipData.tipsConfigId == tipsConfig.Id)
				{
					inGameTipData.endFrame = GetEndFrame(MonoSingleton<UIViewManager>.Instance.GetWorld(), tipsConfig);
					return;
				}
				num = 1;
			}
			else if (inGameTipData.tipsConfig.ConflictType < 0 && inGameTipData.tipsConfig.ConflictType == tipsConfig.ConflictType)
			{
				return;
			}
		}
		InGameTipData traceData = GetTraceData(data, tipsConfig);
		if (traceData == null)
		{
			return;
		}
		if (tipsConfig.Id == 400)
		{
			if (value.Count == 0)
			{
				value.Add(traceData);
			}
			return;
		}
		switch (num)
		{
		case -1:
			value.Add(traceData);
			break;
		case 0:
			num = 1;
			value.Insert(num, traceData);
			break;
		default:
			value.Insert(num, traceData);
			break;
		}
	}

	private void TryRemoveTips(BroadcastParamData data)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(data.tipsConfigId);
		if (tipsConfig == null || !_dicTraceDataQueue.TryGetValue(tipsConfig.Queue, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).tipsConfigId == data.tipsConfigId)
			{
				value.get_Item(i).isOver = true;
			}
		}
	}

	private void TryShowTips(List<InGameTipData> dataList)
	{
		if (dataList.Count <= 0)
		{
			return;
		}
		InGameTipData inGameTipData = dataList.get_Item(0);
		if (inGameTipData.isOver)
		{
			dataList.RemoveAt(0);
			TryShowTips(dataList);
		}
		else
		{
			if (!_dicTipsItemViePool.TryGetValue(inGameTipData.tipsConfig.Prefab, out var value) || !(value != null))
			{
				return;
			}
			if (inGameTipData.isPlay)
			{
				if (value.curStat == eTipStatType.None)
				{
					inGameTipData.isOver = true;
				}
			}
			else
			{
				inGameTipData.isPlay = true;
				inGameTipData.endFrame = GetEndFrame(MonoSingleton<UIViewManager>.Instance.GetWorld(), inGameTipData.tipsConfig);
				value.SetData(inGameTipData);
				value.Enter();
				_activeItemLst.Add(value);
			}
		}
	}

	private void TryHideTips(InGameTipItemView item)
	{
		item.HideUI();
	}

	private InGameTipData GetTraceData(BroadcastParamData paramData, TipsConfig cfg)
	{
		InGameTipData inGameTipData = GenericPool<InGameTipData>.Get();
		inGameTipData.idx = ++idx;
		inGameTipData.tipsConfigId = paramData.tipsConfigId;
		inGameTipData.tipsConfig = cfg;
		inGameTipData.isPlay = false;
		return inGameTipData;
	}

	private uint GetEndFrame(World world, TipsConfig cfg)
	{
		if (cfg.Duration == 0)
		{
			return 0u;
		}
		uint num = (uint)(cfg.Duration * world.CommandFrameRate / 1000);
		return num + world.CommandFrame;
	}

	private void OnPrefabLoadCompleted(GameObject target, object param)
	{
		if (target != null)
		{
			string key = (target.name = (string)param);
			InGameTipItemView component = target.GetComponent<InGameTipItemView>();
			if (component != null)
			{
				_dicTipsItemViePool.set_Item(key, component);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattlePlayerStatTipPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
