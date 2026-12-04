using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonDarkLight : UIBaseNode
{
	protected class UIB_UIN_CommonDarkLight
	{
		public GameObject dark { get; protected set; }

		public GameObject light { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("dark", out var value);
			dark = value;
			__binding.TryGetVariableValue<GameObject>("light", out var value2);
			light = value2;
		}
	}

	protected UIB_UIN_CommonDarkLight ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonDarkLight();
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

	public void Show(bool isLight)
	{
		Show();
		ui.dark.SetActive(!isLight);
		ui.light.SetActive(isLight);
	}

	protected override void OnDispose()
	{
	}
}
