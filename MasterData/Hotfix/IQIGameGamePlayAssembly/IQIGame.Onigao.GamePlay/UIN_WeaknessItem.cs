using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WeaknessItem : UIBaseNode
{
	protected class UIB_WeaknessItem
	{
		public ExImage image_Icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value);
			image_Icon = value;
		}
	}

	protected UIB_WeaknessItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_WeaknessItem();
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

	public void ShowByData(EWeaknessType rType)
	{
		Show();
		SetImageSprite(ui.image_Icon, APIUIBattle.GetWeakNessIcon(rType));
	}

	protected override void OnDispose()
	{
	}
}
