#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class ModeBroadcastPanelController : APanelController
{
	public class TraceData
	{
		public int tipsConfigId;

		public int state;

		public TipsConfig tbTipConfig;

		public int time;

		public int iParam1;

		public uint uiParam1;

		public object[] userData;

		public int audioIdx;

		public BroadcastTipItemView itemView;

		public bool isAnimPlaying
		{
			get
			{
				if (itemView != null && itemView.gameObject.activeSelf && itemView.anim != null)
				{
					return itemView.anim.isPlaying;
				}
				return false;
			}
		}

		public void PlayAnim(string anim)
		{
			if (itemView != null && itemView.anim != null && itemView.anim.GetClip(anim) != null)
			{
				itemView.anim.get_Item(anim).time = 0f;
				itemView.anim.Sample();
				itemView.anim.Play(anim);
			}
		}

		public void StopAnim()
		{
			if (itemView != null && itemView.anim != null)
			{
				itemView.anim.Stop();
			}
		}
	}

	private MonoModeBroadcastPanelController monoData;

	private Dictionary<string, BroadcastTipItemView> _dicTipsItemViePool = new Dictionary<string, BroadcastTipItemView>();

	private Dictionary<int, List<TraceData>> m_dicTraceDataQueue;

	protected override void OnOpen()
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (_dicTipsItemViePool.Count == 0)
		{
			int i = 0;
			for (int childCount = transform.childCount; i < childCount; i++)
			{
				BroadcastTipItemView component = transform.GetChild(i).GetComponent<BroadcastTipItemView>();
				if (component != null)
				{
					component.gameObject.SetActive(value: true);
					component.SetShow(bValue: false);
					_dicTipsItemViePool.set_Item(component.gameObject.name, component);
				}
			}
		}
		if (m_dicTraceDataQueue == null)
		{
			m_dicTraceDataQueue = CollectionPool<Dictionary<int, List<TraceData>>, KeyValuePair<int, List<TraceData>>>.Get();
		}
		Signals.Get<InGameBroadCastSignal>().AddListener(OnBroadcastSignal);
		Signals.Get<InGameCloseBoradcastSignal>().AddListener(OnBroadcastCloseSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<InGameBroadCastSignal>().RemoveListener(OnBroadcastSignal);
		Signals.Get<InGameCloseBoradcastSignal>().RemoveListener(OnBroadcastCloseSignal);
		if (m_dicTraceDataQueue != null)
		{
			foreach (KeyValuePair<int, List<TraceData>> item in m_dicTraceDataQueue)
			{
				foreach (TraceData item2 in item.Value)
				{
					GenericPool<TraceData>.Release(item2);
				}
				CollectionPool<List<TraceData>, TraceData>.Release(item.Value);
			}
			CollectionPool<Dictionary<int, List<TraceData>>, KeyValuePair<int, List<TraceData>>>.Release(m_dicTraceDataQueue);
			m_dicTraceDataQueue = null;
		}
		foreach (KeyValuePair<string, BroadcastTipItemView> item3 in _dicTipsItemViePool)
		{
			item3.Value.SetShow(bValue: false);
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void OnBroadcastSignal(BroadCastTraceData data)
	{
		BroadcastTipItemView itemView = GetItemView(data);
		if (itemView != null)
		{
			itemView.gameObject.SetActive(value: true);
			itemView.OnEnter(data);
		}
	}

	private void OnBroadcastCloseSignal(int tipsConfigId)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(tipsConfigId);
		if (tipsConfig != null && tipsConfigId == 400 && _dicTipsItemViePool.TryGetValue(tipsConfig.Prefab, out var value))
		{
			value.SetShow(bValue: false);
		}
		foreach (KeyValuePair<int, List<TraceData>> item in m_dicTraceDataQueue)
		{
			List<TraceData> value2 = item.Value;
			for (int num = value2.Count - 1; num >= 0; num--)
			{
				TraceData traceData = value2.get_Item(num);
				if (traceData.tipsConfigId == tipsConfigId)
				{
					if (num == 0 && !string.IsNullOrEmpty(traceData.tbTipConfig.Fadeoutsfx))
					{
						AudioManager.Instance.PostVFXEvent(traceData.tbTipConfig.Fadeoutsfx);
					}
					traceData.itemView.SetShow(bValue: false);
					GenericPool<TraceData>.Release(traceData);
					value2.RemoveAt(num);
				}
			}
		}
	}

	private BroadcastTipItemView GetItemView(BroadCastTraceData data)
	{
		TipsConfig tbTipConfig = data.tbTipConfig;
		BroadcastTipItemView value = null;
		if (string.IsNullOrEmpty(tbTipConfig.Prefab))
		{
			return null;
		}
		if (!_dicTipsItemViePool.TryGetValue(tbTipConfig.Prefab, out value))
		{
			GameObject gameObject = AssetFacade4Battle.InstantiateGameObject(tbTipConfig.Prefab, transform);
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
				value = gameObject.GetComponent<BroadcastTipItemView>();
			}
		}
		return value;
	}

	private void AddTraceData(BroadcastParamData paramData)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(paramData.tipsConfigId);
		if (tipsConfig != null && !string.IsNullOrEmpty(tipsConfig.Prefab))
		{
			if (tipsConfig.Type == 1)
			{
				return;
			}
			List<TraceData> value = null;
			if (!m_dicTraceDataQueue.TryGetValue(tipsConfig.Queue, out value))
			{
				value = CollectionPool<List<TraceData>, TraceData>.Get();
				m_dicTraceDataQueue.set_Item(tipsConfig.Queue, value);
			}
			int num = -1;
			int i = 0;
			for (int count = value.Count; i < count; i++)
			{
				TraceData traceData = value.get_Item(i);
				if (traceData.tbTipConfig.Priority < tipsConfig.Priority)
				{
					num = i;
					break;
				}
				if (traceData.tbTipConfig.Priority != tipsConfig.Priority)
				{
					continue;
				}
				if (traceData.tbTipConfig.ConflictType > 0 && traceData.tbTipConfig.ConflictType == tipsConfig.ConflictType)
				{
					GenericPool<TraceData>.Release(value.get_Item(i));
					TraceData traceData2 = GetTraceData(paramData);
					if (traceData2 != null)
					{
						value.set_Item(i, traceData2);
					}
					return;
				}
				if (traceData.tbTipConfig.ConflictType < 0 && traceData.tbTipConfig.ConflictType == tipsConfig.ConflictType)
				{
					return;
				}
			}
			TraceData traceData3 = GetTraceData(paramData);
			if (traceData3 == null)
			{
				return;
			}
			if (tipsConfig.Id == 400)
			{
				if (value.Count > 0)
				{
					value.set_Item(0, traceData3);
				}
				else
				{
					value.Add(traceData3);
				}
			}
			else if (num == -1)
			{
				value.Add(traceData3);
			}
			else
			{
				value.Insert(num, traceData3);
			}
		}
		else
		{
			Log.Error($"[ModeBroadCast] TipsConfig Error : {paramData.tipsConfigId}");
		}
	}

	private TraceData GetTraceData(BroadcastParamData paramData)
	{
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(paramData.tipsConfigId);
		if (tipsConfig.Type == 3)
		{
			return null;
		}
		BroadcastTipItemView value = null;
		if (!_dicTipsItemViePool.TryGetValue(tipsConfig.Prefab, out value))
		{
			GameObject gameObject = AssetFacade4Battle.InstantiateGameObject(tipsConfig.Prefab, transform);
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
				value = gameObject.GetComponent<BroadcastTipItemView>();
			}
		}
		if (value == null)
		{
			Log.Error("[ModeBroadCast] ItemView Null : " + tipsConfig.Prefab);
			return null;
		}
		TraceData traceData = GenericPool<TraceData>.Get();
		traceData.itemView = value;
		traceData.tipsConfigId = paramData.tipsConfigId;
		traceData.tbTipConfig = tipsConfig;
		traceData.state = 0;
		traceData.time = 0;
		traceData.userData = paramData.userData;
		traceData.iParam1 = paramData.iParam1;
		traceData.uiParam1 = paramData.uiParam1;
		traceData.audioIdx = paramData.audioIdx;
		return traceData;
	}

	private void UpdateTraceData(float deltaTime)
	{
		foreach (KeyValuePair<int, List<TraceData>> item in m_dicTraceDataQueue)
		{
			List<TraceData> value = item.Value;
			if (value.Count == 0)
			{
				continue;
			}
			TraceData traceData = value.get_Item(0);
			if (traceData.tbTipConfig.Content == 0)
			{
				traceData.itemView.SetShow(bValue: false);
				GenericPool<TraceData>.Release(traceData);
				value.RemoveAt(0);
			}
			else if (traceData.state == 0)
			{
				traceData.itemView.SetShow(bValue: true);
				traceData.itemView.OnEnter(traceData);
				traceData.state = 1;
			}
			else if (traceData.state == 1)
			{
				if (traceData.tbTipConfig.Duration != 0)
				{
					traceData.time += (int)(deltaTime * 1000f);
					if (traceData.time >= traceData.tbTipConfig.Duration)
					{
						if (!string.IsNullOrEmpty(traceData.tbTipConfig.Fadeoutsfx))
						{
							AudioManager.Instance.PostVFXEvent(traceData.tbTipConfig.Fadeoutsfx);
						}
						traceData.PlayAnim("Ani_" + traceData.itemView.gameObject.name + "_Out");
						traceData.state = 2;
					}
				}
				traceData.itemView.OnDuration(deltaTime, traceData);
			}
			else if (traceData.state == 2 && !traceData.isAnimPlaying)
			{
				traceData.itemView.OnExit(traceData);
				value.RemoveAt(0);
				traceData.itemView.SetShow(bValue: false);
				GenericPool<TraceData>.Release(traceData);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoModeBroadcastPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
