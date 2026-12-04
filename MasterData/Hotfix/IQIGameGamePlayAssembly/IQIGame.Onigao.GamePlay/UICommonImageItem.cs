using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UICommonImageItem : UIBaseNode
{
	protected class UIB_UICommonImageItem
	{
		public ExImage Image { get; protected set; }

		protected virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("Image", out var value);
			Image = value;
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

	private string _icon;

	private bool _refreshingIcon;

	protected UIB_UICommonImageItem ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UICommonImageItem();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		_refreshingIcon = false;
	}

	protected override void OnHide()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetImage(string icon)
	{
		_icon = icon;
		if (!_refreshingIcon)
		{
			RefreshImage().Forget();
		}
	}

	private async UniTask RefreshImage()
	{
		_refreshingIcon = true;
		string icon = _icon;
		await SetImageSpriteAsync(ui.Image, icon);
		if (icon != _icon)
		{
			RefreshImage().Forget();
		}
		else
		{
			_refreshingIcon = false;
		}
	}
}
