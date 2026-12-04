using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMail : UIBaseWindow
{
	protected class UIB_UIMail
	{
		public GameObject panel { get; protected set; }

		public GameObject mailPanel { get; protected set; }

		public ExButton bG { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("panel", out var value);
			panel = value;
			__binding.TryGetVariableValue<GameObject>("mailPanel", out var value2);
			mailPanel = value2;
			__binding.TryGetVariableValue<ExButton>("bG", out var value3);
			bG = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMail",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All
	};

	private LoopScrollAdapter<UIN_MailCell> LoopScrollAdapter;

	public UIN_MailListPanel MailListPanel;

	public UIN_MailDetailPanel MailDetailPanel;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMail ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIMail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		MailListPanel = InitChildNode<UIN_MailListPanel>(ui.panel, showFollowParent: true);
		MailDetailPanel = InitChildNode<UIN_MailDetailPanel>(ui.mailPanel);
	}

	protected override void AddUGUIListener()
	{
		ui.bG.AddClickEvent(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		MailListPanel = null;
		MailDetailPanel = null;
	}

	protected override void OnShow(UIBaseData data)
	{
		MailListPanel.Show(bIsFirstIn: true);
		MailDetailPanel.Hide();
	}

	protected override void OnHide()
	{
	}
}
