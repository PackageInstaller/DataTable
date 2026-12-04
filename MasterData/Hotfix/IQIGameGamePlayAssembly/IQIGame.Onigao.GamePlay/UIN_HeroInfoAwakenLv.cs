using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroInfoAwakenLv : UIBaseNode
{
	protected class UIB_UIN_HeroInfoAwakenLv
	{
		public ExImage dark { get; protected set; }

		public ExImage light { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("dark", out var value);
			dark = value;
			__binding.TryGetVariableValue<ExImage>("light", out var value2);
			light = value2;
		}
	}

	protected UIB_UIN_HeroInfoAwakenLv ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroInfoAwakenLv();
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

	public void Show(int lv, int realLv)
	{
		Show();
		bool flag = realLv >= lv;
		ui.dark.SetActive(!flag);
		ui.light.SetActive(flag);
		ExImage img = (flag ? ui.light : ui.dark);
		SetImageSprite(img, APIUIHeroInfo.GetAwakenLvImgPath(flag, lv));
	}
}
