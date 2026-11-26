using System.Collections.Generic;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.WorldElapse;
using Gameplay.Modules.BigWorld;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Azur.Gameplay.UI;

public class UIListenerMiddleware : IMiddleware
{
	private HashSet<string> _lockCameraHashSet = new HashSet<string>();

	private readonly Dictionary<Page, MouseControlToken> m_dicPageMouseRequests = new Dictionary<Page, MouseControlToken>();

	private readonly Dictionary<string, MouseControlToken> m_dicNamedMouseRequests = new Dictionary<string, MouseControlToken>();

	private HashSet<string> _lockTimeHashSet = new HashSet<string>();

	private HashSet<string> _lockInputHashSet = new HashSet<string>();

	private HashSet<string> _lockHideHashSet = new HashSet<string>();

	private ShortCutInputMapUnit _curInputMap;

	private Dictionary<string, bool> _uiInputMapLock = new Dictionary<string, bool>
	{
		{ "loading", true },
		{ "pageMask", true },
		{ "pageMaskNoTimePause", true },
		{ "pageNetCommonTip", true }
	};

	private HashSet<string> _lockTimeWithoutTimeChangeHashSet = new HashSet<string>();

	private HashSet<string> _lockTimeWithoutTimeChangePageNameHashSet = new HashSet<string> { "pageMainMenu", "pageTask" };

	public void Initialize()
	{
		ReleaseMouseControls();
		ClearCameraControl();
		_lockTimeHashSet.Clear();
		_lockInputHashSet.Clear();
		_lockHideHashSet.Clear();
		_lockTimeWithoutTimeChangeHashSet.Clear();
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.Reconnecting, OnGameReconnecting);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.SimpleReconnected, OnGameReconnected);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	public void InitGamePlayEvents()
	{
		LuaShitManager.GuideManager.DoMgrAddListenerFunc<LuaTable>("GuideControlMouse", OnGuideControlMouse);
	}

	private void OnGuideControlMouse(LuaTable table)
	{
		if (IsWorldInGame() && table != null)
		{
			string key = "GuideControlMouse";
			bool isLock = false;
			if (table.ContainsKey("key"))
			{
				key = table.Get<string>("key");
			}
			if (table.ContainsKey("isShow"))
			{
				isLock = table.Get<bool>("isShow");
			}
			ControlCameraLock(key, isLock);
		}
	}

	public void OnPreTrigger(EUIStatus eve, Page p)
	{
		if (UIManager.IsPageControlExcluded(p.name))
		{
			SetPageMouseControl(p, bActive: false);
			return;
		}
		switch (eve)
		{
		case EUIStatus.Showed:
			SetPageMouseControl(p, bActive: true);
			break;
		case EUIStatus.Closed:
		case EUIStatus.Hide:
			SetPageMouseControl(p, bActive: false);
			ControlCameraLock(p.name, isLock: false);
			break;
		case EUIStatus.ReqClose:
			SetCameraLock(p.name, bLock: false);
			break;
		}
	}

	public void OnPostTrigger(EUIStatus eve, Page p)
	{
		switch (eve)
		{
		case EUIStatus.ReqOpen:
			OnPageReqOpen(p);
			break;
		case EUIStatus.PreOpen:
			OnPagePreOpen(p);
			break;
		case EUIStatus.Opened:
			OnPageOpened(p);
			break;
		case EUIStatus.Hide:
			OnPageHide(p);
			break;
		case EUIStatus.Showed:
			OnPageShowed(p);
			break;
		case EUIStatus.Closed:
			OnPageClosed(p);
			break;
		case EUIStatus.ReqClose:
			OnPageReqClose(p);
			break;
		}
	}

	private void OnPageReqOpen(Page p)
	{
		ControlStatePreOpen(p.name, p.options);
	}

	private void OnPagePreOpen(Page p)
	{
		if (IsWorldInGame())
		{
			VarList varList = VarList.Get();
			varList.AddString(p.name);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPrePageOpen, varList);
		}
	}

	private void OnPageOpened(Page p)
	{
	}

	private void OnPageShowed(Page p)
	{
		ControlStateShow(p.name, p.options);
	}

	private void OnPageHide(Page p)
	{
		ControlStateHide(p.name, p.options);
	}

	private void OnPageReqClose(Page p)
	{
		if (!string.IsNullOrEmpty(p.name))
		{
			ControlStateHide(p.name, p.options);
		}
	}

	private void OnPageClosed(Page p)
	{
		ControlStateHide(p.name, p.options);
		if (IsWorldInGame() && AzurWorld.actWaitMgr != null)
		{
			VarList varList = VarList.Get();
			varList.AddString(p.name);
			AzurWorld.actWaitMgr.Dispatch(EActWait.OnRewardOver, varList);
		}
	}

	private void ControlStatePreOpen(string pageName, UIOptions options = null)
	{
		ChangeControlState(pageName, state: true, options);
	}

	private void ControlStateShow(string pageName, UIOptions options = null)
	{
		ChangeControlState(pageName, state: true, options);
	}

	private void ControlStateHide(string pageName, UIOptions options = null)
	{
		ChangeControlState(pageName, state: false, options);
		LuaShitManager.ShortCutManager.DoAction("removeShortCut", pageName);
	}

	private void ChangeControlState(string pageName, bool state = false, UIOptions options = null)
	{
		PageConfig pageConfig = UIManager.GetPageConfig(pageName, options);
		if (state && !pageConfig.control.controlMove)
		{
			SetCameraLock(pageName, bLock: true);
		}
		if (!pageConfig.control.controlTime)
		{
			ControlTimeLock(pageName, state);
		}
		if (pageConfig.control.controlHide)
		{
			ControlHideLock(pageName, state);
		}
		if (_uiInputMapLock.ContainsKey(pageName))
		{
			ControlInputMapLock(pageName, state);
		}
		else if (pageConfig.group == EUIGroup.Stack)
		{
			RefreshInputMap();
		}
	}

	public bool CheckCameraLockByGuide()
	{
		return _lockCameraHashSet.Contains("guideClick");
	}

	public void ControlCameraLock(string key, bool isLock)
	{
		if (!string.IsNullOrEmpty(key))
		{
			MouseControlToken value;
			if (isLock)
			{
				m_dicNamedMouseRequests.set_Item(key, InputManager.AcquireMouseControl(MouseControlSource.Guide, key));
			}
			else if (m_dicNamedMouseRequests.TryGetValue(key, out value))
			{
				m_dicNamedMouseRequests.Remove(key);
				InputManager.ReleaseMouseControl(value);
			}
			SetCameraLock(key, isLock);
		}
	}

	private void SetCameraLock(string strKey, bool bLock)
	{
		if (bLock ? _lockCameraHashSet.Add(strKey) : _lockCameraHashSet.Remove(strKey))
		{
			SyncPlayerInputLock();
			InputManager.SetCameraFollowMouse(_lockCameraHashSet.Count == 0);
		}
	}

	internal bool CheckCameraLock(string strKey)
	{
		return _lockCameraHashSet.Contains(strKey);
	}

	internal bool CheckCameraLockExcept(string strKey)
	{
		foreach (string item in _lockCameraHashSet)
		{
			if (item != strKey)
			{
				return true;
			}
		}
		return false;
	}

	internal void ClearCameraControl()
	{
		if (_lockCameraHashSet.Count != 0)
		{
			_lockCameraHashSet.Clear();
			SyncPlayerInputLock();
			InputManager.SetCameraFollowMouse(isFollow: true);
		}
	}

	internal void SetPageMouseControl(Page page, bool bActive)
	{
		SetPageMouseControl(page, bActive, !UIManager.GetPageConfig(page.name, page.options).control.controlMove);
	}

	internal void SetPageMouseControl(Page page, bool bActive, bool bRequestMouse)
	{
		MouseControlToken value;
		if ((bActive & bRequestMouse) && !UIManager.IsPageControlExcluded(page.name))
		{
			m_dicPageMouseRequests.set_Item(page, InputManager.AcquireMouseControl(MouseControlSource.UI, page, page.bShowMouse));
		}
		else if (m_dicPageMouseRequests.TryGetValue(page, out value))
		{
			m_dicPageMouseRequests.Remove(page);
			InputManager.ReleaseMouseControl(value);
		}
	}

	internal void SyncPlayerInputLock()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer != null && mainPlayer.IsValid())
		{
			mainPlayer.GetEntity<PlayerEntity>()?.data.SetPlayerMouseLock(_lockCameraHashSet.Count != 0 || MouseLockInputAction.bHasInputLock);
		}
	}

	internal void RefreshPageMouseControl(Page page)
	{
		if (m_dicPageMouseRequests.ContainsKey(page))
		{
			SetPageMouseControl(page, bActive: true);
		}
	}

	internal MouseControlToken GetPageMouseControlToken(Page page)
	{
		m_dicPageMouseRequests.TryGetValue(page, out var value);
		return value;
	}

	internal void ReleasePageMouseControl(Page page, MouseControlToken token)
	{
		if (token != null && m_dicPageMouseRequests.TryGetValue(page, out var value) && value == token)
		{
			SetPageMouseControl(page, bActive: false);
		}
	}

	internal void ReleaseMouseControls()
	{
		foreach (MouseControlToken value in m_dicPageMouseRequests.Values)
		{
			InputManager.ReleaseMouseControl(value);
		}
		foreach (MouseControlToken value2 in m_dicNamedMouseRequests.Values)
		{
			InputManager.ReleaseMouseControl(value2);
		}
		m_dicPageMouseRequests.Clear();
		m_dicNamedMouseRequests.Clear();
	}

	public void ControlTimeLock(string key, bool isLock)
	{
		bool flag = false;
		if (_lockTimeWithoutTimeChangePageNameHashSet.Contains(key))
		{
			flag = (isLock ? _lockTimeWithoutTimeChangeHashSet.Add(key) : _lockTimeWithoutTimeChangeHashSet.Remove(key));
			if (flag && IsWorldInGame())
			{
				if (_lockTimeWithoutTimeChangeHashSet.Count > 0)
				{
					AzurWorld.WorldElapseMgr?.PauseWorld(ETimePauseTypeFlag.AllWithoutTimeChange);
				}
				else
				{
					AzurWorld.WorldElapseMgr?.ResumeWorld(ETimePauseTypeFlag.AllWithoutTimeChange);
				}
			}
		}
		else
		{
			flag = (isLock ? _lockTimeHashSet.Add(key) : _lockTimeHashSet.Remove(key));
			if (flag && IsWorldInGame())
			{
				if (_lockTimeHashSet.Count > 0)
				{
					AzurWorld.Instance.PauseWorld();
				}
				else
				{
					AzurWorld.Instance.ResumeWorld();
				}
			}
		}
		if (flag)
		{
			if (_lockTimeWithoutTimeChangeHashSet.Count > 0 || _lockTimeHashSet.Count > 0)
			{
				LuaShitManager.L_GameTimer.DoAction("pause", LuaCallMode.Direct);
			}
			else
			{
				LuaShitManager.L_GameTimer.DoAction("resume", LuaCallMode.Direct);
			}
		}
	}

	public void ControlHideLock(string key, bool isHide)
	{
		if ((isHide ? _lockHideHashSet.Add(key) : _lockHideHashSet.Remove(key)) && IsWorldInGame())
		{
			if (_lockHideHashSet.Count > 0)
			{
				AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false, WorldConst.EAzurWorldNodeHideType.UIPageControlHide);
				AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.UIPageControlHide);
				AzurWorld.Instance.SetNodeVisible("[Node-Enemy]", visible: false, WorldConst.EAzurWorldNodeHideType.UIPageControlHide);
			}
			else
			{
				AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.UIPageControlHide);
				AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.UIPageControlHide);
				AzurWorld.Instance.SetNodeVisible("[Node-Enemy]", visible: true, WorldConst.EAzurWorldNodeHideType.UIPageControlHide);
			}
		}
	}

	public void ControlInputMapLock(string key, bool isLock)
	{
		if (isLock ? _lockInputHashSet.Add(key) : _lockInputHashSet.Remove(key))
		{
			if (_lockInputHashSet.Count > 0)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.LuaPageForbid);
				return;
			}
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.LuaPageForbid);
			RefreshInputMap();
		}
	}

	private void RefreshInputMap()
	{
		if (_lockInputHashSet.Count > 0 || !IsWorldInGame())
		{
			return;
		}
		ShortCutInputMapUnit shortCutInputMapUnit = new ShortCutInputMapUnit
		{
			mapType = EInputMapType.DefaultUIInputMap,
			enableUI = true
		};
		ShortCutInputMapUnit curInputMap = shortCutInputMapUnit;
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null)
		{
			curInputMap = UIManager.shorCutInputMap.GetInputMap(topPage.name);
			if (topPage.overrideInputMap != EInputMapType.BlanketInputMap)
			{
				curInputMap.mapType = topPage.overrideInputMap;
			}
			if (curInputMap.mapType == EInputMapType.IgnoreInputMap)
			{
				List<Page> allPages = UIManager.GetAllPages(EUIGroup.Stack);
				for (int num = allPages.Count - 2; num >= 0; num--)
				{
					Page page = allPages.get_Item(num);
					if (page != null && page.overrideInputMap != EInputMapType.IgnoreInputMap)
					{
						curInputMap = UIManager.shorCutInputMap.GetInputMap(page.name);
						if (page.overrideInputMap != EInputMapType.BlanketInputMap)
						{
							curInputMap.mapType = page.overrideInputMap;
						}
						if (curInputMap.mapType != EInputMapType.IgnoreInputMap)
						{
							break;
						}
					}
				}
			}
		}
		if (curInputMap.mapType == EInputMapType.IgnoreInputMap)
		{
			curInputMap = shortCutInputMapUnit;
		}
		_curInputMap = curInputMap;
		InputManager.SetInputmap(curInputMap.mapType, curInputMap.enableUI);
	}

	private static bool IsWorldInGame()
	{
		if (AzurWorld.WorldCreated)
		{
			return AzurWorld.Instance.inGame;
		}
		return false;
	}

	public void TempPauseInput(bool isPause)
	{
		if (isPause)
		{
			InputManager.SetInputmap(EInputMapType.BlanketInputMap);
			return;
		}
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null && topPage.overrideInputMap != EInputMapType.BlanketInputMap)
		{
			InputManager.SetInputmap(topPage.overrideInputMap, _curInputMap.enableUI);
		}
		else
		{
			InputManager.SetInputmap(_curInputMap.mapType, _curInputMap.enableUI);
		}
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		CameraManager.SetCameraForbidInput(forbid: false, CameraForbidInputReason.NetConnecting);
	}

	private void OnGameReconnecting(EGameConnectStatus id, VarList args)
	{
		CameraManager.SetCameraForbidInput(forbid: true, CameraForbidInputReason.NetConnecting);
	}
}
