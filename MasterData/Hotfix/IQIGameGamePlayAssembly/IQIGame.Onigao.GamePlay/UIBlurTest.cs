using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBlurTest : UIBaseWindow
{
	protected class UIB_UIBlurTest
	{
		public ExButton button { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			Variable variable = __binding.Variables.get_Item(0);
			button = variable.GetValue<ExButton>();
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBlurTest",
		parentPath = "NoPack",
		layer = EUILayer.Middle,
		blurType = UIBlurType.All
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBlurTest ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIBlurTest();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.button.onClick.AddListener(Exit);
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	private void Exit()
	{
		Close();
	}

	protected override void OnDispose()
	{
	}
}
