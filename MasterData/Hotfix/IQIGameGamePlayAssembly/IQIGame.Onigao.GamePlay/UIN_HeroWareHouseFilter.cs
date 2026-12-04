using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroWareHouseFilter : UIBaseNode
{
	protected class UIB_UIN_HeroWareHouseFilter
	{
		public ExToggle toggleFilter { get; protected set; }

		public ExText eng { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public ExImage background { get; protected set; }

		public ExImage checkmark { get; protected set; }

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
			__binding.TryGetVariableValue<ExImage>("background", out var value5);
			background = value5;
			__binding.TryGetVariableValue<ExImage>("checkmark", out var value6);
			checkmark = value6;
		}
	}

	protected UIB_UIN_HeroWareHouseFilter ui { get; set; }

	public int tabIndex { get; private set; } = -1;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroWareHouseFilter();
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
		tabIndex = index;
		SetFilter((HeroClassType)index);
	}

	private void SetFilter(HeroClassType heroClass)
	{
		ui.title.text = APIUIHeroList.GetHeroClassName(heroClass);
		ui.titleOn.text = APIUIHeroList.GetHeroClassName(heroClass);
		ui.eng.text = APIUIHeroList.GetHeroClassEnName(heroClass);
		SetImageSprite(ui.background, APIUIFormationPopup.GetHeroClassIconDark(heroClass));
		SetImageSprite(ui.checkmark, APIUIFormationPopup.GetHeroClassIconBright(heroClass));
	}

	protected override void OnDispose()
	{
	}
}
