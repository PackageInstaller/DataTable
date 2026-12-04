using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UILandmarkPopup : UIBaseWindow
{
	protected class UIB_UILandMarkPopup
	{
		public ExText textName { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILandmarkPopup",
		layer = EUILayer.Normal
	};

	private uint _delayCloseTimer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILandMarkPopup ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILandMarkPopup();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		int cid = (data as UD_LandmarkPopup).cid;
		CfgLandmark cfgLandmark = TableCenter.landmark.Get(cid);
		ui.textName.text = cfgLandmark.Name;
		CloseLayer().Forget();
	}

	protected override void OnHide()
	{
		ClearCloseTimer();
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

	private void ClearCloseTimer()
	{
		if (_delayCloseTimer != 0)
		{
			_delayCloseTimer.StopTimer();
			_delayCloseTimer = 0u;
		}
	}

	private async UniTaskVoid CloseLayer()
	{
		try
		{
			_delayCloseTimer = ManagerCenter.Timer.StartOneTimer(3f);
			await _delayCloseTimer.AwaitTimer();
			_delayCloseTimer = 0u;
			Close();
		}
		catch (OperationCanceledException)
		{
		}
	}
}
