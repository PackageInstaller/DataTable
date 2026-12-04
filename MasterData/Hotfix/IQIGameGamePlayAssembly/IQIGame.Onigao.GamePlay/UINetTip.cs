using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;

namespace IQIGame.Onigao.GamePlay;

public class UINetTip : UIBaseWindow
{
	protected class UIB_UINetTip
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConnect { get; protected set; }

		public ExText textContent { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConnect", out var value2);
			btnConnect = value2;
			__binding.TryGetVariableValue<ExText>("textContent", out var value3);
			textContent = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UINetTip",
		layer = EUILayer.NetTip,
		businessType = 2
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UINetTip ui { get; set; }

	private UD_NetTip uiData => _data as UD_NetTip;

	protected override void BeforeInit()
	{
		ui = new UIB_UINetTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btnConnect.AddClickEvent(OnClickBtnConnect);
		ui.btnCancel.AddClickEvent(OnClickBtnCancel);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		ui.textContent.text = uiData.content;
		ui.btnConnect.SetActive(uiData.connectAction != null);
	}

	private void OnClickBtnConnect()
	{
		Action action = uiData?.connectAction;
		Close();
		action?.Invoke();
	}

	private void OnClickBtnCancel()
	{
		Action action = uiData?.cancelAction;
		Close();
		action?.Invoke();
	}

	protected override void OnDispose()
	{
	}
}
