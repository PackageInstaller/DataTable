using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FormationPopHeroFilter : UIBaseNode
{
	protected class UIB_UIN_FormationPopHeroFilter
	{
		public ExImage background { get; protected set; }

		public ExImage checkmark { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("background", out var value);
			background = value;
			__binding.TryGetVariableValue<ExImage>("checkmark", out var value2);
			checkmark = value2;
		}
	}

	protected UIB_UIN_FormationPopHeroFilter ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FormationPopHeroFilter();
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

	public void Show(HeroClassType heroClass)
	{
		Show();
		SetImageSprite(ui.background, APIUIFormationPopup.GetHeroClassIconDark(heroClass));
		SetImageSprite(ui.checkmark, APIUIFormationPopup.GetHeroClassIconBright(heroClass));
	}

	protected override void OnDispose()
	{
	}
}
