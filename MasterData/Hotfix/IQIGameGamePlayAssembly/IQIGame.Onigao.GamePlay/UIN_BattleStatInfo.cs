using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleStatInfo : UIBaseNode
{
	protected class UIB_UIBattleStatItem
	{
		public ExImage imageBar { get; protected set; }

		public ExText text_att { get; protected set; }

		public ExText rate { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageBar", out var value);
			imageBar = value;
			__binding.TryGetVariableValue<ExText>("text_att", out var value2);
			text_att = value2;
			__binding.TryGetVariableValue<ExText>("rate", out var value3);
			rate = value3;
		}
	}

	protected UIB_UIBattleStatItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleStatItem();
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

	public void SetValue(float rate, int value)
	{
		ui.imageBar.fillAmount = rate;
		ui.text_att.text = value.ToString();
		ui.rate.text = rate.ToString("P");
	}

	protected override void OnDispose()
	{
	}
}
