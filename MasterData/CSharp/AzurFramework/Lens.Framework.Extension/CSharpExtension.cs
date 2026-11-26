using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Azur;

namespace Lens.Framework.Extension;

public static class CSharpExtension
{
	[MethodImpl((MethodImplOptions)256)]
	public static bool IsNull(this object obj)
	{
		return obj == null;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static bool IsNull(this Object obj)
	{
		return !obj;
	}

	public static void SingleLayerTrans(this Camera camera, int layerID, bool isShow)
	{
		if (isShow)
		{
			camera.cullingMask |= 1 << layerID;
		}
		else
		{
			camera.cullingMask &= ~(1 << layerID);
		}
	}

	public static bool ScreenPointToRaycast(this Camera camera, Vector2 pos, out RaycastHit hit)
	{
		return Physics.Raycast(camera.ScreenPointToRay(pos), out hit);
	}

	public static bool ScreenRaycastByLayer(this Camera camera, Vector2 screenPos, string layerName, out RaycastHit hit, float maxDistance = 9999f)
	{
		int num = LayerMask.NameToLayer(layerName);
		return Physics.Raycast(camera.ScreenPointToRay(screenPos), out hit, maxDistance, 1 << num);
	}

	public static bool ScreenRaycastByLayers(this Camera camera, Vector2 screenPos, string[] layerNames, out RaycastHit hit, float maxDistance = 9999f, bool ignoreTrigger = false)
	{
		int mask = LayerMask.GetMask(layerNames);
		Ray ray = camera.ScreenPointToRay(screenPos);
		QueryTriggerInteraction queryTriggerInteraction = (ignoreTrigger ? QueryTriggerInteraction.Ignore : QueryTriggerInteraction.UseGlobal);
		return Physics.Raycast(ray, out hit, maxDistance, mask, queryTriggerInteraction);
	}

	public static RaycastHit[] ScreenRaycastAllByLayer(this Camera camera, Vector2 screenPos, string[] layerNames, float maxDistance = 9999f, bool ignoreTrigger = false)
	{
		int mask = LayerMask.GetMask(layerNames);
		Ray ray = camera.ScreenPointToRay(screenPos);
		QueryTriggerInteraction queryTriggerInteraction = (ignoreTrigger ? QueryTriggerInteraction.Ignore : QueryTriggerInteraction.UseGlobal);
		return Physics.RaycastAll(ray, maxDistance, mask, queryTriggerInteraction);
	}

	public static int ScreenRaycastAll(this Camera camera, RaycastHit[] hits, Vector2 screenPos, string[] layerNames, float maxDistance = 9999f)
	{
		int mask = LayerMask.GetMask(layerNames);
		return Physics.RaycastNonAlloc(camera.ScreenPointToRay(screenPos), hits, maxDistance, mask);
	}

	public static Ray Screen2DPointToRay(this Camera camera, Vector2 pos)
	{
		return camera.ScreenPointToRay(pos);
	}

	public static bool IsPointToPointBlock(this Transform trans, Vector3 endPos, GameObject go)
	{
		float maxDistance = Vector3.Distance(trans.position, endPos) + 0.1f;
		Vector3 direction = endPos - trans.position;
		RaycastHit[] array = new RaycastHit[8];
		Physics.RaycastNonAlloc(trans.position, direction, array, maxDistance);
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			if (raycastHit.collider == null)
			{
				return false;
			}
			if (!raycastHit.collider.isTrigger && !raycastHit.collider.gameObject.Equals(go) && !raycastHit.collider.gameObject.transform.IsChildOf(go.transform))
			{
				return true;
			}
		}
		return false;
	}

	public static void ResetTarget(this CinemachineVirtualCamera virCamera, Transform target = null)
	{
		virCamera.LookAt = target;
		virCamera.Follow = target;
	}

	public static bool ScreenPointToLocalPointInRectangle(this Camera camera, RectTransform rectTrans, float sX, float sY, out float x, out float y)
	{
		Vector2 screenPoint = new Vector2(sX, sY);
		bool result = RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTrans, screenPoint, camera, out var localPoint);
		x = localPoint.x;
		y = localPoint.y;
		return result;
	}

	public static void Capture(this Camera camera, RenderTexture _target, bool _capture3D, bool _linear, UnityAction _onCapture)
	{
		UniversalRenderPipeline.CaptureFrame(camera, _target, _capture3D, _linear, _onCapture, _ignoreTop: false, _enableTemporalAA: true, _enableUpscale: true);
	}
}
