using System;
using System.Globalization;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UISetDate : UIInteractTaskWindow<int>
{
	protected class UIB_UISetDate
	{
		public DateTimeGeneralController datePanel { get; protected set; }

		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<DateTimeGeneralController>("datePanel", out var value);
			datePanel = value;
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value2);
			btnCancel = value2;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value3);
			btnConfirm = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UISetDate",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UISetDate ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UISetDate();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_SetDate uD_SetDate = data as UD_SetDate;
		Refresh(uD_SetDate.birthDay);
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
		ui.btnCancel.onClick.AddListener(Close);
		ui.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void Refresh(int birthDay)
	{
		if (birthDay == 0)
		{
			birthDay = APIUIPlayerProfileSetting.DefaultBirthTime;
		}
		DateTime dateTime = DateTime.ParseExact(birthDay.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture);
		ui.datePanel.SetTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute);
	}

	private void OnClickBtnConfirm()
	{
		if (ui.datePanel.rollingConfirmed)
		{
			int value = int.Parse(ui.datePanel.GetDateTime(2000).ToString("yyyyMMdd"));
			CallTaskComplete(isOK: true, value);
		}
	}
}
