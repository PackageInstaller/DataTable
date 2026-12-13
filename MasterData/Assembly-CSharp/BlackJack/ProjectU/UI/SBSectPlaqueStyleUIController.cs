using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectPlaqueStyleUIController : UIControllerBase
{
	public Action<int> EventOnChangeHall;

	public Action<int> EventOnChangePlaque;

	private List<int> m_hallIds = new List<int>();

	private List<int> m_plaqueIds = new List<int>();

	private int m_curViewType = -1;

	private int m_lastSelectHall;

	private int m_lastSelectPlaque;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./MiddlePanel/leftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./MiddlePanel/leftGroup/SectsItems/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_hallScrollView;

	[AutoBind("./MiddlePanel/leftGroup/SectsItems/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_hallPool;

	[AutoBind("./MiddlePanel/leftGroup/FirstItems/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_plaqueScrollView;

	[AutoBind("./MiddlePanel/leftGroup/FirstItems/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_plaquePool;

	[AutoBind("./MiddlePanel/RightGroup/SelectText/Selectgroup/Group/Sectsitems", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hallBtn;

	[AutoBind("./MiddlePanel/RightGroup/SelectText/Selectgroup/Group/Group01/Empty", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_plaqueBtn;

	[AutoBind("./MiddlePanel/RightGroup/SelectText/Selectgroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./MiddlePanel/RightGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useBtn;

	[AutoBind("./MiddlePanel/RightGroup/BJgruop/DummyBulding", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hallDummy;

	[AutoBind("./MiddlePanel/RightGroup/BJgruop/DummyPlaque", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_plaqueDummy;

	[AutoBind("./MiddlePanel/RightGroup/Condition/TextGroup/Scroll View/Viewport/Content/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockTxt;

	[AutoBind("./MiddlePanel/TimeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_timeTrans;

	[AutoBind("./MiddlePanel/TimeGroup/Time/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitTimeTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_hallBtn.OnClick.AddListener(OnHallClick);
		m_plaqueBtn.OnClick.AddListener(OnPlaqueClick);
		m_useBtn.OnClick.AddListener(OnUseBtnClick);
		m_hallPool.CreatePools();
		m_plaquePool.CreatePools();
		m_hallPool.EventOnPoolObjectCreated += OnHallPoolObjectCreated;
		m_plaquePool.EventOnPoolObjectCreated += OnPlaquePoolObjectCreated;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void PlayEffectWithoutLockUI(bool _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Show" : "Close");
	}

	public void UpdatePanelInfo(bool _1)
	{
		if (_1)
		{
			UpdateData();
			m_hallScrollView.totalCount = m_hallIds.Count;
			m_plaqueScrollView.totalCount = m_plaqueIds.Count;
			ChangeViewTo(0, _1: true);
		}
		else
		{
			ChangeViewTo(m_curViewType);
		}
	}

	private void OnHallPoolObjectCreated(string _1, GameObject _1)
	{
		SBSectPlaqueStyleHallItemUIController sBSectPlaqueStyleHallItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectPlaqueStyleHallItemUIController>(_1);
		sBSectPlaqueStyleHallItemUIController.Init(sBSectPlaqueStyleHallItemUIController);
		sBSectPlaqueStyleHallItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectPlaqueStyleHallItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnHallUIItemNeedFill));
		sBSectPlaqueStyleHallItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(sBSectPlaqueStyleHallItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnHallUIItemClick));
	}

	private void OnHallUIItemNeedFill(UIControllerBase _1)
	{
		SBSectPlaqueStyleHallItemUIController sBSectPlaqueStyleHallItemUIController = _1 as SBSectPlaqueStyleHallItemUIController;
		sBSectPlaqueStyleHallItemUIController.UpdateView(m_hallIds.get_Item(sBSectPlaqueStyleHallItemUIController.ItemIndex));
	}

	private void OnHallUIItemClick(UIControllerBase _1)
	{
		SBSectPlaqueStyleHallItemUIController sBSectPlaqueStyleHallItemUIController = _1 as SBSectPlaqueStyleHallItemUIController;
		ChangeSelectView(0, sBSectPlaqueStyleHallItemUIController.m_hallId);
	}

	private void OnPlaquePoolObjectCreated(string _1, GameObject _1)
	{
		SBSectPlaqueStylePlaqueItemUIController sBSectPlaqueStylePlaqueItemUIController = GameObjectUtility.AddControllerToGameObject<SBSectPlaqueStylePlaqueItemUIController>(_1);
		sBSectPlaqueStylePlaqueItemUIController.Init(sBSectPlaqueStylePlaqueItemUIController);
		sBSectPlaqueStylePlaqueItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(sBSectPlaqueStylePlaqueItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnPlaqueUIItemNeedFill));
		sBSectPlaqueStylePlaqueItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(sBSectPlaqueStylePlaqueItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnPlaqueUIItemClick));
	}

	private void OnPlaqueUIItemNeedFill(UIControllerBase _1)
	{
		SBSectPlaqueStylePlaqueItemUIController sBSectPlaqueStylePlaqueItemUIController = _1 as SBSectPlaqueStylePlaqueItemUIController;
		sBSectPlaqueStylePlaqueItemUIController.UpdateView(m_plaqueIds.get_Item(sBSectPlaqueStylePlaqueItemUIController.ItemIndex));
	}

	private void OnPlaqueUIItemClick(UIControllerBase _1)
	{
		SBSectPlaqueStylePlaqueItemUIController sBSectPlaqueStylePlaqueItemUIController = _1 as SBSectPlaqueStylePlaqueItemUIController;
		ChangeSelectView(1, sBSectPlaqueStylePlaqueItemUIController.m_plaqueId);
	}

	private void ChangeViewTo(int _1, bool _1 = false)
	{
		m_curViewType = _1;
		m_switchCtrl.SetToUIStateExtra((_1 == 0) ? "Sects" : "Brand", _1: false, _1);
		if (_1 == 0)
		{
			float verticalNormalizedPosition = m_hallScrollView.verticalNormalizedPosition;
			m_hallScrollView.RefillCells((!_1) ? m_hallScrollView.StartItemIndex : 0, _1);
			if (!_1)
			{
				m_hallScrollView.verticalNormalizedPosition = verticalNormalizedPosition;
			}
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
			{
				ChangeSelectView(0, projectUPlayerContext.GamePlayer._0024jyD());
			}
		}
		else
		{
			float verticalNormalizedPosition2 = m_plaqueScrollView.verticalNormalizedPosition;
			m_plaqueScrollView.RefillCells((!_1) ? m_plaqueScrollView.StartItemIndex : 0, _1);
			if (!_1)
			{
				m_plaqueScrollView.verticalNormalizedPosition = verticalNormalizedPosition2;
			}
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext2)
			{
				ChangeSelectView(1, projectUPlayerContext2.GamePlayer._0024kyD());
			}
		}
	}

	private void ChangeSelectView(int _1, int _1)
	{
		if (_1 == 0)
		{
			m_hallDummy.SetActiveSafely(_1: true);
			m_plaqueDummy.SetActiveSafely(_1: false);
			if (m_lastSelectHall == _1)
			{
				return;
			}
			SBSectHomeUIUtil.UpdateHallLocalData(_1);
			SBSectHomeUIUtil.UpdateHallRedMark();
			m_lastSelectHall = _1;
			for (int i = 0; i < m_hallScrollView.content.childCount; i++)
			{
				SBSectPlaqueStyleHallItemUIController component = m_hallScrollView.content.GetChild(i).GetComponent<SBSectPlaqueStyleHallItemUIController>();
				if (null != component && component.gameObject.activeSelf)
				{
					component.UpdateSelect(_1);
				}
			}
			m_timeTrans.SetActiveSafely(_1: false);
			SBSectHomeUIUtil.AttachHallPrefab(m_hallDummy, _1);
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(_1);
			m_unlockTxt.text = ((configDataSelfBuildSectHomeStyleInfo != null) ? ConfigDataUtils._0024kGb(configDataSelfBuildSectHomeStyleInfo.UnlockDescStrKey) : null);
			if (configDataSelfBuildSectHomeStyleInfo != null && configDataSelfBuildSectHomeStyleInfo.IsTimeLimited())
			{
				m_timeTrans.SetActiveSafely(_1: true);
				DateTime limitStartTime = configDataSelfBuildSectHomeStyleInfo.LimitStartTime;
				DateTime limitEndTime = configDataSelfBuildSectHomeStyleInfo.LimitEndTime;
				string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day);
				string text2 = string.Format(text + " {2:D2}:{3:D2}", limitStartTime.Month, limitStartTime.Day, limitStartTime.TimeOfDay.Hours, limitStartTime.TimeOfDay.Minutes);
				string text3 = string.Format(text + " {2:D2}:{3:D2}", limitEndTime.Month, limitEndTime.Day, limitEndTime.TimeOfDay.Hours, limitEndTime.TimeOfDay.Minutes);
				m_limitTimeTxt.text = text2 + "-" + text3;
			}
			return;
		}
		m_timeTrans.SetActiveSafely(_1: false);
		m_hallDummy.SetActiveSafely(_1: false);
		m_plaqueDummy.SetActiveSafely(_1: true);
		if (m_lastSelectPlaque == _1)
		{
			return;
		}
		SBSectHomeUIUtil.UpdatePlaqueLocalData(_1);
		SBSectHomeUIUtil.UpdatePlaqueRedMark();
		m_lastSelectPlaque = _1;
		for (int j = 0; j < m_plaqueScrollView.content.childCount; j++)
		{
			SBSectPlaqueStylePlaqueItemUIController component2 = m_plaqueScrollView.content.GetChild(j).GetComponent<SBSectPlaqueStylePlaqueItemUIController>();
			if (null != component2 && component2.gameObject.activeSelf)
			{
				component2.UpdateSelect(_1);
			}
		}
		GameObjectUtility.DestroyChildren(m_plaqueDummy.gameObject);
		m_plaqueDummy.DetachChildren();
		SBSectHomeUIUtil.AttachPlaquePrefab(m_plaqueDummy, _1);
		ConfigDataSelfBuildSectPlaqueStyleInfo configDataSelfBuildSectPlaqueStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectPlaqueStyleInfo(_1);
		m_unlockTxt.text = ((configDataSelfBuildSectPlaqueStyleInfo != null) ? ConfigDataUtils._0024kGb(configDataSelfBuildSectPlaqueStyleInfo.UnlockDescStrKey) : null);
	}

	private void OnHallClick()
	{
		if (m_curViewType != 0)
		{
			ChangeViewTo(0);
		}
	}

	private void OnPlaqueClick()
	{
		if (m_curViewType != 1)
		{
			ChangeViewTo(1);
		}
	}

	private void OnUseBtnClick()
	{
		if (m_hallDummy.gameObject.activeInHierarchy)
		{
			if (EventOnChangeHall != null)
			{
				EventOnChangeHall(m_lastSelectHall);
			}
		}
		else if (EventOnChangePlaque != null)
		{
			EventOnChangePlaque(m_lastSelectPlaque);
		}
	}

	private void UpdateData()
	{
		m_hallIds.Clear();
		m_plaqueIds.Clear();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		m_hallIds.AddRange(projectUPlayerContext.GamePlayer._0024JyD());
		for (int num = m_hallIds.Count - 1; num >= 0; num--)
		{
			int num2 = m_hallIds.get_Item(num);
			ConfigDataSelfBuildSectHomeStyleInfo configDataSelfBuildSectHomeStyleInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectHomeStyleInfo(num2);
			if (configDataSelfBuildSectHomeStyleInfo == null)
			{
				m_hallIds.RemoveAt(num);
			}
			else if (configDataSelfBuildSectHomeStyleInfo.IsTimeLimited() && !configDataSelfBuildSectHomeStyleInfo.IsTimeValid(projectUPlayerContext.GetCurrServerTime()))
			{
				m_hallIds.RemoveAt(num);
			}
		}
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectHomeStyleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectHomeStyleInfo())
		{
			if (!m_hallIds.Contains(item.Key) && (!item.Value.IsTimeLimited() || item.Value.IsTimeValid(projectUPlayerContext.GetCurrServerTime())))
			{
				m_hallIds.Add(item.Key);
			}
		}
		m_plaqueIds.AddRange(projectUPlayerContext.GamePlayer._0024KyD());
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectPlaqueStyleInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectPlaqueStyleInfo())
		{
			if (!m_plaqueIds.Contains(item2.Key))
			{
				m_plaqueIds.Add(item2.Key);
			}
		}
	}
}
