using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GMType : UIBaseNode
{
	protected class UIB_UIN_GMType
	{
		public ExToggle toggleType { get; protected set; }

		public ExText title { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggleType", out var value);
			toggleType = value;
			__binding.TryGetVariableValue<ExText>("title", out var value2);
			title = value2;
		}
	}

	protected UIB_UIN_GMType ui { get; set; }

	public GmType gmType { get; private set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GMType();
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

	public void Show(GmType data)
	{
		gmType = data;
		if (gmType != null)
		{
			Show();
			ui.title.text = gmType.typeName;
		}
	}
}
