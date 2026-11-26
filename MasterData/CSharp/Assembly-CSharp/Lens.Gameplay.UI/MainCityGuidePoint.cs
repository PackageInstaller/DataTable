using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.ScreenUI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MainCityGuidePoint : MonoBehaviour
{
	public static float ratioWidth = 0.65f;

	public static float ratioHeight = 0.8f;

	[SerializeField]
	private RectTransform m_DirectTrans;

	[SerializeField]
	private TextMeshProUGUI m_Text;

	private float m_ShowHeight;

	private int m_Distance = -1;

	private bool autoUpdate;

	private RectTransform canvasTrans;

	private EntityHandle entityHandle;

	private ScreenUIDefine.EScreenUIType m_ScreenUIType;

	private CanvasGroup _canvasGroup;

	private float m_HeightScale = 0.5f;

	private float _initScreenWidth;

	private float _initScreenHeight;

	private Canvas limitCanvas;

	private float m_JudgeWidth => (float)initScreenWidth * ratioWidth / 2f;

	private float m_JudgeHeight => (float)initScreenHeight * ratioHeight / 2f;

	public float HeightScale
	{
		set
		{
			m_HeightScale = value;
		}
	}

	private int initScreenWidth
	{
		get
		{
			if (limitCanvas != null)
			{
				return (int)(_initScreenWidth * limitCanvas.scaleFactor);
			}
			return (int)_initScreenWidth;
		}
	}

	private int initScreenHeight
	{
		get
		{
			if (limitCanvas != null)
			{
				return (int)(_initScreenHeight * limitCanvas.scaleFactor);
			}
			return (int)_initScreenHeight;
		}
	}

	public void Init()
	{
		m_Distance = -1;
	}

	public void Init(RectTransform trans, EntityHandle handle, bool isAutoUpdate = false, ScreenUIDefine.EScreenUIType screenUIType = ScreenUIDefine.EScreenUIType.PositionTip)
	{
		int num = (int)trans.rect.width;
		int num2 = (int)trans.rect.height;
		CheckRefreshScreenInfo(num, num2);
		m_Distance = -1;
		autoUpdate = isAutoUpdate;
		canvasTrans = trans;
		entityHandle = handle;
		m_ScreenUIType = screenUIType;
		_canvasGroup = transform.GetComponent<CanvasGroup>();
		m_HeightScale = 0.5f;
	}

	public void InitCanvas(Canvas canvas)
	{
		limitCanvas = canvas;
	}

	private void CheckRefreshScreenInfo(float width, float height)
	{
		if (width != _initScreenWidth || height != _initScreenHeight)
		{
			_initScreenWidth = width;
			_initScreenHeight = height;
			float num = math.min((float)initScreenWidth / 1920f, (float)initScreenHeight / 1080f);
			float num2 = (float)initScreenHeight / num;
			m_ShowHeight = num2 * 0.8f / 2f;
		}
	}

	public void Init(RectTransform trans, EntityTipConst.EntityTipData entityTipData, bool isAutoUpdate = false)
	{
	}

	public void RefreshTargetPos(EntityTipConst.EntityTipData entityTipData, RectTransform canvasTrans)
	{
	}

	public bool RefreshTargetPos(float x, float y, float z, RectTransform canvasTrans, float minDistance, float deltaHeight = 0f)
	{
		Vector3 targetPos = new Vector3(x, y, z);
		RefreshDistance(targetPos, minDistance, out var gameObjectShow);
		if (gameObject.activeSelf)
		{
			RefreshSelfPos(targetPos, canvasTrans);
		}
		return gameObjectShow;
	}

	public void RefreshTargetPos(EntityHandle handle, RectTransform canvasTrans)
	{
		Vector3 vector = handle.entity.data.GetPosition();
		float num = 0f;
		if (handle.entity is WorldEntity worldEntity)
		{
			if (worldEntity is NpcEntity || worldEntity.BasicType == EWorldBasicType.NPC)
			{
				TDUnit unitConfig = worldEntity.data.unitConfig;
				if (unitConfig != null)
				{
					List<float> bloodBarPos = unitConfig.GetBloodBarPos();
					if (bloodBarPos != null)
					{
						float num2 = ((bloodBarPos.Count > 4) ? bloodBarPos.get_Item(4) : 0f);
						float num3 = ((bloodBarPos.Count > 3) ? bloodBarPos.get_Item(3) : 0f);
						num = num2 + num3;
					}
				}
			}
			else
			{
				TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
				if (data != null)
				{
					num = data.objHeight * m_HeightScale;
				}
			}
			vector.y += num;
		}
		else if (handle.entity is HeroEntity heroEntity && m_ScreenUIType == ScreenUIDefine.EScreenUIType.HeadTip)
		{
			vector = GetHeroHeadPosition(heroEntity, vector);
		}
		RefreshDistance(vector, 0f, out var _);
		if (gameObject.activeSelf)
		{
			RefreshSelfPos(vector, canvasTrans);
		}
	}

	private static Vector3 GetHeroHeadPosition(HeroEntity heroEntity, Vector3 rootPosition)
	{
		if (heroEntity.model != null)
		{
			int unitId = IdUtility.GetUnitId(heroEntity.data);
			TDUnit value = ((unitId > 0) ? TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId) : default(TDUnit));
			if (value != null)
			{
				Transform transform = heroEntity.model.GetTransform(value.bloodBarNode);
				if (transform != null)
				{
					List<float> bloodBarPos = value.GetBloodBarPos();
					return transform.position + new Vector3(bloodBarPos.get_Item(0), (bloodBarPos.get_Item(1) > 0f) ? bloodBarPos.get_Item(1) : 1.65f, bloodBarPos.get_Item(2));
				}
			}
			Transform transform2 = heroEntity.model.GetTransform("TopHud");
			if (transform2 != null)
			{
				return transform2.position;
			}
		}
		return rootPosition + Vector3.up * 1.65f;
	}

	private void LateUpdate()
	{
		if (!autoUpdate || !(canvasTrans != null))
		{
			return;
		}
		EntityHandle entityHandle = this.entityHandle;
		if (entityHandle != null && entityHandle.entity != null && !this.entityHandle.entity.IsDataNull() && gameObject.activeSelf)
		{
			RefreshTargetPos(this.entityHandle, canvasTrans);
			if (_canvasGroup != null && _canvasGroup.alpha < 1f)
			{
				_canvasGroup.alpha = 1f;
			}
		}
	}

	private void RefreshSelfPos(Vector3 targetPos, RectTransform canvasTrans)
	{
		float width = canvasTrans.rect.width;
		float height = canvasTrans.rect.height;
		CheckRefreshScreenInfo(width, height);
		Transform transform = CameraManager.mainCamera.transform;
		Vector3 up = Vector3.up;
		Vector3 vector = targetPos - transform.position;
		Vector3 normalized = Vector3.ProjectOnPlane(targetPos - transform.position, up).normalized;
		Vector3 forward = transform.forward;
		Vector3 normalized2 = Vector3.ProjectOnPlane(forward, up).normalized;
		if (math.clamp(Vector3.Dot(normalized, normalized2), -1f, 1f) > 0f)
		{
			Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(targetPos);
			if (!JudgeIsOutScreen(vector2, m_JudgeWidth, m_JudgeHeight))
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTrans, vector2, CameraManager.uiCamera, out var localPoint);
				base.transform.localPosition = localPoint;
				if (m_DirectTrans.gameObject.activeSelf)
				{
					m_DirectTrans.gameObject.SetActive(value: false);
				}
				return;
			}
		}
		Vector3 up2 = transform.up;
		float x = transform.eulerAngles.x;
		Vector3 vector3;
		if (x > 89f && x <= 90f)
		{
			Vector3 normalized3 = Vector3.ProjectOnPlane(up2, up).normalized;
			vector3 = Vector3.Cross(normalized, normalized3);
		}
		else
		{
			vector3 = Vector3.Cross(normalized, normalized2);
		}
		Vector3 normalized4 = Vector3.ProjectOnPlane(vector - forward, forward).normalized;
		float num = math.acos(math.clamp(Vector3.Dot(up2, normalized4), -1f, 1f)) * (180f / MathF.PI);
		float x2 = math.tan(num * (MathF.PI / 180f));
		x2 = math.abs(x2);
		float num2 = m_JudgeWidth * m_JudgeHeight * math.sqrt(1f / (m_JudgeWidth * m_JudgeWidth + m_JudgeHeight * m_JudgeHeight * x2 * x2));
		float num3 = num2 * x2;
		if (num == 0f)
		{
			num2 = m_ShowHeight;
		}
		else if (num > 90f)
		{
			num2 = 0f - num2;
		}
		if (vector3.y > 0f)
		{
			num3 = 0f - num3;
		}
		num3 += (float)(Screen.width / 2);
		num2 += (float)(Screen.height / 2);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasTrans, new Vector2(num3, num2), CameraManager.uiCamera, out var localPoint2);
		base.transform.localPosition = localPoint2;
		if (!m_DirectTrans.gameObject.activeSelf)
		{
			m_DirectTrans.gameObject.SetActive(value: true);
		}
		Vector3 localEulerAngles = new Vector3(180f, 0f, num);
		if (vector3.y > 0f)
		{
			localEulerAngles.z = 0f - localEulerAngles.z;
		}
		m_DirectTrans.localEulerAngles = localEulerAngles;
	}

	private void RefreshDistance(Vector3 targetPos, float minDistance, out bool gameObjectShow, float deltaHeight = 0f)
	{
		gameObjectShow = false;
		if (EntityManager.ControllingEntity == null)
		{
			return;
		}
		Vector3 position = EntityManager.ControllingEntity.entity.data.GetPosition();
		float num = 0f;
		num = ((deltaHeight != 0f) ? Vector3.Distance(position, targetPos - new Vector3(0f, deltaHeight, 0f)) : Vector3.Distance(position, targetPos));
		if (minDistance > 0f && num < minDistance)
		{
			gameObject.SetActive(value: false);
			return;
		}
		if (!gameObject.activeSelf)
		{
			gameObjectShow = true;
			gameObject.SetActive(value: true);
		}
		int num2 = (int)math.floor(num);
		if (m_Distance != num2)
		{
			m_Distance = num2;
			m_Text.text = num2.ToString();
		}
	}

	private bool JudgeIsOutScreen(Vector3 screenPoint, float judgeWidth, float judgeHeight)
	{
		int num = initScreenWidth;
		int num2 = initScreenHeight;
		if (screenPoint.x > (float)num || screenPoint.x < 0f || screenPoint.y > (float)num2 || screenPoint.y < 0f)
		{
			return true;
		}
		float num3 = screenPoint.x - (float)(Screen.width / 2);
		float num4 = screenPoint.y - (float)(Screen.height / 2);
		return num3 * num3 / (judgeWidth * judgeWidth) + num4 * num4 / (judgeHeight * judgeHeight) > 1f;
	}
}
