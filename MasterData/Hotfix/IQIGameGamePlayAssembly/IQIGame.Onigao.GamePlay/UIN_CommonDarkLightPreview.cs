using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonDarkLightPreview : UIBaseNode
{
	protected class UIB_UIN_CommonDarkLightPreview
	{
		public GameObject dark { get; protected set; }

		public GameObject light { get; protected set; }

		public GameObject preview { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("dark", out var value);
			dark = value;
			__binding.TryGetVariableValue<GameObject>("light", out var value2);
			light = value2;
			__binding.TryGetVariableValue<GameObject>("preview", out var value3);
			preview = value3;
		}
	}

	protected UIB_UIN_CommonDarkLightPreview ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CommonDarkLightPreview();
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

	public void Show(int state)
	{
		Show();
		bool active = state == 0;
		bool active2 = state == 1;
		bool active3 = state == 2;
		ui.dark.SetActive(active);
		ui.light.SetActive(active2);
		ui.preview.SetActive(active3);
	}

	protected override void OnDispose()
	{
	}
}
