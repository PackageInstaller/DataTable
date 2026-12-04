using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonIconDesc : UIBaseNode
{
	protected class UIB_UIN_CommonIconDesc
	{
		public ExText textDes { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textDes", out var value);
			textDes = value;
		}
	}

	protected UIB_UIN_CommonIconDesc ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonIconDesc();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int state, string desc)
	{
		Show();
		ui.textDes.text = desc;
	}
}
