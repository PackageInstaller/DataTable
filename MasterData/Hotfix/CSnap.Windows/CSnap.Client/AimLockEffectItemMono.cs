using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AimLockEffectItemMono : MonoBehaviour
{
	[DontSerialize]
	public uint EntityID;

	[DontSerialize]
	public bool IsActiveInframe;

	public RectTransform SelfRectTrans;

	public RectTransform PanelRectTrans;

	public CanvasGroup CurLockEffect;

	public Vector2 ScaleRange = new Vector2(1f, 0.3f);

	public Vector2 DistanceRange = new Vector2(10f, 50f);

	public float NotCurrentAlpha = 0.3f;

	public float rotateSpeed = 50f;

	public RectTransform SliderImage;

	public CanvasGroup SliderImageCG;

	private float curSliderValue;

	public Animation FullAnim;

	public CanvasGroup FullAnimCG;

	public void Init(uint id)
	{
		gameObject.SetActive(value: true);
		EntityID = id;
	}

	public void UpdatePos(World world, bool isCurLock, EntitySmartAimInfo smartAimInfo, bool lowQualityItem)
	{
		Entity entity = world.GetEntity(EntityID);
		if (entity == null)
		{
			return;
		}
		if (SliderImage != null && smartAimInfo.sliderValue < 1f)
		{
			curSliderValue = smartAimInfo.sliderValue;
			FullAnimCG.alpha = 0f;
			SliderImageCG.alpha = 1f;
			SliderImage.Rotate(Vector3.forward, Time.deltaTime * rotateSpeed);
			float num = 2f - curSliderValue;
			SliderImage.localScale = new Vector3(num, num, num);
		}
		else
		{
			float num2 = curSliderValue;
			if (smartAimInfo.sliderValue >= 1f)
			{
				curSliderValue = smartAimInfo.sliderValue;
				FullAnimCG.alpha = 1f;
				if (num2 < 1f)
				{
					FullAnim.Play();
				}
			}
			else
			{
				FullAnimCG.alpha = 0f;
			}
			SliderImageCG.alpha = 0f;
		}
		if (smartAimInfo.WaitingClear)
		{
			FullAnimCG.alpha = 0f;
		}
		float3 float5 = AimHelperSystemUtil.ClientGetAimHelperCenter(entity);
		Vector3 worldPosScreenPosWithMainCamera = GetWorldPosScreenPosWithMainCamera(new Vector3(float5.x, float5.y, float5.z));
		RectTransformUtility.ScreenPointToLocalPointInRectangle(PanelRectTrans, worldPosScreenPosWithMainCamera, MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
		SelfRectTrans.localPosition = localPoint;
		if (isCurLock)
		{
			CurLockEffect.alpha = 1f;
		}
		else
		{
			CurLockEffect.alpha = NotCurrentAlpha;
		}
		float worldPosDistanceWithMainCamera = GetWorldPosDistanceWithMainCamera(new Vector3(float5.x, float5.y, float5.z));
		float t = Mathf.InverseLerp(DistanceRange.x, DistanceRange.y, worldPosDistanceWithMainCamera);
		float num3 = Mathf.Lerp(ScaleRange.x, ScaleRange.y, t);
		SelfRectTrans.localScale = new Vector3(num3, num3, 1f);
	}

	private Vector3 GetWorldPosScreenPosWithMainCamera(Vector3 worldPos)
	{
		if (!Camera.main)
		{
			return Vector3.zero;
		}
		return Camera.main.WorldToScreenPoint(worldPos);
	}

	private float GetWorldPosDistanceWithMainCamera(Vector3 worldPos)
	{
		if (!Camera.main)
		{
			return 0f;
		}
		return Vector3.Distance(Camera.main.transform.position, worldPos);
	}

	public void IntoCache()
	{
		SelfRectTrans.localScale = Vector3.one;
		gameObject.SetActive(value: false);
		EntityID = 0u;
		curSliderValue = 0f;
		IsActiveInframe = false;
	}
}
