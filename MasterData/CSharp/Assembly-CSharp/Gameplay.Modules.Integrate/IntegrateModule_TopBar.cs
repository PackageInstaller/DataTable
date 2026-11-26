using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua;

namespace Gameplay.Modules.Integrate;

public class IntegrateModule_TopBar : BaseIntegrateModule
{
	private const string TopBarResPath = "UI/CommonPrefabs/commonTopBar.prefab";

	private const string TopBarNodePath = "UI/CommonPrefabs/commonTopBarNode.prefab";

	private const float CloseTime = 0.12f;

	private const string CloseTimerKey = "CloseTimer";

	private Transform _rootTrans;

	private GameObject _topBarGo;

	private Transform _topBarTrans;

	private LSortingOrderFromCanvas _topBarSortingOrderFromCanvas;

	private HashSet<string> _cachePageList;

	private ModuleCommonTopBar _topBarModule;

	private string _curPageName;

	private bool _isShow;

	private int _closeTimerId = -1;

	private TopBarData _topBarData;

	private const float defaultTopRightXAnchoredPos = 0f;

	private Dictionary<Type, string> m_customItemType = new Dictionary<Type, string>
	{
		{
			typeof(ModuleDoubleRewardTipItem),
			"UI/Pages/DungeonMaterial/moduleDungeonMaterialDoubleTip.prefab"
		},
		{
			typeof(ModuleWeeklyBossCountLimit),
			"UI/Pages/DungeonEntrust/WeeklyBoss/moduleCountLimit.prefab"
		},
		{
			typeof(ModuleGameActRedungeonExtraReward),
			"UI/Pages/GameAct/Redungeon/moduleExtraDropTipItemTop.prefab"
		}
	};

	protected override string MODULE_NAME => "TopBar";

	protected override void OnInitialize()
	{
		_curPageName = null;
		GameObject gameObject = PrefabManager.Instance.Instantiate("UI/CommonPrefabs/commonTopBarNode.prefab", UIManager.root);
		gameObject.name = "[CommonTopBarNode]";
		_rootTrans = gameObject.transform;
		_topBarGo = PrefabManager.Instance.Instantiate("UI/CommonPrefabs/commonTopBar.prefab", _rootTrans);
		_topBarGo.name = "commonTopBar";
		_topBarTrans = _topBarGo.transform;
		_topBarSortingOrderFromCanvas = _topBarGo.GetComponent<LSortingOrderFromCanvas>();
		_topBarSortingOrderFromCanvas.additionalOrderOffset = 9;
		_topBarData = new TopBarData();
		_topBarModule = new ModuleCommonTopBar();
		_topBarModule.CustomBind(_topBarGo, _topBarData);
	}

	protected override void OnDispose()
	{
		DisposeTimer();
		if (_topBarModule != null)
		{
			_topBarModule.CustomUnbind();
			_topBarModule = null;
		}
		if (_rootTrans != null && _rootTrans.gameObject != null)
		{
			UnityEngine.Object.Destroy(_rootTrans.gameObject);
		}
		_topBarData = null;
		_topBarGo = null;
		_cachePageList?.Clear();
	}

	protected override void OnRegisterEvents()
	{
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpened);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShow);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClosed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
	}

	protected override void OnUnregisterEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpened);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShow);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClosed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
	}

	private string GetCurrentPageName()
	{
		return UIManager.GetTopPage(EUIGroup.Stack)?.name;
	}

	private string GetNextTopPageName()
	{
		if (_cachePageList == null || _cachePageList.Count == 0)
		{
			return null;
		}
		return UIManager.Find(EUIGroup.Stack, (Page page) => page != null && page.isShowed && _cachePageList.Contains(page.name))?.name;
	}

	private void PlayOpen(string pageName)
	{
		Page page;
		if (_topBarSortingOrderFromCanvas.parentCanvas == null)
		{
			page = UIManager.GetPage(pageName);
			if (page == null || page.gameObject == null || page.gameObject.IsNull())
			{
				return;
			}
			_topBarSortingOrderFromCanvas.parentCanvas = page.canvas;
		}
		if (_curPageName == pageName)
		{
			return;
		}
		if (!RefreshTopBarConfigData(pageName))
		{
			string nextTopPageName = GetNextTopPageName();
			if (string.IsNullOrEmpty(nextTopPageName) || nextTopPageName == _curPageName || !RefreshTopBarConfigData(nextTopPageName))
			{
				return;
			}
			pageName = nextTopPageName;
		}
		page = UIManager.GetPage(pageName);
		if (page == null || page.gameObject == null || page.gameObject.IsNull())
		{
			return;
		}
		_curPageName = pageName;
		_topBarModule.RefreshView();
		SetTopRightXAnchoredPos(0f);
		_isShow = true;
		int layer = page.gameObject.layer;
		int layer2 = _topBarTrans.gameObject.layer;
		bool flag = layer != layer2;
		_topBarTrans.SetParent(page.topBarRoot);
		_topBarTrans.localScale = Vector3.one;
		_topBarTrans.localRotation = Quaternion.identity;
		_topBarSortingOrderFromCanvas.parentCanvas = page.canvas;
		if (flag)
		{
			LSortingOrderFromCanvas component = _topBarTrans.gameObject.GetComponent<LSortingOrderFromCanvas>();
			if (component != null)
			{
				((IManualUpdate)component).CheckDirty();
			}
		}
		if (_topBarModule != null)
		{
			_topBarModule.PlayOpen();
		}
		if (page is ITopBarRefreshable topBarRefreshable)
		{
			topBarRefreshable.OnRefreshTopBar();
		}
		if (page is LuaPage { scriptObject: not null } luaPage && luaPage.scriptObject.ContainsKey("refreshTopBar"))
		{
			luaPage.scriptObject.DoAction("refreshTopBar");
		}
		if (_cachePageList == null)
		{
			_cachePageList = new HashSet<string>();
		}
		_cachePageList.Add(_curPageName);
		UIManager.RefreshLSortingOrder();
	}

	private void OnPagePreOpened(EUIStatus id, VarList args)
	{
		if (args != null)
		{
			string text = args.GetString(0);
			if (!string.IsNullOrEmpty(text))
			{
				_isShow = false;
				PlayOpen(text);
			}
		}
	}

	private void OnPageShow(EUIStatus id, VarList args)
	{
		if (args == null)
		{
			return;
		}
		string currentPageName = GetCurrentPageName();
		if (!_isShow || !(_curPageName == currentPageName))
		{
			_isShow = true;
			if (!string.IsNullOrEmpty(currentPageName))
			{
				PlayOpen(currentPageName);
			}
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		if (_isShow)
		{
			_isShow = false;
		}
	}

	private void OnPageClosed(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (_curPageName == text)
		{
			_curPageName = null;
			_topBarTrans.SetParent(_rootTrans);
			_topBarModule?.PlayClose();
			_cachePageList?.Remove(text);
		}
		PageCloseHandle(text);
	}

	private void PageCloseHandle(string triggerPage)
	{
		string nextTopPageName = GetNextTopPageName();
		if (!string.IsNullOrEmpty(nextTopPageName) && !(triggerPage == nextTopPageName))
		{
			PlayOpen(nextTopPageName);
		}
	}

	private void DisposeTimer()
	{
		if (_closeTimerId != -1)
		{
			TimerMgr.instance.Stop(_closeTimerId, executeImmediately: true);
			_closeTimerId = -1;
		}
	}

	private bool RefreshTopBarConfigData(string pageName)
	{
		if (pageName == "pageShop" || pageName == "pageEntrustShop")
		{
			_topBarData.OnReset();
			Page page = UIManager.GetPage(pageName);
			if (page == null)
			{
				return false;
			}
			if (!(page is LuaPage { scriptObject: not null } luaPage) || !luaPage.scriptObject.ContainsKey("getCurShopId"))
			{
				return false;
			}
			TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(luaPage.scriptObject.DoFunc<int>("getCurShopId"));
			if (TDUiTopBarTable.TryGetDataByPageName(pageName, out var cfgData))
			{
				_topBarData.OnReset();
				_topBarData.Init(cfgData);
				_topBarData.Resource = data.resourceBar;
				return true;
			}
			_topBarData.CloseBtnShow = false;
			_topBarData.PageName = pageName;
			_topBarData.Resource = data.resourceBar;
			return true;
		}
		if (TDUiTopBarTable.TryGetDataByPageName(pageName, out var cfgData2))
		{
			Page page2 = UIManager.GetPage(pageName);
			if (page2 != null && !(page2.gameObject == null) && !page2.gameObject.IsNull())
			{
				_topBarData.OnReset();
				_topBarData.Init(cfgData2);
			}
			return true;
		}
		return false;
	}

	public TopBarData GetTopBarConfigData(string pageName)
	{
		TopBarData topBarData = new TopBarData();
		if (pageName == "pageShop" || pageName == "pageEntrustShop")
		{
			topBarData.OnReset();
			Page page = UIManager.GetPage(pageName);
			if (page == null)
			{
				return null;
			}
			if (!(page is LuaPage { scriptObject: not null } luaPage) || !luaPage.scriptObject.ContainsKey("getCurShopId"))
			{
				return null;
			}
			TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(luaPage.scriptObject.DoFunc<int>("getCurShopId"));
			if (TDUiTopBarTable.TryGetDataByPageName(pageName, out var cfgData))
			{
				topBarData.OnReset();
				topBarData.Init(cfgData);
				topBarData.Resource = data.resourceBar;
				return topBarData;
			}
			topBarData.CloseBtnShow = false;
			topBarData.PageName = pageName;
			topBarData.Resource = data.resourceBar;
			return topBarData;
		}
		if (TDUiTopBarTable.TryGetDataByPageName(pageName, out var cfgData2))
		{
			topBarData.OnReset();
			topBarData.Init(cfgData2);
			return topBarData;
		}
		return null;
	}

	public float GetCloseAnimationTime()
	{
		return 0.12f;
	}

	public void SetTopBar(TopBarData data)
	{
		if (data != null)
		{
			_topBarData.PupData(data);
		}
	}

	public void SetResourcesBySystemId(int systemId)
	{
	}

	public void SetResourcesByResList(List<int> resList)
	{
		_topBarModule?.SetResources(resList);
	}

	public T RegisterCustomModule<T>(ModuleCommonTopBar.ModuleInsertPosition position = ModuleCommonTopBar.ModuleInsertPosition.Last) where T : UIEntity
	{
		if (_topBarModule == null)
		{
			return null;
		}
		if (!m_customItemType.TryGetValue(typeof(T), out var value))
		{
			MJLog.LogError("IntegrateModule_TopBar：can not find register type in m_customItemType", ELogModule.CommonTopBar);
			return null;
		}
		return _topBarModule.AddModuleMultiToBar<T>(value, position);
	}

	public void UnRegisterCustomModule<T>(GameObject go) where T : UIEntity
	{
		if (_topBarModule != null)
		{
			_topBarModule.RemoveModuleMultiToBar<T>(go);
		}
	}

	public void Lua_SetResourcesByResList(LuaTable table)
	{
		List<int> resList = new List<int>();
		table?.ForEach((int index, int resId) =>
		{
			resList.Add(resId);
		});
		SetResourcesByResList(resList);
	}

	public void SetResourceVisible(bool isShow)
	{
		_topBarModule?.SetResourceVisible(isShow);
	}

	public void SetTopBarBackName(string txtName)
	{
		_topBarModule?.SetBackName(txtName);
	}

	public void SetTopBarThemeStyle(int themeStyle)
	{
		_topBarModule?.SetThemeStyle(themeStyle);
	}

	public void ResetTopBarThemeStyle()
	{
		_topBarModule?.SetThemeColor(_topBarData?.PageName);
	}

	public void SetTopBarIcon(string iconPath)
	{
		_topBarModule?.SetIcon(iconPath);
	}

	public void SetTopBarCloseBtnVisible(bool isShow)
	{
		_topBarModule?.SetCloseBtnVisible(isShow);
	}

	public void SetTopBarMainBtnVisible(bool isShow)
	{
		_topBarModule?.SetMainBtnVisible(isShow);
	}

	public void SetTopBarMainBtnHidden(string source, bool hidden)
	{
		_topBarModule?.SetMainBtnHidden(source, hidden);
	}

	public void SetTopBarCloseBtnHidden(string source, bool hidden)
	{
		_topBarModule?.SetCloseBtnHidden(source, hidden);
	}

	public void SetTopBarReturnBtnInteractable(bool isInteractable)
	{
		_topBarModule?.SetReturnBtnInteractable(isInteractable);
	}

	public void SetTopBarHelpBtnVisible(bool isShow)
	{
		_topBarModule?.SetHelpBtnVisible(isShow);
	}

	public void SetTopBarCloseFunc(Action closeFunc)
	{
		_topBarModule?.SetCloseFunc(closeFunc);
	}

	public void SetTopBarHelpBtnFunc(Action helpBtnFunc)
	{
		_topBarModule?.SetHelpBtnFunc(helpBtnFunc);
	}

	public void SetTopBarMainBtnFunc(Action mainBtnFunc)
	{
		_topBarModule?.SetMainBtnFunc(mainBtnFunc);
	}

	public void SetTopBarVisible(bool isShow)
	{
		_topBarModule?.SetVisible(isShow);
	}

	public void SetLeftBgVisible(bool isShow)
	{
		_topBarModule?.SetLeftBgVisible(isShow);
	}

	public void PlayTopbarAnimation(string anim)
	{
		_topBarModule.PlayTopbarAnimation(anim);
	}

	public void SetIgnoreParentLayer(bool bIgnore)
	{
		_topBarModule?.SetIgnoreParentLayer(bIgnore);
	}

	public void SetTopBarLayer(string layerName)
	{
		_topBarModule?.SetLayer(layerName);
	}

	public void SetTopBarCanvasSortOrder(int sortOrder)
	{
		_topBarModule?.SetCanvasSortOrder(sortOrder);
	}

	public void SetTopBarCanvasSortOrderOffset(int offset)
	{
		_topBarModule?.SetSortingOrderOffset(offset);
	}

	public void ResetBarPos()
	{
		_topBarModule?.ResetModulePos();
	}

	public void UpdateTopbarClickable(bool enableClick)
	{
		_topBarModule?.UpdateTopbarClickable(enableClick);
	}

	public void SetInteractable(bool enableClick)
	{
		_topBarModule?.SetInteractable(enableClick);
	}

	public void SetResourceNumString(bool isNumString)
	{
		_topBarModule?.SetResourceNumString(isNumString);
	}

	public void SetTopRightXAnchoredPos(float xPos)
	{
		_topBarModule?.SetTopRightXAnchoredPos(xPos);
	}

	public Page GetParentPage()
	{
		return UIManager.GetPage(_curPageName);
	}

	public void SetResListNavigationShortcutIconVisibility(bool visible)
	{
		_topBarModule?.SetResListNavigationShortcutIconVisibility(visible);
	}

	public void SetResListNavigationActivity(bool active)
	{
		_topBarModule?.SetResListNavigationActivity(active);
	}

	public TopBarData getTopBarConfigData(string pageName)
	{
		return GetTopBarConfigData(pageName);
	}

	public float getCloseAnimationTime()
	{
		return GetCloseAnimationTime();
	}

	public void setTopBar(TopBarData data)
	{
		SetTopBar(data);
	}

	public void setResourcesByResList(List<int> resList)
	{
		SetResourcesByResList(resList);
	}

	public void setResourceVisible(bool isShow)
	{
		SetResourceVisible(isShow);
	}

	public void setTopBarBackName(string txtName)
	{
		SetTopBarBackName(txtName);
	}

	public void setTopBarThemeStyle(int themeStyle)
	{
		SetTopBarThemeStyle(themeStyle);
	}

	public void resetTopBarThemeStyle()
	{
		ResetTopBarThemeStyle();
	}

	public void setTopBarReturnBtnVisible(bool isShow)
	{
		SetTopBarCloseBtnVisible(isShow);
	}

	public void setTopBarMainBtnVisible(bool isShow)
	{
		SetTopBarMainBtnVisible(isShow);
	}

	public void setTopBarMainBtnHidden(string source, bool hidden)
	{
		SetTopBarMainBtnHidden(source, hidden);
	}

	public void setTopBarCloseBtnHidden(string source, bool hidden)
	{
		SetTopBarCloseBtnHidden(source, hidden);
	}

	public void setTopBarHelpBtnVisible(bool isShow)
	{
		SetTopBarHelpBtnVisible(isShow);
	}

	public void setTopBarCloseFunc(Action closeFunc)
	{
		SetTopBarCloseFunc(closeFunc);
	}

	public void setTopBarHelpBtnFunc(Action helpBtnFunc)
	{
		SetTopBarHelpBtnFunc(helpBtnFunc);
	}

	public void setTopBarMainBtnFunc(Action mainBtnFunc)
	{
		SetTopBarMainBtnFunc(mainBtnFunc);
	}

	public void setTopBarVisible(bool isShow)
	{
		SetTopBarVisible(isShow);
	}

	public void setTopBarCanvasSortOrder(int sortOrder)
	{
		SetTopBarCanvasSortOrder(sortOrder);
	}

	public void resetBarPos()
	{
		ResetBarPos();
	}
}
