using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIKeyItemObtainedNotice : UIInteractTaskWindow<int>
{
	protected class UIB_UIKeyItemObtainedNotice
	{
		public ExImage icon { get; protected set; }

		public ExText textName { get; protected set; }

		public ExText textDesc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value3);
			textDesc = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIKeyItemObtainedNotice",
		layer = EUILayer.Normal
	};

	private uint _timer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIKeyItemObtainedNotice ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIKeyItemObtainedNotice();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_UIKeyItemObtainedNotice uD_UIKeyItemObtainedNotice = data as UD_UIKeyItemObtainedNotice;
		Refresh(uD_UIKeyItemObtainedNotice.itemCid, uD_UIKeyItemObtainedNotice.count);
		StartCloseCountdown().Forget();
	}

	protected override void OnHide()
	{
		if (_timer != 0)
		{
			_timer.StopTimer();
			_timer = 0u;
		}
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

	private void Refresh(int itemCid, int count)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		SetImageSprite(ui.icon, cfgItem.Icon_fullPath);
		ui.textName.text = cfgItem.Name;
		ui.textDesc.text = cfgItem.Describe;
	}

	private async UniTaskVoid StartCloseCountdown()
	{
		try
		{
			_timer = ManagerCenter.Timer.StartOneTimer(2f);
			await _timer.AwaitTimer();
			_timer = 0u;
			CallTaskComplete(isOK: true, 0);
		}
		catch (OperationCanceledException)
		{
		}
	}
}
