using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_PetColorBar : UIBaseNode
{
	protected class UIB_UIN_PetColorBar
	{
		public ExImage imageBar { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageBar", out var value);
			imageBar = value;
		}
	}

	private Color _defaultColor;

	protected UIB_UIN_PetColorBar ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_PetColorBar();
		ui.InitBinding(csObjBind);
		_defaultColor = ui.imageBar.color;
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

	public void Show(float percent, int tier)
	{
		ui.imageBar.fillAmount = Mathf.Clamp01(percent);
		ui.imageBar.color = APIUIPet.GetPetColorBarColor(tier, _defaultColor);
		Show();
	}
}
