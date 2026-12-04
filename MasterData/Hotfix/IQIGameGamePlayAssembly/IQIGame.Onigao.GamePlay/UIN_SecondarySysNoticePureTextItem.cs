using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SecondarySysNoticePureTextItem : UIN_BaseSecSysNoticeItem
{
	protected class UIB_UIN_SecondarySysNoticePureTextItem
	{
		public ExText text { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
		}
	}

	protected UIB_UIN_SecondarySysNoticePureTextItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SecondarySysNoticePureTextItem();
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
		ui.text.text = string.Empty;
		Color color = ui.text.color;
		color.a = 1f;
		ui.text.color = color;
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

	public void Show(string text)
	{
		Show();
		ui.text.text = text;
		TryStartExpirationTimer();
	}

	protected override Tween Fade(float endValue, float duration)
	{
		return ui.text.DOFade(endValue, duration);
	}
}
