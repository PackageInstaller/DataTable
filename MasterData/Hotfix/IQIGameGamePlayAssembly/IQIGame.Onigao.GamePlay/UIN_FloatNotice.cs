using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_FloatNotice : UIBaseNode
{
	protected class UIB_UIN_FloatNotice
	{
		public ExText info { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("info", out var value);
			info = value;
		}
	}

	protected UIB_UIN_FloatNotice ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_FloatNotice();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = false;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		DOTween.Kill(this);
		transform.anchoredPosition = Vector2.zero;
	}

	protected override void OnDispose()
	{
	}

	public UniTask Show(string data)
	{
		Show();
		ui.info.text = data;
		return DoShowTween();
	}

	private async UniTask DoShowTween()
	{
		Vector2 anchoredPosition = transform.anchoredPosition;
		await DOTween.Sequence().SetLink(gameObject).SetTarget(this)
			.Append(transform.DOAnchorPos(anchoredPosition + new Vector2(0f, 240f), 1f).SetEase(Ease.Linear))
			.Play()
			.ToUniTask();
	}
}
