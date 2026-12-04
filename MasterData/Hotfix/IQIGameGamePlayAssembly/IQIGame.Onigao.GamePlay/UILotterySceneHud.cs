using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UILotterySceneHud : UIInteractTaskWindow<int>
{
	protected class UIB_UILotterySceneHud
	{
		public ExButtonBack btnSkip { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnSkip", out var value);
			btnSkip = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILotterySceneHud",
		layer = EUILayer.Guide
	};

	public const int SkipResult = 0;

	public const int ConfirmResult = 1;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILotterySceneHud ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UILotterySceneHud();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		SetSkipVisible(visible: false);
		SetConfirmVisible(visible: false);
	}

	protected override void OnHide()
	{
		SetSkipVisible(visible: false);
		SetConfirmVisible(visible: false);
	}

	protected override void AddUGUIListener()
	{
		ui.btnSkip.onClick.AddListener(OnClickSkip);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetSkipVisible(bool visible)
	{
		ui.btnSkip.gameObject.SetActive(visible);
	}

	public void SetConfirmVisible(bool visible)
	{
		ui.btnConfirm.gameObject.SetActive(visible);
	}

	private void OnClickSkip()
	{
		CallTaskComplete(isOK: true, 0);
	}

	private void OnClickConfirm()
	{
		CompleteForResult();
	}

	public void CompleteForResult()
	{
		CallTaskComplete(isOK: true, 1);
	}
}
