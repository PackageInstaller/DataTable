using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_InteractOptionItem : UIBaseNode
{
	private class UIB_InteractOptionItem
	{
		public ExButton button { get; protected set; }

		public ExImage icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button", out var value);
			button = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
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

	private UIB_InteractOptionItem ui;

	private Action<UIInteractOption.ResultType, int> _onClick;

	private UIInteractOption.ResultType _type;

	private int _index;

	protected override void BeforeInit()
	{
		ui = new UIB_InteractOptionItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.button.AddClickEvent(OnClickButton);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void OnClickButton()
	{
		_onClick(_type, _index);
	}

	public void SetData(UIInteractOption.ResultType type, int index, string text, Action<UIInteractOption.ResultType, int> onClick, int questType, string defaultInteractCustomIcon = null)
	{
		_type = type;
		_index = index;
		ui.button.text = text;
		_onClick = onClick;
		string spriteAssetPath = ((type == UIInteractOption.ResultType.DefaultInteract && questType == 0) ? defaultInteractCustomIcon : PathConstant.GetAtlasSpritePath("UIInteractOption", APIUIInteractOption.GetOptionIcon(type, questType)));
		SetImageSprite(ui.icon, spriteAssetPath);
	}

	protected override void OnDispose()
	{
	}
}
