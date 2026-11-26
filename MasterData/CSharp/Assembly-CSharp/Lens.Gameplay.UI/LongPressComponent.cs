using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class LongPressComponent : UIComponent
{
	private RectTransform pressFillNode;

	private Animation pressAnim;

	private Image pressFillImage;

	private Tweener longPressTween;

	private bool currPressShow;

	private RectTransform longPressRoot => (parent as FlymsgRoot)?.longPressRoot;

	public override void OnReset()
	{
		DisposeLongPress();
	}

	internal void StopLongPress()
	{
		KillLongPressTween(null);
	}

	internal void StartLongPress(Gesture gesture, float time, Action callback)
	{
		if (longPressRoot == null)
		{
			MJLog.LogError("[ModuleLongPress] longPressRoot 节点不存在");
			return;
		}
		if (pressFillNode == null || pressAnim == null || pressFillImage == null)
		{
			InitLongPress();
		}
		if (pressFillNode == null || pressAnim == null || pressFillImage == null)
		{
			return;
		}
		KillLongPressTween(null);
		float x = gesture.position.x;
		float y = gesture.position.y;
		CameraManager.uiCamera.ScreenPointToLocalPointInRectangle(longPressRoot, x, y, out var x2, out var y2);
		Vector3 rectPos = new Vector3(x2, y2, 0f);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			rectPos += new Vector3(36f, 12f, 0f);
		}
		else
		{
			float num = 120f + gesture.radius;
			if (rectPos.y + num >= longPressRoot.rect.yMax)
			{
				num = 0f - num;
			}
			rectPos += new Vector3(0f, num, 0f);
		}
		StartLongPressByPos(rectPos, time, callback);
	}

	private void InitLongPress()
	{
		Transform transform = longPressRoot.Find(AppConfigManager.IsPcPlatformForUI ? "pressFill_pc" : "pressFill");
		pressFillNode = ((transform != null) ? (transform.transform as RectTransform) : null);
		pressAnim = longPressRoot.GetComponent<Animation>();
		pressFillImage = ((pressFillNode != null) ? pressFillNode.GetComponent<LImage>() : null);
		ScreenTouch.OnUI_StayEnd += KillLongPressTween;
	}

	private void DisposeLongPress()
	{
		ScreenTouch.OnUI_StayEnd -= KillLongPressTween;
		KillLongPressTween(null);
		pressFillNode = null;
		pressFillImage = null;
	}

	private void StartLongPressByPos(Vector3 rectPos, float time, Action callback)
	{
		KillLongPressTween(null);
		pressFillNode.gameObject.SetActive(value: true);
		SetPressShowState(isShow: true);
		pressFillNode.SetAnchoredPosition(rectPos.x, rectPos.y);
		pressFillImage.fillAmount = 0f;
		longPressTween = pressFillImage.DOFillAmount(0.85f, time * 0.85f);
		longPressTween.onComplete = () =>
		{
			SetPressShowState(isShow: false);
			callback?.Invoke();
			longPressTween = pressFillImage.DOFillAmount(1f, time * 0.15f);
		};
	}

	private void KillLongPressTween(Gesture gesture)
	{
		if (longPressTween != null)
		{
			longPressTween.Kill();
			longPressTween = null;
		}
		SetPressShowState(isShow: false);
	}

	private void SetPressShowState(bool isShow)
	{
		if (currPressShow != isShow)
		{
			if (isShow)
			{
				pressAnim.Play("anim_longpress_in");
			}
			else
			{
				pressAnim.Play("anim_longpress_out");
			}
			currPressShow = isShow;
		}
	}
}
