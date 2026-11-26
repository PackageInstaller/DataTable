using System;
using System.Collections;
using AK.Wwise;
using Azur.Gameplay.UI;
using DG.Tweening;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellFavorability : UIModule, IFlymsgListCell<FlymsgFavorability.FavorabilityMsg>
{
	private const string txtMsg = "txtMsg";

	private const string addMsg = "addMsg";

	private RectTransform rectTrans;

	private Animation anim;

	private LAnimationCurveHolder curveHolder;

	private Tween moveTween;

	private Tween scaleTween;

	public Action OnNext { get; set; }

	public Action OnEnd { get; set; }

	public override void Created()
	{
		rectTrans = bind.GetComponent<RectTransform>("RectTrans");
		anim = bind.GetComponent<Animation>("AnimRoot");
		curveHolder = bind.GetComponent<LAnimationCurveHolder>("Curve");
	}

	public override void OnClose()
	{
		base.OnClose();
		moveTween?.Kill();
		scaleTween?.Kill();
		moveTween = null;
		scaleTween = null;
	}

	public override void Destroy()
	{
		moveTween?.Kill();
		scaleTween?.Kill();
		moveTween = null;
		scaleTween = null;
		base.Destroy();
	}

	public void Show(FlymsgFavorability.FavorabilityMsg msg)
	{
		curveHolder.curves.get_Item(0);
		rectTrans.localPosition = new Vector2(0f, 350f);
		rectTrans.localScale = Vector3.one;
		if (msg.targetTip != null)
		{
			bind.SetString("txtMsg", msg.targetTip);
		}
		if (msg.valueTip != null)
		{
			bind.SetString("addMsg", msg.valueTip);
		}
		AudioManager.Play("Play_SFX_System_FB_Bond_Up");
		uiBinding.StartCoroutine(Flow());
	}

	public void MoveTween(float pos, float size)
	{
		if (moveTween != null)
		{
			moveTween.Kill();
		}
		if (scaleTween != null)
		{
			scaleTween.Kill();
		}
		AnimationCurve animCurve = curveHolder.curves.get_Item(0);
		moveTween = gameObject.transform.DOLocalMoveY(pos, 0.33f).SetEase(animCurve);
		scaleTween = gameObject.transform.DOScale(size, 0.33f).SetEase(animCurve);
	}

	private IEnumerator Flow()
	{
		yield return new WaitForSeconds(0.5f);
		OnNext?.Invoke();
		yield return new WaitForSeconds(1.5f);
		anim.Play("anim_favormsg_hide");
		yield return new WaitForSeconds(0.27f);
		OnEnd?.Invoke();
	}
}
