using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITestWindowExtend : UITestWindow
{
	protected class UIB_UILogin2 : UIB_UITestWindow
	{
		public ExText textLegacy { get; protected set; }

		protected override void InitBinding(ObjectBinding __binding)
		{
			base.InitBinding(__binding);
			Variable variable = __binding.Variables.get_Item(3);
			textLegacy = variable.GetValue<ExText>();
		}

		public override void StartBinding(GameObject __go)
		{
			base.StartBinding(__go);
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITestWindowExtend",
		parentPath = "NoPack",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected new UIB_UILogin2 ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UILogin2();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}
}
