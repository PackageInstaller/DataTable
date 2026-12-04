using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIActivity : UIBaseWindow
{
	protected class UIB_UIActivity
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public RectTransform panel_Activity { get; protected set; }

		public GameObject toggleTab { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value2);
			assetBar = value2;
			__binding.TryGetVariableValue<RectTransform>("panel_Activity", out var value3);
			panel_Activity = value3;
			__binding.TryGetVariableValue<GameObject>("toggleTab", out var value4);
			toggleTab = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIActivity",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_ActivityTab> tabs;

	private List<int> _openedTabs = new List<int>();

	private UIBaseNode _currentChidView;

	private int _currentOperationEventID;

	private int _childViewRequestVersion;

	private bool _isLoadingChildView;

	public override IUICreateConfig createConfig => _createConfig;

	private UD_Activity uD_Activity => _data as UD_Activity;

	protected UIB_UIActivity ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIActivity();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIActivity.assetBarItems);
		tabs = InitListScroll<UIN_ActivityTab>(ui.toggleTab, OnTabChanged);
		tabs.InitSelector(UnitSelectType.ByExToggle, OnTabSelected);
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshUI();
	}

	protected override void OnHide()
	{
		_childViewRequestVersion++;
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int>(MsgEventType.UpdateOperationsEventData, onUpdateOperationsEvent);
	}

	protected override void OnDispose()
	{
		_childViewRequestVersion++;
		_currentChidView = null;
		_openedTabs.Clear();
		_currentOperationEventID = 0;
	}

	private void onUpdateOperationsEvent(int opEventCid)
	{
		RefreshUI();
	}

	private void RefreshUI()
	{
		Singleton<OperationsEventModule>.Instance.GetAllOpenOperationsInfos(_openedTabs, OperateEventsFunctionEntry.UIActivity);
		int num = 0;
		if (_currentOperationEventID > 0)
		{
			num = _openedTabs.IndexOf(_currentOperationEventID);
		}
		else if (uD_Activity != null)
		{
			num = _openedTabs.IndexOf(uD_Activity.operationEventID);
		}
		num = ((num >= 0) ? num : 0);
		tabs.RefillCells(_openedTabs.Count, num);
		if (_openedTabs.Count == 0)
		{
			ShowChildView(0);
		}
	}

	private void OnTabChanged(UIN_ActivityTab item, int index)
	{
		item.Show(_openedTabs.get_Item(index));
	}

	private void OnTabSelected(int index, UIN_ActivityTab item, bool isOn)
	{
		if (isOn)
		{
			ShowChildView(_openedTabs.get_Item(index));
		}
	}

	private void ShowChildView(int operationEventID)
	{
		_currentOperationEventID = operationEventID;
		_childViewRequestVersion++;
		if (_currentChidView != null)
		{
			DestroyChildNode(_currentChidView);
			_currentChidView = null;
		}
		if (!_isLoadingChildView && isActive && !isDisposed && operationEventID > 0)
		{
			CreateAndShowChildView().Forget();
		}
	}

	private async UniTaskVoid CreateAndShowChildView()
	{
		_isLoadingChildView = true;
		try
		{
			while (isActive && !isDisposed && _currentOperationEventID > 0)
			{
				int requestVersion = _childViewRequestVersion;
				int operationEventID = _currentOperationEventID;
				UIBaseNode uIBaseNode = null;
				try
				{
					string operationsEventPrefabPath = Singleton<OperationsEventModule>.Instance.GetOperationsEventPrefabPath(operationEventID);
					if (string.IsNullOrEmpty(operationsEventPrefabPath))
					{
						break;
					}
					switch ((OperateEventsType)TableCenter.operateEvents.Get(operationEventID).Type)
					{
					case OperateEventsType.GachaPoolEvent:
						uIBaseNode = await InitChildNodeAsync<UIN_OpEventGachaPool>(operationsEventPrefabPath, ui.panel_Activity);
						break;
					case OperateEventsType.DailySignInEvent:
						uIBaseNode = await InitChildNodeAsync<UIN_OpEventDailySignIn>(operationsEventPrefabPath, ui.panel_Activity);
						break;
					}
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					if (requestVersion == _childViewRequestVersion)
					{
						break;
					}
					continue;
				}
				if (isDisposed)
				{
					break;
				}
				if (!isActive || requestVersion != _childViewRequestVersion)
				{
					if (uIBaseNode != null)
					{
						DestroyChildNode(uIBaseNode);
					}
					continue;
				}
				_currentChidView = uIBaseNode;
				if (uIBaseNode is UIN_OpEventGachaPool uIN_OpEventGachaPool)
				{
					uIN_OpEventGachaPool.Show(operationEventID);
				}
				else if (uIBaseNode is UIN_OpEventDailySignIn uIN_OpEventDailySignIn)
				{
					uIN_OpEventDailySignIn.Show(operationEventID);
				}
				break;
			}
		}
		finally
		{
			_isLoadingChildView = false;
		}
	}
}
