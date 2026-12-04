using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIStoryOpening : UIEntityWindow
{
	protected class UIB_UIStoryOpening
	{
		public GameObject main { get; protected set; }

		public GameObject branch { get; protected set; }

		public ExButton button_Close { get; protected set; }

		public ExText text_Main { get; protected set; }

		public ExText text_Branch { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("main", out var value);
			main = value;
			__binding.TryGetVariableValue<GameObject>("branch", out var value2);
			branch = value2;
			__binding.TryGetVariableValue<ExButton>("button_Close", out var value3);
			button_Close = value3;
			__binding.TryGetVariableValue<ExText>("text_Main", out var value4);
			text_Main = value4;
			__binding.TryGetVariableValue<ExText>("text_Branch", out var value5);
			text_Branch = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIStoryOpening",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private uint _timer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIStoryOpening ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIStoryOpening();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_StoryOpening uD_StoryOpening)
		{
			CfgStoryDialog cfgStoryDialog = TableCenter.storyDialog.Get(uD_StoryOpening.storyCid);
			ui.main.SetActive(cfgStoryDialog.Type == 1);
			ui.branch.SetActive(cfgStoryDialog.Type == 2);
			ui.text_Main.text = cfgStoryDialog.Name;
			ui.text_Branch.text = cfgStoryDialog.Name;
		}
	}

	protected override void OnHide()
	{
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
	}

	protected override void OnDispose()
	{
	}

	public UniTask ToUniTask()
	{
		if (_timer != 0)
		{
			Singleton<TimerManager>.Instance.StopTimer(_timer);
			_timer = 0u;
		}
		_timer = Singleton<TimerManager>.Instance.StartOneTimer(3f);
		return _timer.AwaitTimer();
	}
}
