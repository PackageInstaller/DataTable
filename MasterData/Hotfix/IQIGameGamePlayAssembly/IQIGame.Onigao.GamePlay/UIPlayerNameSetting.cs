using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.Client;

namespace IQIGame.Onigao.GamePlay;

public class UIPlayerNameSetting : UIInteractTaskWindow<string>
{
	protected class UIB_UIPlayerNameSetting
	{
		public ExInputField inputName { get; protected set; }

		public ExButtonBack btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExButtonBack btnClose { get; protected set; }

		public ExText text_Cost { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExInputField>("inputName", out var value);
			inputName = value;
			__binding.TryGetVariableValue<ExButtonBack>("btnCancel", out var value2);
			btnCancel = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value4);
			btnClose = value4;
			__binding.TryGetVariableValue<ExText>("text_Cost", out var value5);
			text_Cost = value5;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value6);
			image_Icon = value6;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPlayerNameSetting",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPlayerNameSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPlayerNameSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshView();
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
		ui.btnClose.AddClickEvent(Close);
		ui.btnCancel.AddClickEvent(OnClickBtnCancel);
		ui.btnConfirm.AddClickEvent(OnClickBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void RefreshView()
	{
		IReadOnlyList<int> changeNameConsumption = TableCenter.global.ChangeNameConsumption;
		int num = ((changeNameConsumption.Count > 0) ? changeNameConsumption.get_Item(0) : 0);
		int num2 = ((changeNameConsumption.Count > 1) ? changeNameConsumption.get_Item(1) : 0);
		ui.image_Icon.SetActive(num > 0);
		if (num > 0)
		{
			CfgItem cfgItem = TableCenter.item.Get(num);
			SetImageSprite(ui.image_Icon, cfgItem.MoneyIcon_fullPath);
		}
		ui.text_Cost.text = num2.ToString();
		ui.inputName.text = "";
	}

	private void OnClickBtnCancel()
	{
		CallTaskComplete(isOK: false, null);
	}

	private void OnClickBtnConfirm()
	{
		if (CheckChangeNameIsCD())
		{
			NoticeModule.ShowNoticeNoCall(20165);
			return;
		}
		string text = ui.inputName.text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			CallTaskComplete(isOK: false, null);
		}
		else if (text == GameDataCenter.PlayerData.playerName)
		{
			NoticeModule.ShowNoticeNoCall(20166);
		}
		else if (!CheckChaneNameIsEnough())
		{
			CallTaskComplete(isOK: false, null);
		}
		else
		{
			SendChangeName(text).Forget();
		}
	}

	private bool CheckChangeNameIsCD()
	{
		long num = (TableCenter.global.ChangeNameCD * 24 * 3600 + GameDataCenter.PlayerData.lastChangeNameTime).SecToMilliTimestamp();
		_ = Singleton<GameServerModule>.Instance.ServerTimeMillis;
		return Singleton<GameServerModule>.Instance.ServerTimeMillis - num < 0;
	}

	private bool CheckChaneNameIsEnough()
	{
		IReadOnlyList<int> changeNameConsumption = TableCenter.global.ChangeNameConsumption;
		int num = ((changeNameConsumption.Count > 0) ? changeNameConsumption.get_Item(0) : 0);
		int num2 = ((changeNameConsumption.Count > 1) ? changeNameConsumption.get_Item(1) : 0);
		if (num <= 0)
		{
			return true;
		}
		if (Singleton<ItemModule>.Instance.GetNum(num) < num2)
		{
			CfgItem cfgItem = TableCenter.item.Get(num);
			NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
			return false;
		}
		return true;
	}

	private async UniTaskVoid SendChangeName(string name)
	{
		CNetPlayer.ChangeNameResultData changeNameResultData = await PlayerModule.NetCore.CS_changeName(name);
		if (changeNameResultData.IsSuccess)
		{
			GameDataCenter.PlayerData.lastChangeNameTime = Singleton<GameServerModule>.Instance.ServerTimestampSec;
			CallTaskComplete(isOK: true, name);
		}
		else if (changeNameResultData.code == 11005)
		{
			NoticeModule.ShowNoticeNoCall(20172);
		}
		else
		{
			CallTaskComplete(isOK: false, null);
		}
	}
}
