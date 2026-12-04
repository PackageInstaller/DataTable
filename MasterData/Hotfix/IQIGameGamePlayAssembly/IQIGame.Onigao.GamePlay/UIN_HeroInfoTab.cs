using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoTab : UIBaseNode
{
	protected class UIB_UIN_HeroInfoTab
	{
		public ExToggle toggleTab { get; protected set; }

		public ExText eng { get; protected set; }

		public ExText title { get; protected set; }

		public ExText titleOn { get; protected set; }

		public ExImage iconOff { get; protected set; }

		public ExImage iconOn { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggleTab", out var value);
			toggleTab = value;
			__binding.TryGetVariableValue<ExText>("eng", out var value2);
			eng = value2;
			__binding.TryGetVariableValue<ExText>("title", out var value3);
			title = value3;
			__binding.TryGetVariableValue<ExText>("titleOn", out var value4);
			titleOn = value4;
			__binding.TryGetVariableValue<ExImage>("iconOff", out var value5);
			iconOff = value5;
			__binding.TryGetVariableValue<ExImage>("iconOn", out var value6);
			iconOn = value6;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value7);
			dynamicRedDot = value7;
		}
	}

	public int tabIndex { get; private set; } = -1;

	protected UIB_UIN_HeroInfoTab ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoTab();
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
		ui.dynamicRedDot.RemoveSelf();
	}

	public void Show(int data, int cid)
	{
		Show();
		tabIndex = data;
		int tab = tabIndex;
		ui.title.text = APIUIHeroInfo.GetTabName(tab);
		ui.titleOn.text = APIUIHeroInfo.GetTabName(tab);
		ui.eng.text = APIUIHeroInfo.GetTabEnName(tab);
		SetImageSprite(ui.iconOff, APIUIHeroInfo.GetTabIconOff(tab));
		SetImageSprite(ui.iconOn, APIUIHeroInfo.GetTabIconOn(tab));
		if (tabIndex == 1)
		{
			ui.dynamicRedDot.Refresh(RedDotId.HeroEquipment, cid);
		}
		else if (tabIndex == 2)
		{
			ui.dynamicRedDot.Refresh(RedDotId.HeroUpdate, cid);
		}
		else if (tabIndex == 3)
		{
			ui.dynamicRedDot.Refresh(RedDotId.HeroEvolution, cid);
		}
		else if (tabIndex == 5)
		{
			ui.dynamicRedDot.Refresh(RedDotId.HeroTrajectory, cid);
		}
		else
		{
			ui.dynamicRedDot.RemoveSelf();
		}
		gameObject.name = "HeroInfoTab_" + (data + 1);
	}

	protected override void OnDispose()
	{
	}
}
