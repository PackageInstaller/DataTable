using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LevelBuffToggle : UIBaseNode
{
	protected class UIB_UIN_LevelBuffToggle
	{
		public ExImage icon { get; protected set; }

		public ExText time { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("time", out var value2);
			time = value2;
		}
	}

	private ExImage _buffIcon;

	private ExText _time;

	protected UIB_UIN_LevelBuffToggle ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LevelBuffToggle();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffIcon = ui.icon;
		_time = ui.time;
		_time.text = string.Empty;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public void ShowByData(LevelBuffData levelBuffData)
	{
		if (levelBuffData != null)
		{
			Show();
			bool isVisibleInUI = levelBuffData.IsVisibleInUI;
			_buffIcon.SetActive(isVisibleInUI);
			if (isVisibleInUI)
			{
				SetImageSprite(_buffIcon, levelBuffData.cfgBuff.Icon_fullPath);
			}
		}
	}

	protected override void OnDispose()
	{
	}
}
