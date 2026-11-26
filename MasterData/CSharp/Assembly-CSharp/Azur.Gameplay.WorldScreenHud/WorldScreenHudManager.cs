using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldScreenHud;

public class WorldScreenHudManager : BasePlay<EWorldScreenHudEvent>
{
	private struct RegisterHudCommand
	{
		public EScreenHudType hudType;

		public EntityHandle targetEntityHandle;
	}

	private int m_uIdPoint;

	private Dictionary<int, ScreenHudEntityBase> m_UidHudEntityDic = new Dictionary<int, ScreenHudEntityBase>();

	private HashSet<int> m_VisibleHudIds = new HashSet<int>();

	private Dictionary<int, Dictionary<EScreenHudType, int>> m_EntityIdHudUidDic = new Dictionary<int, Dictionary<EScreenHudType, int>>();

	private Queue<RegisterHudCommand> m_RegisterCommands = new Queue<RegisterHudCommand>();

	private HashSet<string> m_BlockReasons = new HashSet<string>();

	private bool m_IsHudBlocked;

	public void RegisterHud(EScreenHudType hudType, EntityHandle targetEntityHandle)
	{
		if (hudType != EScreenHudType.None && targetEntityHandle != null && targetEntityHandle.IsValid())
		{
			Page page = UIManager.GetPage("pageScreenHud");
			if (page == null || page.status == EUIStatus.None || page.status == EUIStatus.ReqOpen || page.status == EUIStatus.ReqClose || page.status == EUIStatus.Closed)
			{
				m_RegisterCommands.Enqueue(new RegisterHudCommand
				{
					hudType = hudType,
					targetEntityHandle = targetEntityHandle
				});
				UIManager.Open("pageScreenHud", null, OnHudUIOpened);
			}
			else
			{
				RegisterHudInternal(hudType, targetEntityHandle);
			}
		}
	}

	public void UnregisterHud(EScreenHudType hudType, EntityHandle targetEntityHandle)
	{
		if (hudType != EScreenHudType.None && targetEntityHandle != null && targetEntityHandle.IsValid() && m_EntityIdHudUidDic.TryGetValue(targetEntityHandle.entity.data.entityId, out var value) && value.Remove(hudType, out var value2))
		{
			if (value.Count == 0)
			{
				AzurCollectionPool<Dictionary<EScreenHudType, int>, KeyValuePair<EScreenHudType, int>>.Release(value);
				m_EntityIdHudUidDic.Remove(targetEntityHandle.entity.data.entityId);
			}
			UnregisterInternal(value2);
		}
	}

	public void UnregisterAllTypeHud(EntityHandle targetEntity)
	{
		if (targetEntity == null || !targetEntity.IsValid() || !m_EntityIdHudUidDic.TryGetValue(targetEntity.entity.data.entityId, out var value))
		{
			return;
		}
		List<EScreenHudType> list = AzurCollectionPool<List<EScreenHudType>, EScreenHudType>.Get();
		list.AddRange(value.Keys);
		foreach (EScreenHudType item in list)
		{
			UnregisterHud(item, targetEntity);
		}
		list.Clear();
		AzurCollectionPool<List<EScreenHudType>, EScreenHudType>.Release(list);
	}

	public bool IsHudValid(int uId)
	{
		return m_UidHudEntityDic.ContainsKey(uId);
	}

	public bool TryGetHudEntity(int uId, out ScreenHudEntityBase hudEntity)
	{
		return m_UidHudEntityDic.TryGetValue(uId, out hudEntity);
	}

	public bool TryGetHudEntity(EntityHandle entity, EScreenHudType hudType, out ScreenHudEntityBase hudEntity)
	{
		hudEntity = null;
		if (entity == null || !entity.IsValid() || entity.entity.data.entityId == 0)
		{
			return false;
		}
		if (m_EntityIdHudUidDic.TryGetValue(entity.entity.data.entityId, out var value) && value.TryGetValue(hudType, out var value2))
		{
			return m_UidHudEntityDic.TryGetValue(value2, out hudEntity);
		}
		return false;
	}

	public void SetHudBlock(string reason, bool isBlock)
	{
		if (isBlock)
		{
			m_BlockReasons.Add(reason);
		}
		else
		{
			m_BlockReasons.Remove(reason);
		}
		SetHudBlockInternal(m_BlockReasons.Count > 0);
	}

	private void SetHudBlockInternal(bool isBlock)
	{
		if (isBlock == m_IsHudBlocked)
		{
			return;
		}
		m_IsHudBlocked = isBlock;
		if (UIManager.GetPage("pageScreenHud") == null)
		{
			return;
		}
		if (m_IsHudBlocked)
		{
			foreach (int visibleHudId in m_VisibleHudIds)
			{
				if (m_UidHudEntityDic.TryGetValue(visibleHudId, out var value))
				{
					Dispatch(EWorldScreenHudEvent.HudEntityHide, VarList.Get() < visibleHudId < (int)value.hudType);
				}
			}
			m_VisibleHudIds.Clear();
			UIManager.ShowOrHide("pageScreenHud", showOrHide: false);
			return;
		}
		foreach (KeyValuePair<int, ScreenHudEntityBase> item in m_UidHudEntityDic)
		{
			ScreenHudEntityBase value2 = item.Value;
			if (value2.isVisible && m_VisibleHudIds.Add(item.Key))
			{
				Dispatch(EWorldScreenHudEvent.HudEntityShow, VarList.Get() < value2.uId < (int)value2.hudType);
			}
			if (m_VisibleHudIds.Count > 0 && UIManager.IsPageHidden("pageScreenHud"))
			{
				UIManager.ShowOrHide("pageScreenHud", showOrHide: true);
			}
		}
	}

	private void UnregisterInternal(int uId)
	{
		if (!m_UidHudEntityDic.TryGetValue(uId, out var value))
		{
			MJLog.LogError("hud解注册中无法找到指定uid的hudEntity");
			return;
		}
		if (value.isVisible)
		{
			OnHudEntityVisibleChanged(value, isVisibleBefore: true);
		}
		m_UidHudEntityDic.Remove(uId);
		Dispatch(EWorldScreenHudEvent.HudEntityRemoved, VarList.Get() < uId < (int)value.hudType);
		ClassManager.Free(value);
		if (m_UidHudEntityDic.Count == 0)
		{
			UIManager.ShowOrHide("pageScreenHud", showOrHide: false);
		}
	}

	private void OnHudUIOpened(bool succeed)
	{
		if (!succeed)
		{
			return;
		}
		while (m_RegisterCommands.Count > 0)
		{
			RegisterHudCommand registerHudCommand = m_RegisterCommands.Dequeue();
			RegisterHudInternal(registerHudCommand.hudType, registerHudCommand.targetEntityHandle);
		}
		if (!m_IsHudBlocked)
		{
			return;
		}
		foreach (int visibleHudId in m_VisibleHudIds)
		{
			if (m_UidHudEntityDic.TryGetValue(visibleHudId, out var value))
			{
				Dispatch(EWorldScreenHudEvent.HudEntityHide, VarList.Get() < visibleHudId < (int)value.hudType);
			}
		}
		m_VisibleHudIds.Clear();
		UIManager.ShowOrHide("pageScreenHud", showOrHide: false);
	}

	private void RegisterHudInternal(EScreenHudType hudType, EntityHandle targetEntityHandle)
	{
		if (targetEntityHandle == null)
		{
			return;
		}
		AliveEntity entity = targetEntityHandle.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid() || entity.data.entityId == 0)
		{
			return;
		}
		if (!m_EntityIdHudUidDic.TryGetValue(entity.data.entityId, out var value))
		{
			value = AzurCollectionPool<Dictionary<EScreenHudType, int>, KeyValuePair<EScreenHudType, int>>.Get();
			m_EntityIdHudUidDic.Add(entity.data.entityId, value);
		}
		if (!value.ContainsKey(hudType))
		{
			ScreenHudEntityBase screenHudEntityBase = null;
			switch (hudType)
			{
			case EScreenHudType.Alert:
				screenHudEntityBase = ClassManager.Get<AlertScreenHudEntity>();
				break;
			case EScreenHudType.None:
				return;
			}
			m_UidHudEntityDic.Add(++m_uIdPoint, screenHudEntityBase);
			value.Add(hudType, m_uIdPoint);
			screenHudEntityBase.Init(m_uIdPoint, hudType, targetEntityHandle, OnHudEntityVisibleChanged);
			Dispatch(EWorldScreenHudEvent.HudEntityAdded, VarList.Get() < screenHudEntityBase.uId < (int)hudType);
			if (screenHudEntityBase.isVisible)
			{
				OnHudEntityVisibleChanged(screenHudEntityBase, isVisibleBefore: false);
			}
		}
	}

	private void SubscribeEvents()
	{
		EntityManager.AddEntityOnRemoveHandler(OnEntityRemove);
	}

	private void UnSubscribeEvents()
	{
		EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove);
	}

	private void OnEntityRemove(EntityHandle entityHandle)
	{
		UnregisterAllTypeHud(entityHandle);
	}

	private void OnHudEntityVisibleChanged(ScreenHudEntityBase hud, bool isVisibleBefore)
	{
		if (m_IsHudBlocked)
		{
			return;
		}
		if (!isVisibleBefore)
		{
			if (m_VisibleHudIds.Add(hud.uId))
			{
				if (UIManager.IsPageHidden("pageScreenHud"))
				{
					UIManager.ShowOrHide("pageScreenHud", showOrHide: true);
				}
				Dispatch(EWorldScreenHudEvent.HudEntityShow, VarList.Get() < hud.uId < (int)hud.hudType);
			}
		}
		else if (m_VisibleHudIds.Remove(hud.uId))
		{
			Dispatch(EWorldScreenHudEvent.HudEntityHide, VarList.Get() < hud.uId < (int)hud.hudType);
			if (m_VisibleHudIds.Count == 0)
			{
				UIManager.ShowOrHide("pageScreenHud", showOrHide: false);
			}
		}
	}

	protected override void OnCreate()
	{
		m_uIdPoint = 0;
		SubscribeEvents();
	}

	protected override void OnDispose()
	{
		UnSubscribeEvents();
		if (UIManager.GetPage("pageScreenHud") != null)
		{
			UIManager.Close("pageScreenHud");
		}
		m_IsHudBlocked = false;
		m_uIdPoint = 0;
		m_UidHudEntityDic.Clear();
		foreach (Dictionary<EScreenHudType, int> value in m_EntityIdHudUidDic.Values)
		{
			AzurCollectionPool<Dictionary<EScreenHudType, int>, KeyValuePair<EScreenHudType, int>>.Release(value);
		}
		m_EntityIdHudUidDic.Clear();
		m_VisibleHudIds.Clear();
		m_RegisterCommands.Clear();
		m_BlockReasons.Clear();
	}
}
