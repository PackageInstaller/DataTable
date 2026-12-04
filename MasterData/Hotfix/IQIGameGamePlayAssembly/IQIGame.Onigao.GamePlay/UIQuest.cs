using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIQuest : UIBaseWindow
{
	protected class UIB_UIQuest
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject assetBar { get; protected set; }

		public GameObject questPanel { get; protected set; }

		public GameObject dailyQuestPanel { get; protected set; }

		public ExButton button_Daily { get; protected set; }

		public ExButton button_Task { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("assetBar", out var value2);
			assetBar = value2;
			__binding.TryGetVariableValue<GameObject>("questPanel", out var value3);
			questPanel = value3;
			__binding.TryGetVariableValue<GameObject>("dailyQuestPanel", out var value4);
			dailyQuestPanel = value4;
			__binding.TryGetVariableValue<ExButton>("button_Daily", out var value5);
			button_Daily = value5;
			__binding.TryGetVariableValue<ExButton>("button_Task", out var value6);
			button_Task = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIQuest",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private int _udQuestCid;

	private QuestType _udQuestType;

	private bool _showDaily = true;

	private UIN_QuestDaily _dailyQuestPanel;

	private UIN_QuestPanel _questPanel;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIQuest ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIQuest();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_dailyQuestPanel = InitChildNode<UIN_QuestDaily>(ui.dailyQuestPanel);
		_questPanel = InitChildNode<UIN_QuestPanel>(ui.questPanel);
		InitChildNode<UIN_AssetBar>(ui.assetBar, showFollowParent: true).Show(APIUIMain2D.assetBarItems);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_Quest uD_Quest)
		{
			_udQuestCid = uD_Quest.toQuestCid;
			_udQuestType = uD_Quest.questType;
		}
		else
		{
			_udQuestCid = 0;
			_udQuestType = QuestType.None;
		}
		RefreshView();
	}

	protected override void OnHide()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Task.onClick.AddListener(OnBtnTask);
		ui.button_Daily.onClick.AddListener(OnBtnDaily);
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		_showDaily = true;
		if (_udQuestType != QuestType.None && _udQuestType != QuestType.Daily)
		{
			_showDaily = false;
		}
		if (_udQuestCid > 0)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(_udQuestCid);
			_udQuestType = cfgQuest.Type;
			if (cfgQuest.Type != QuestType.Daily)
			{
				_showDaily = false;
			}
		}
		RefreshChildView();
	}

	private void RefreshChildView()
	{
		ui.button_Daily.SetActive(!_showDaily);
		ui.button_Task.SetActive(_showDaily);
		if (_showDaily)
		{
			_dailyQuestPanel.Show();
			_questPanel.Hide();
		}
		else
		{
			_dailyQuestPanel.Hide();
			_questPanel.Show(_udQuestCid, _udQuestType);
		}
	}

	private void OnBtnDaily()
	{
		_showDaily = true;
		RefreshChildView();
	}

	private void OnBtnTask()
	{
		_showDaily = false;
		RefreshChildView();
	}
}
