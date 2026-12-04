using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WarehouseTab : UIBaseNode
{
	protected class UIB_UIN_WarehouseTab
	{
		public ExText titleOn { get; protected set; }

		public ExText engTitle { get; protected set; }

		public ExText title { get; protected set; }

		public ExImage iconOff { get; protected set; }

		public ExImage iconOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("titleOn", out var value);
			titleOn = value;
			__binding.TryGetVariableValue<ExText>("engTitle", out var value2);
			engTitle = value2;
			__binding.TryGetVariableValue<ExText>("title", out var value3);
			title = value3;
			__binding.TryGetVariableValue<ExImage>("iconOff", out var value4);
			iconOff = value4;
			__binding.TryGetVariableValue<ExImage>("iconOn", out var value5);
			iconOn = value5;
		}
	}

	protected UIB_UIN_WarehouseTab ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WarehouseTab();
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

	public void Show(int data)
	{
		Show();
		ui.title.text = APIUIWarehouse.GetTabName(data);
		ui.titleOn.text = APIUIWarehouse.GetTabName(data);
		ui.engTitle.text = APIUIWarehouse.GetTabengTitle(data);
		SetImageSprite(ui.iconOff, APIUIWarehouse.GetTabIconPath(data));
		SetImageSprite(ui.iconOn, APIUIWarehouse.GetTabOnIconPath(data));
	}
}
