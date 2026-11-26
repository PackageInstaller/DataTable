using System;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Modules.Otaku;

public class OtakuHangTarget : MonoBehaviour
{
	public Transform playerTrans;

	public OtakuFurniture furniturePlane;

	public OtakuSurfaceType surfaceType;

	public float rotation;

	public float distance = 2f;

	public float height;

	public float surfaceValidateDistance = 2f;

	private OtakuSurface currTargetSurface;

	private Vector2 currTargetPosition = Vector2.zero;

	private bool inRange;

	private bool coverValid;

	private void OnDrawGizmos()
	{
		if (!Application.isPlaying)
		{
			Update();
		}
	}

	public bool IsInRange()
	{
		return inRange;
	}

	public void GetHangInfo(out int surfaceId, out Vector2 position)
	{
		surfaceId = currTargetSurface.surfaceId;
		position = currTargetPosition;
	}

	private void Update()
	{
		if ((bool)playerTrans)
		{
			base.transform.position = playerTrans.position + playerTrans.rotation * Vector3.forward * distance + Vector3.up * height;
		}
		OtakuSurface otakuSurface = null;
		Vector2 vector = Vector2.one;
		int num = int.MaxValue;
		foreach (OtakuSurface item in OtakuSurface.allSurface)
		{
			if (item.surfaceType == surfaceType && (!playerTrans || !(item.transform.InverseTransformPoint(playerTrans.position + Vector3.up).y < 0f)))
			{
				Vector3 vector2 = item.transform.InverseTransformPoint(base.transform.position);
				if (vector2.x > (0f - item.length) / 2f && vector2.x < item.length / 2f && vector2.z > (0f - item.width) / 2f && vector2.z < item.width / 2f && vector2.y < (float)num && vector2.y < surfaceValidateDistance)
				{
					otakuSurface = item;
					vector = new Vector2(vector2.x, vector2.z);
				}
			}
		}
		currTargetSurface = otakuSurface;
		currTargetPosition = vector;
		if ((bool)furniturePlane)
		{
			Transform transform = furniturePlane.transform;
			if (otakuSurface == null)
			{
				transform.SetParent(base.transform);
				transform.Reset();
				transform.localRotation = Quaternion.Euler(0f, rotation, 0f);
				furniturePlane.showView = false;
				inRange = false;
			}
			else
			{
				transform.SetParent(otakuSurface.transform);
				transform.localPosition = new Vector3(vector.x, 0f, vector.y);
				transform.localRotation = Quaternion.Euler(0f, rotation, 0f);
				furniturePlane.showView = true;
				double num2 = (double)furniturePlane.width * Math.Sin(rotation) + (double)furniturePlane.length * Math.Cos(rotation);
				double num3 = (double)furniturePlane.width * Math.Cos(rotation) + (double)furniturePlane.length * Math.Sin(rotation);
				inRange = (double)vector.x - num2 / 2.0 > (double)((0f - otakuSurface.length) / 2f) && (double)vector.x + num2 / 2.0 < (double)(otakuSurface.length / 2f) && (double)vector.y - num3 / 2.0 > (double)((0f - otakuSurface.width) / 2f) && (double)vector.y + num3 / 2.0 < (double)(otakuSurface.width / 2f);
				furniturePlane.showViewColor = (inRange ? Color.green : Color.red);
				furniturePlane.RefreshShowView();
			}
		}
	}
}
