using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Azur.Gameplay.UI.Interact;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public sealed class WorldInteractUIController
{
	private const int CAPACITY = 16;

	private const string ModuleName_PlayerMountFly = "PlayerMountFly";

	private const string ModuleName_TmpPauseInput = "TmpPauseInput";

	private readonly HashSet<string> ForbidPageNames = new HashSet<string>(new string[9]
	{
		UIPageName.pageFaceIn,
		"pageHomePlayerEditNew",
		"pageWorldBattle",
		"dialogWindow",
		"dialogWindow_Common",
		"dialogWindow_NewStory",
		"pageShop",
		"pageBattlePetCatch",
		"PageHomeCropEditor"
	});

	private readonly List<WorldInteractData> m_CurrentShowButtonDatas = new List<WorldInteractData>(16);

	private readonly HashSet<int> m_CurrentShowButtonSIDs = new HashSet<int>(16);

	private readonly HashSet<int> m_PendingShowButtonSIDs = new HashSet<int>(16);

	private readonly List<WorldInteractObject> m_ActiveInteractBuffer = new List<WorldInteractObject>(16);

	private readonly HashSet<string> m_ForbidPages = new HashSet<string>(16);

	private readonly HashSet<string> m_ForbidModules = new HashSet<string>(16);

	private Func<int, WorldInteractObject> m_GetWorldInteract;

	private Action<List<WorldInteractObject>> m_FillActiveWorldInteracts;

	private bool m_HasPendingChanges;

	private bool m_ForcePendingRefresh;

	private HashSet<int> CurrentShowButtonSIDs => m_CurrentShowButtonSIDs;

	private int ForbidPageCount => m_ForbidPages.Count;

	private bool IsForbidByPage => m_ForbidPages.Count > 0;

	private bool IsForbidByModule => m_ForbidModules.Count > 0;

	private List<WorldInteractData> CurrentShowButtonDatas => m_CurrentShowButtonDatas;

	public void Bind(Func<int, WorldInteractObject> getWorldInteract, Action<List<WorldInteractObject>> fillActiveWorldInteracts)
	{
		m_GetWorldInteract = getWorldInteract;
		m_FillActiveWorldInteracts = fillActiveWorldInteracts;
	}

	public void ClearAll()
	{
		ClearInteractData();
		m_ForbidPages.Clear();
		m_ForbidModules.Clear();
		m_HasPendingChanges = false;
		m_ForcePendingRefresh = true;
		ApplyToPageInteractive(bForceRefreshUI: true);
	}

	private void ClearInteractData()
	{
		m_CurrentShowButtonDatas.Clear();
		m_CurrentShowButtonSIDs.Clear();
		m_PendingShowButtonSIDs.Clear();
		m_ActiveInteractBuffer.Clear();
	}

	public void RegisterEvents()
	{
		UIManager.RegisterEvent(EUIStatus.ReqOpen, OnPageReqOpen);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		ExternalManager.AddEvent(EExternalEventType.TmpPauseInput, OnTmpPauseInput);
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (playerMgr != null)
		{
			playerMgr.RegisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStatusChanged);
			playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnPlayerMountStatusChanged);
		}
		GameFlow.flowEvent?.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete, -10);
	}

	public void UnregisterEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.ReqOpen, OnPageReqOpen);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		ExternalManager.RemoveEvent(EExternalEventType.TmpPauseInput, OnTmpPauseInput);
		PlayerManager playerMgr = AzurWorld.playerMgr;
		if (playerMgr != null)
		{
			playerMgr.UnregisterEvent(EPlayerEvent.EPlayerMountStateChangeEvent, OnPlayerMountStatusChanged);
			playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnPlayerMountStatusChanged);
		}
		GameFlow.flowEvent?.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
	}

	public void RemoveInteract(int sId)
	{
		if (m_CurrentShowButtonSIDs.Contains(sId))
		{
			MarkPendingChanges(forceRefresh: false);
		}
	}

	internal void NotifyInteractChanged(bool forceRefreshUI)
	{
		MarkPendingChanges(forceRefreshUI);
	}

	private void MarkPendingChanges(bool forceRefresh)
	{
		m_HasPendingChanges = true;
		m_ForcePendingRefresh |= forceRefresh;
	}

	public bool FlushPendingChanges()
	{
		if (!m_HasPendingChanges)
		{
			return false;
		}
		return ApplyPendingChangesImmediately();
	}

	private bool ApplyPendingChangesImmediately(bool forceRefresh = false)
	{
		forceRefresh |= m_ForcePendingRefresh;
		m_HasPendingChanges = false;
		m_ForcePendingRefresh = false;
		return ApplyToPageInteractive(forceRefresh);
	}

	public void SetWorldInteractForbidModule(string module, bool bForbid)
	{
		SetForbidModule(module, bForbid);
		ApplyPendingChangesImmediately();
	}

	public int GetShownInteractiveCount()
	{
		FlushPendingChanges();
		return CurrentShowButtonDatas.Count;
	}

	private bool IsDataNeedShowUI(WorldInteractObject interact, bool bIsInPhoto)
	{
		WorldInteractData worldInteractData = interact?.GetData();
		if (worldInteractData == null)
		{
			return false;
		}
		if (!interact.HasUIButton)
		{
			return false;
		}
		if (!interact.CanTrigger || !interact.IsPresentationVisible)
		{
			return false;
		}
		if (bIsInPhoto)
		{
			return 114 == worldInteractData.ConfigId;
		}
		return true;
	}

	private bool IsPageNeedForbid(string pageName)
	{
		if (string.IsNullOrEmpty(pageName))
		{
			return false;
		}
		if (ForbidPageNames.Contains(pageName))
		{
			return true;
		}
		PageConfig pageConfig = UIManager.GetPageConfig(pageName);
		if (pageConfig.group != EUIGroup.Freedom)
		{
			return !pageConfig.control.controlMove;
		}
		return false;
	}

	private bool IsInPhoto()
	{
		PhotoPlayManager photoMgr = AzurWorld.photoMgr;
		if (photoMgr != null && photoMgr.isPhotoTask)
		{
			return false;
		}
		if (!m_ForbidPages.Contains(UIPageName.pagePhoto))
		{
			return false;
		}
		return ForbidPageCount <= 2;
	}

	private bool IsPlayerInMountFly()
	{
		if (AzurWorld.playerMgr.myPlayerData.GetPlayerIsRidingMount())
		{
			return AzurWorld.playerMgr.myPlayerData.mapData.GetMountStatus() == WorldMapPlayerMountStatusType.WmpmstFly;
		}
		return false;
	}

	private int DataSortCompare(WorldInteractData a, WorldInteractData b)
	{
		float num = Mathf.Cos(MathF.PI / 2f);
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		Vector3 vector = Vector3.zero;
		Vector3 forward = Vector3.forward;
		if (controllingEntity != null && controllingEntity.entity != null)
		{
			if (controllingEntity.entity.data != null)
			{
				vector = controllingEntity.entity.data.GetPosition();
			}
			Transform transform = controllingEntity.entity.transform?.GetRawTransform();
			if (transform != null)
			{
				forward = transform.forward;
			}
		}
		Vector3 worldPosition = m_GetWorldInteract(a.sId).GetWorldPosition();
		Vector3 worldPosition2 = m_GetWorldInteract(b.sId).GetWorldPosition();
		Vector3 vector2 = worldPosition - vector;
		Vector3 vector3 = worldPosition2 - vector;
		bool flag = Vector3.Dot(forward, vector2.normalized) > num;
		bool flag2 = Vector3.Dot(forward, vector3.normalized) > num;
		if (flag != flag2)
		{
			if (!flag)
			{
				return 1;
			}
			return -1;
		}
		int num2 = b.Priority.CompareTo(a.Priority);
		if (num2 != 0)
		{
			return num2;
		}
		float sqrMagnitude = vector2.sqrMagnitude;
		float sqrMagnitude2 = vector3.sqrMagnitude;
		return sqrMagnitude.CompareTo(sqrMagnitude2);
	}

	private bool SetForbidModule(string module, bool bForbid)
	{
		bool flag = false;
		if (bForbid)
		{
			return m_ForbidModules.Add(module);
		}
		return m_ForbidModules.Remove(module);
	}

	private bool SetForbidPage(string pageName, bool bForbid)
	{
		bool flag = false;
		if (bForbid)
		{
			return m_ForbidPages.Add(pageName);
		}
		return m_ForbidPages.Remove(pageName);
	}

	private bool CheckAndApplyModifyData()
	{
		m_PendingShowButtonSIDs.Clear();
		m_CurrentShowButtonDatas.Clear();
		m_ActiveInteractBuffer.Clear();
		bool flag = IsInPhoto();
		bool result = false;
		if (flag || (!IsForbidByPage && !IsForbidByModule))
		{
			m_FillActiveWorldInteracts?.Invoke(m_ActiveInteractBuffer);
			foreach (WorldInteractObject item in m_ActiveInteractBuffer)
			{
				if (IsDataNeedShowUI(item, flag))
				{
					WorldInteractData data = item.GetData();
					m_PendingShowButtonSIDs.Add(data.sId);
					m_CurrentShowButtonDatas.Add(data);
				}
			}
			m_CurrentShowButtonDatas.Sort(DataSortCompare);
		}
		if (!m_PendingShowButtonSIDs.SetEquals(m_CurrentShowButtonSIDs))
		{
			result = true;
			m_CurrentShowButtonSIDs.Clear();
			m_CurrentShowButtonSIDs.UnionWith(m_PendingShowButtonSIDs);
		}
		return result;
	}

	private void OnPageReqOpen(EUIStatus eState, VarList args)
	{
		string pageName = args.GetString(0);
		if (IsPageNeedForbid(pageName))
		{
			SetForbidPage(pageName, bForbid: true);
			ApplyPendingChangesImmediately();
		}
	}

	private void OnPageClosed(EUIStatus eState, VarList args)
	{
		string pageName = args.GetString(0);
		if (IsPageNeedForbid(pageName))
		{
			SetForbidPage(pageName, bForbid: false);
			ApplyPendingChangesImmediately();
		}
	}

	private void OnTmpPauseInput(BaseEventArgs args)
	{
		if (args is TmpPauseInputArgs tmpPauseInputArgs)
		{
			SetWorldInteractForbidModule("TmpPauseInput", tmpPauseInputArgs.pause);
		}
	}

	private void OnPlayerMountStatusChanged(EPlayerEvent id, VarList args)
	{
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		ClearInteractData();
		ApplyToPageInteractive(bForceRefreshUI: true);
	}

	private bool ApplyToPageInteractive(bool bForceRefreshUI)
	{
		bool flag = CheckAndApplyModifyData();
		if (bForceRefreshUI | flag)
		{
			ApplyToPageInteractiveImpl();
			return true;
		}
		return false;
	}

	private void ApplyToPageInteractiveImpl()
	{
		List<WorldInteractData> currentShowButtonDatas = CurrentShowButtonDatas;
		if (UIManager.GetPage("interactive") is PageInteractive pageInteractive)
		{
			pageInteractive.SetWorldInteractUI(currentShowButtonDatas);
		}
		else if (currentShowButtonDatas != null && currentShowButtonDatas.Count > 0)
		{
			UIManager.Open("interactive", null, OnPageInteractiveOpen);
		}
	}

	private void OnPageInteractiveOpen(bool bIsOpened)
	{
		if (bIsOpened && UIManager.GetPage("interactive") is PageInteractive pageInteractive)
		{
			pageInteractive.SetWorldInteractUI(CurrentShowButtonDatas);
		}
	}
}
