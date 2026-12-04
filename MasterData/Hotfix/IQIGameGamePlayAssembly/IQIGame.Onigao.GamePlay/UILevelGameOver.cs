using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILevelGameOver : UIEntityWindow
{
	protected class UIB_UILevelGameOver
	{
		public ExButton btnRevive { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnRevive", out var value);
			btnRevive = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILevelGameOver",
		layer = EUILayer.Middle,
		blurType = UIBlurType.All,
		blurDownSampling = 4
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILevelGameOver ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public static async UniTaskVoid ShowAfterCameraEnable()
	{
		await UniTask.WaitUntil(() => Camera.main != null);
		ManagerCenter.UI.ShowWindowAsync<UILevelGameOver>().Forget();
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UILevelGameOver();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnRevive.AddClickEvent(OnClickBtnRevive);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClickBtnRevive()
	{
		RequestRevive().Forget();
	}

	private async UniTaskVoid RequestRevive()
	{
		if ((await CLevelLogicModule.NetCore.CS_RequestRevive()).code == 0)
		{
			Close();
		}
	}
}
