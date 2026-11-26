using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PhotoInViewGizmoDrawer : MonoBehaviour
{
	[Header("总开关：勾选后才绘制入镜判定辅助线")]
	public bool drawInViewGizmo;

	[Header("是否绘制判定区域框(21:9截头锥体+近远距离面)")]
	public bool drawJudgeRegion = true;

	[Header("是否绘制每个英雄的头部点与连线")]
	public bool drawHeroes = true;

	[Header("判定框宽高比(如 21:9 = 2.333)")]
	public float judgeAspect = 2.3333333f;

	[Header("横向检测比例(0~1)")]
	[Range(0f, 1f)]
	public float horizontalRatio = 0.8f;

	[Header("纵向检测比例(0~1)")]
	[Range(0f, 1f)]
	public float verticalRatio = 1f;

	[Header("入镜最近距离(米)")]
	public float minDistance;

	[Header("入镜最远距离(米)")]
	public float maxDistance = 50f;

	[Header("是否做遮挡检测")]
	public bool checkOcclusion = true;

	private static readonly Color s_gizmoPass = Color.green;

	private static readonly Color s_gizmoOutOfDist = Color.yellow;

	private static readonly Color s_gizmoBehindCam = Color.gray;

	private static readonly Color s_gizmoOutOfFrame = new Color(1f, 0.5f, 0f);

	private static readonly Color s_gizmoOccluded = Color.red;

	private static readonly Color s_gizmoNearPlane = Color.cyan;

	private static readonly Color s_gizmoFarPlane = Color.blue;

	public PhotoPlayManager owner => AzurWorld.photoMgr;

	private PhotoPlayManager.PhotoViewJudgeConfig BuildConfig()
	{
		return new PhotoPlayManager.PhotoViewJudgeConfig
		{
			judgeAspect = judgeAspect,
			horizontalRatio = horizontalRatio,
			verticalRatio = verticalRatio,
			minDistance = minDistance,
			maxDistance = maxDistance,
			checkOcclusion = checkOcclusion
		};
	}

	private void OnDrawGizmos()
	{
		if (!drawInViewGizmo || !Application.isPlaying || owner == null)
		{
			return;
		}
		Camera mainCamera = CameraManager.mainCamera;
		if (!(mainCamera == null))
		{
			PhotoPlayManager.PhotoViewJudgeConfig cfg = BuildConfig();
			if (drawJudgeRegion)
			{
				DrawJudgeRegion(cfg, mainCamera);
			}
			if (drawHeroes)
			{
				DrawHeroes(cfg, mainCamera);
			}
		}
	}

	private static Color GetResultColor(PhotoPlayManager.EInViewResult result)
	{
		return result switch
		{
			PhotoPlayManager.EInViewResult.Pass => s_gizmoPass, 
			PhotoPlayManager.EInViewResult.OutOfDistance => s_gizmoOutOfDist, 
			PhotoPlayManager.EInViewResult.BehindCamera => s_gizmoBehindCam, 
			PhotoPlayManager.EInViewResult.OutOfFrame => s_gizmoOutOfFrame, 
			PhotoPlayManager.EInViewResult.Occluded => s_gizmoOccluded, 
			_ => Color.white, 
		};
	}

	private void DrawHeroes(PhotoPlayManager.PhotoViewJudgeConfig cfg, Camera camera)
	{
		Vector3 position = camera.transform.position;
		foreach (KeyValuePair<ulong, EntityHandle> item in owner.heroDict)
		{
			EntityHandle value = item.Value;
			if (value == null || !value.IsValid())
			{
				continue;
			}
			HeroEntity entity = value.GetEntity<HeroEntity>();
			if (entity != null)
			{
				PhotoPlayManager.EInViewResult eInViewResult = owner.EvaluateHeroHeadInView(entity, cfg, out var headPos);
				if (eInViewResult != PhotoPlayManager.EInViewResult.InvalidModel)
				{
					Gizmos.color = GetResultColor(eInViewResult);
					Gizmos.DrawSphere(headPos, 0.1f);
					Gizmos.DrawLine(headPos, position);
				}
			}
		}
	}

	private void DrawJudgeRegion(PhotoPlayManager.PhotoViewJudgeConfig cfg, Camera camera)
	{
		PhotoPlayManager.CalcAllowHalfSize(camera, cfg, out var allowHalfW, out var allowHalfH);
		float x = 0.5f - allowHalfW;
		float x2 = 0.5f + allowHalfW;
		float y = 0.5f - allowHalfH;
		float y2 = 0.5f + allowHalfH;
		float num = Mathf.Max(cfg.minDistance, 0.01f);
		float z = Mathf.Max(cfg.maxDistance, num + 0.01f);
		Vector3 vector = camera.ViewportToWorldPoint(new Vector3(x, y, num));
		Vector3 vector2 = camera.ViewportToWorldPoint(new Vector3(x2, y, num));
		Vector3 vector3 = camera.ViewportToWorldPoint(new Vector3(x2, y2, num));
		Vector3 vector4 = camera.ViewportToWorldPoint(new Vector3(x, y2, num));
		Vector3 vector5 = camera.ViewportToWorldPoint(new Vector3(x, y, z));
		Vector3 vector6 = camera.ViewportToWorldPoint(new Vector3(x2, y, z));
		Vector3 vector7 = camera.ViewportToWorldPoint(new Vector3(x2, y2, z));
		Vector3 vector8 = camera.ViewportToWorldPoint(new Vector3(x, y2, z));
		Gizmos.color = s_gizmoNearPlane;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector2, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector);
		Gizmos.color = s_gizmoFarPlane;
		Gizmos.DrawLine(vector5, vector6);
		Gizmos.DrawLine(vector6, vector7);
		Gizmos.DrawLine(vector7, vector8);
		Gizmos.DrawLine(vector8, vector5);
		Gizmos.color = s_gizmoNearPlane;
		Gizmos.DrawLine(vector, vector5);
		Gizmos.DrawLine(vector2, vector6);
		Gizmos.DrawLine(vector3, vector7);
		Gizmos.DrawLine(vector4, vector8);
	}
}
