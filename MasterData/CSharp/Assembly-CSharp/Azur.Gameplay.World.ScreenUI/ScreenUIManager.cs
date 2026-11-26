using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.ScreenUI;

public class ScreenUIManager : BasePlay<EChallengeEvent>
{
	internal struct ToAddUIData
	{
		public ScreenUIData uiData;

		public AliveEntity aliveEntity;
	}

	private Dictionary<int, ScreenUIData> m_ScreenUIDataDic;

	private Dictionary<int, ToAddUIData> m_ToAddDataDic;

	private List<ScreenUIData> m_ToRemoveList;

	protected override void OnCreate()
	{
		if (m_ScreenUIDataDic == null)
		{
			m_ScreenUIDataDic = new Dictionary<int, ScreenUIData>();
		}
		if (m_ToAddDataDic == null)
		{
			m_ToAddDataDic = new Dictionary<int, ToAddUIData>();
		}
		if (m_ToRemoveList == null)
		{
			m_ToRemoveList = new List<ScreenUIData>();
		}
		UpdateSource.RemoveLateUpdateEventHandler(OnLateUpdate);
		UpdateSource.AddLateUpdateEventHandler(OnLateUpdate, "ScreenUI");
	}

	protected override void OnDispose()
	{
		ClearScreenUI();
	}

	private void OnLateUpdate()
	{
		Dictionary<int, ToAddUIData> value;
		using (AzurCollectionPool<Dictionary<int, ToAddUIData>, KeyValuePair<int, ToAddUIData>>.Get(out value))
		{
			if (m_ToAddDataDic.Count > 0)
			{
				foreach (ToAddUIData value3 in m_ToAddDataDic.Values)
				{
					if (value3.aliveEntity.data.controlProperty.show)
					{
						value.set_Item(value3.uiData.entityId, value3);
					}
					m_ScreenUIDataDic.TryAdd(value3.uiData.entityId, value3.uiData);
					value3.aliveEntity.handler.AddOnShowActiveChangeHandler(OnEntityActive);
				}
				m_ToAddDataDic.Clear();
			}
			if (m_ToRemoveList.Count > 0)
			{
				foreach (ScreenUIData toRemove in m_ToRemoveList)
				{
					if (m_ScreenUIDataDic.ContainsKey(toRemove.entityId))
					{
						HideScreenUI(toRemove);
					}
					value.Remove(toRemove.entityId);
				}
				m_ToRemoveList.Clear();
			}
			if (value.Count > 0)
			{
				foreach (ToAddUIData value4 in value.Values)
				{
					value4.uiData.Show();
				}
			}
			if (m_ScreenUIDataDic.Count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<int, ScreenUIData> item in m_ScreenUIDataDic)
			{
				ScreenUIData value2 = item.Value;
				if (value2.show)
				{
					if (value2.handle == null || value2.handle.entity == null)
					{
						m_ToRemoveList.Add(value2);
					}
					else if (value2.hideType == ScreenUIDefine.EHideType.Time)
					{
						value2.duration -= Time.deltaTime;
						if (value2.duration <= 0f)
						{
							value2.show = false;
						}
					}
				}
				else
				{
					m_ToRemoveList.Add(value2);
				}
			}
		}
	}

	private void ClearScreenUI()
	{
		m_ToAddDataDic.Clear();
		m_ToRemoveList.Clear();
		foreach (KeyValuePair<int, ScreenUIData> item in m_ScreenUIDataDic)
		{
			ClassManager.Free(item.Value);
		}
		m_ScreenUIDataDic.Clear();
	}

	private void HideScreenUI(ScreenUIData data)
	{
		(data.handle?.GetEntity<AliveEntity>())?.handler.RemoveOnShowActiveChangeHandler(OnEntityActive);
		data.Hide();
		m_ScreenUIDataDic.Remove(data.entityId);
		ClassManager.Free(data);
	}

	private void DefaultOnShowCb(ScreenUIData data)
	{
		Dispatch(EChallengeEvent.ShowScreenUI, VarList.Get() < data);
	}

	private void DefaultOnHideCb(ScreenUIData data)
	{
		Dispatch(EChallengeEvent.HideScreenUI, VarList.Get() < data);
	}

	private void OnEntityActive(bool active, int entityId)
	{
		if (m_ScreenUIDataDic.TryGetValue(entityId, out var value))
		{
			if (active)
			{
				value.Show();
			}
			else
			{
				value.Hide();
			}
		}
	}

	public bool IsEntityHasScreenUI(int entityId)
	{
		if (!m_ScreenUIDataDic.ContainsKey(entityId))
		{
			return m_ToAddDataDic.ContainsKey(entityId);
		}
		return true;
	}

	public Dictionary<int, ScreenUIData> GetAllScreenUIData()
	{
		return m_ScreenUIDataDic;
	}

	public void ForceHideScreenUIByEntityId(int entityId)
	{
		if (m_ToAddDataDic.TryGetValue(entityId, out var value))
		{
			m_ToAddDataDic.Remove(entityId);
			ClassManager.Free(value.uiData);
		}
		if (m_ScreenUIDataDic.TryGetValue(entityId, out var value2))
		{
			HideScreenUI(value2);
		}
	}

	public int CreateScreenUI(EntityHandle handle, ScreenUIDefine.EHideType hideType = ScreenUIDefine.EHideType.Time, float duration = 9999999f, int cfgId = -1, Action<ScreenUIData> showCb = null, Action<ScreenUIData> hideCb = null, ScreenUIDefine.ERefreshType refreshType = ScreenUIDefine.ERefreshType.Add, ScreenUIDefine.EScreenUIType type = ScreenUIDefine.EScreenUIType.PositionTip)
	{
		AliveEntity aliveEntity = handle?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.data.entityId == 0 || (!(aliveEntity is WorldEntity) && !(aliveEntity is HeroEntity)))
		{
			return 0;
		}
		if (m_ToAddDataDic.TryGetValue(aliveEntity.data.entityId, out var value))
		{
			return value.uiData.entityId;
		}
		if (m_ScreenUIDataDic.TryGetValue(aliveEntity.data.entityId, out var value2))
		{
			if (hideType == ScreenUIDefine.EHideType.Time)
			{
				if (value2.hideType == ScreenUIDefine.EHideType.Time)
				{
					value2.RefreshDuration(duration);
				}
			}
			else
			{
				value2.hideType = hideType;
			}
			value2.OnShowCb = showCb ?? value2.OnShowCb;
			value2.OnHideCb = hideCb ?? value2.OnHideCb;
			return value2.entityId;
		}
		ScreenUIData screenUIData = ClassManager.Get<ScreenUIData>();
		screenUIData.entityId = aliveEntity.data.entityId;
		screenUIData.handle = handle;
		screenUIData.show = true;
		screenUIData.hideType = hideType;
		screenUIData.refreshType = refreshType;
		screenUIData.duration = duration;
		if (cfgId < 0 && aliveEntity is WorldEntity worldEntity)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
			if (data != null)
			{
				cfgId = data.entityTip;
			}
		}
		screenUIData.cfgId = cfgId;
		screenUIData.OnShowCb = showCb ?? new Action<ScreenUIData>(DefaultOnShowCb);
		screenUIData.OnHideCb = hideCb ?? new Action<ScreenUIData>(DefaultOnHideCb);
		screenUIData.type = type;
		ToAddUIData value3 = new ToAddUIData
		{
			uiData = screenUIData,
			aliveEntity = aliveEntity
		};
		m_ToAddDataDic.Add(screenUIData.entityId, value3);
		return screenUIData.entityId;
	}

	public void OnLeaveScene()
	{
		ClearScreenUI();
	}
}
