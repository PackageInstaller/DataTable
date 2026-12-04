using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UINTestScrollItem : UIBaseNode
{
	protected class UIB_UINTestScrollItem
	{
		public ExButton btn_ScrollItem { get; protected set; }

		public Text tex_Content { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_ScrollItem", out var value);
			btn_ScrollItem = value;
			__binding.TryGetVariableValue<Text>("tex_Content", out var value2);
			tex_Content = value2;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	protected UIB_UINTestScrollItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UINTestScrollItem();
		ui.StartBinding(gameObject);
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

	public void RefreshScrollItem(int idx)
	{
		ui.tex_Content.text = $"ScrollItem:{idx}";
	}

	protected override void OnDispose()
	{
	}
}
