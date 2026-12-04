using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SecondarySysNoticeIconTextItem : UIN_BaseSecSysNoticeItem
{
	protected class UIB_UIN_SecondarySysNoticeIconTextItem
	{
		public ExText text { get; protected set; }

		public ExImage icon { get; protected set; }

		public CanvasGroup canvasGroup { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExImage>("icon", out var value2);
			icon = value2;
			__binding.TryGetVariableValue<CanvasGroup>("canvasGroup", out var value3);
			canvasGroup = value3;
		}
	}

	protected UIB_UIN_SecondarySysNoticeIconTextItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SecondarySysNoticeIconTextItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		base.OnInit();
	}

	protected override void OnShow()
	{
		base.OnShow();
	}

	protected override void OnHide()
	{
		base.OnHide();
		ui.icon.sprite = null;
		ui.text.text = string.Empty;
		ui.canvasGroup.alpha = 1f;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		base.OnDispose();
	}

	public void Show(string path, string text)
	{
		Show();
		SetImageSprite(ui.icon, path);
		ui.text.text = text;
		TryStartExpirationTimer();
	}

	protected override Tween Fade(float endValue, float duration)
	{
		return ui.canvasGroup.DOFade(endValue, duration);
	}
}
