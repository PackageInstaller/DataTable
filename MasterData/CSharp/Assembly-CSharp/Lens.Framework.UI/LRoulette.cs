using System;
using AK.Wwise;
using DG.Tweening;
using DG.Tweening.Core;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LRoulette", 12)]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class LRoulette : UIBehaviour
{
	[HideInInspector]
	public int maxCount = 8;

	public RectTransform rotSelect;

	public RectTransform rotPoint;

	public GameObject goSelect;

	public GameObject goTitle;

	public LList LList;

	public RectTransform petRoulette;

	public RectTransform bgImg;

	public Animation animRouletteSelect;

	public RectTransform rectRoulette;

	private int selectindex;

	private bool isEditMode;

	private Tween doTween;

	public bool AutoCenteringForPad = true;

	private const float STICK_THREASHOLD = 0.5f;

	private const float DEGREE_DIFF_THREASHOLD = 2f;

	private const int COOL_DOWN_FRAMES = 5;

	private int resumeCountdown;

	private int lastSelectIndex;

	private float lastDegree;

	private bool isSelecting;

	public bool IsSelecting => isSelecting;

	public bool HasSelected
	{
		get
		{
			if (!isSelecting)
			{
				return lastSelectIndex > 0;
			}
			return false;
		}
	}

	public int GetSelectIndex()
	{
		return selectindex;
	}

	public int GetLastSelectIndex()
	{
		return lastSelectIndex;
	}

	public void ResetLastSelectIndex()
	{
		lastSelectIndex = 0;
	}

	public void InitMountList(ECommonRouletteType type, Action<GameObject, int, bool> AddHandle)
	{
		selectindex = 0;
		LList.onAddHandler = AddHandle;
		LList.totalCount = maxCount;
		LList.ReloadData();
		switch (type)
		{
		case ECommonRouletteType.QuickRoulette:
			goTitle.gameObject.SetActive(value: true);
			isEditMode = false;
			break;
		case ECommonRouletteType.EditRoulette:
			isEditMode = true;
			break;
		}
	}

	public void CallUpdateRouletteEffect()
	{
		Vector2 vector = Input.mousePosition;
		if (InputManager.IsEnableGamePad)
		{
			if (resumeCountdown > 0)
			{
				resumeCountdown--;
				return;
			}
			Vector2 rStickValue = InputManager.GetRStickValue();
			if (rStickValue.magnitude < 0.5f)
			{
				isSelecting = false;
				resumeCountdown = 5;
				lastSelectIndex = selectindex;
				if (AutoCenteringForPad)
				{
					selectindex = 0;
					goSelect.SetActive(value: false);
				}
				return;
			}
			isSelecting = true;
			Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(CameraManager.uiCamera, rectRoulette.position);
			float a = Mathf.Min(vector2.x, (float)Screen.width - vector2.x, (float)Screen.width / 2f);
			float a2 = Mathf.Min(vector2.y, (float)Screen.height - vector2.y, (float)Screen.height / 2f);
			vector = new Vector2(vector2.x + rStickValue.x * Mathf.Max(a, 1f), vector2.y + rStickValue.y * Mathf.Max(a2, 1f));
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectRoulette, new Vector2(vector.x, vector.y), CameraManager.uiCamera, out var localPoint);
		float deg = CalculateDegree(localPoint);
		deg = AdjustDegree(deg);
		if (InputManager.IsEnableGamePad && selectindex != 0 && Mathf.Abs(Mathf.DeltaAngle(lastDegree, deg)) < 2f)
		{
			return;
		}
		if (!IsNearOrigin(localPoint, 2f))
		{
			int num = (int)Mathf.Ceil(deg / (float)(360 / maxCount));
			if (selectindex != num)
			{
				animRouletteSelect.Stop();
				animRouletteSelect.Play("anim_mountwheel_select");
				_ = AppConfigManager.IsPcPlatformForUI;
				AudioManager.Play("Play_SFX_System_UI_MountRoulette_Tab_Slide");
			}
			selectindex = num;
			lastDegree = deg;
		}
		goSelect.gameObject.SetActive(selectindex != 0);
		if (goSelect.activeInHierarchy)
		{
			rotSelect.eulerAngles = new Vector3(0f, 0f, (float)(selectindex - 1) * -45f);
		}
		rotPoint.eulerAngles = new Vector3(0f, 0f, 0f - (deg - (float)(360 / maxCount / 2)));
	}

	public void SetDataRouletteEdit(int selectIndex)
	{
		SetSelectIndex(selectIndex);
	}

	private void SetSelectIndex(int _selectIndex)
	{
		PlayChangeSelectAni(selectindex, _selectIndex);
		selectindex = _selectIndex;
	}

	private void PlayChangeSelectAni(int oldIndex, int newIndex)
	{
		if (!isEditMode)
		{
			return;
		}
		goSelect.gameObject.SetActive(newIndex != 0);
		if (newIndex == 0 || oldIndex == newIndex)
		{
			return;
		}
		float startAngle = (float)(oldIndex - 1) * -45f;
		float num = (float)(newIndex - 1) * -45f;
		if (oldIndex == 0 && newIndex != 0)
		{
			rotSelect.eulerAngles = new Vector3(0f, 0f, num);
			rotPoint.eulerAngles = new Vector3(0f, 0f, num);
			return;
		}
		float num2 = num - startAngle;
		num2 = (num2 + 180f) % 360f - 180f;
		DOGetter<float> getter = () => startAngle;
		DOSetter<float> setter = (float r) =>
		{
			rotSelect.eulerAngles = new Vector3(0f, 0f, r);
			rotPoint.eulerAngles = new Vector3(0f, 0f, r);
		};
		doTween = DOTween.To(getter, setter, startAngle + num2, 0.4f);
		doTween.SetEase(Ease.OutCubic);
	}

	private float CalculateDegree(Vector2 uiPos)
	{
		if (uiPos.x == 0f)
		{
			if (!(uiPos.y >= 0f))
			{
				return 90f;
			}
			return 270f;
		}
		float num = Mathf.Atan(uiPos.y / uiPos.x) * (180f / MathF.PI);
		if (!(uiPos.x >= 0f))
		{
			return 180f - num;
		}
		if (!(uiPos.y < 0f))
		{
			return 360f - num;
		}
		return 0f - num;
	}

	private float AdjustDegree(float deg)
	{
		deg = deg + 90f + 360f / (float)maxCount / 2f;
		if (!(deg >= 360f))
		{
			return deg;
		}
		return deg - 360f;
	}

	private bool IsNearOrigin(Vector2 pos, float radius)
	{
		if (Mathf.Abs(pos.x) < radius)
		{
			return Mathf.Abs(pos.y) < radius;
		}
		return false;
	}

	private void CloseDoTween()
	{
		if (doTween != null)
		{
			doTween.Kill();
			doTween = null;
		}
	}
}
