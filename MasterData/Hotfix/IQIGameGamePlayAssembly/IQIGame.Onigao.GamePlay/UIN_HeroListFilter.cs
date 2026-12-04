using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroListFilter : UIBaseNode
{
	protected class UIB_UIN_HeroListFilter
	{
		public ExToggle toggleFilter { get; protected set; }

		public ExText eng { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public ExImage icon { get; protected set; }

		public ExImage iconOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggleFilter", out var value);
			toggleFilter = value;
			__binding.TryGetVariableValue<ExText>("eng", out var value2);
			eng = value2;
			__binding.TryGetVariableValue<ExText>("title", out var value3);
			title = value3;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value4);
			titleOn = value4;
			__binding.TryGetVariableValue<ExImage>("icon", out var value5);
			icon = value5;
			__binding.TryGetVariableValue<ExImage>("iconOn", out var value6);
			iconOn = value6;
		}
	}

	protected UIB_UIN_HeroListFilter ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroListFilter();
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

	public void Show(int index)
	{
		Show();
		SetFilterWithIcon((HeroClassType)index);
	}

	private void SetFilter(HeroClassType heroClass)
	{
		ui.title.text = APIUIHeroList.GetHeroClassName(heroClass);
		ui.titleOn.text = APIUIHeroList.GetHeroClassName(heroClass);
		ui.eng.text = APIUIHeroList.GetHeroClassEnName(heroClass);
	}

	private void SetFilterWithIcon(HeroClassType heroClass)
	{
		SetFilter(heroClass);
		SetImageSprite(ui.icon, APIUIHeroList.GetHeroClassIconDark(heroClass));
		SetImageSprite(ui.iconOn, APIUIHeroList.GetHeroClassIconBright(heroClass));
	}

	protected override void OnDispose()
	{
	}
}
