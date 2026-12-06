using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BattleEdit_CameraCtrl : HotBehaviour
{
	private float dragSpeed = 0.01f;

	private void OnEnable()
	{
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Combine(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
	}

	private void OnDisable()
	{
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Remove(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		if (Input.GetMouseButton(1) && BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			Rotate(eventData.delta * 0.1f);
		}
		else if (!BattleEditScene.inst.isMultiSelect && !BattleEditScene.inst.mouseDownOnUnit)
		{
			Vector2 delta = eventData.delta;
			float f = GameCamera.inst.transform.localEulerAngles.y / 180f * (float)Math.PI;
			float x = Mathf.Cos(f) * delta.x + Mathf.Sin(f) * delta.y;
			float z = (0f - Mathf.Sin(f)) * delta.x + Mathf.Cos(f) * delta.y;
			GameCamera.inst.transform.position -= new Vector3(x, 0f, z) * dragSpeed;
		}
	}

	public static void LookAt(GridVector grid)
	{
		Vector3 vector = MapGridLayout.inst.ToWorldPos(grid);
		Transform transform = GameCamera.inst.transform;
		float x = transform.localEulerAngles.x;
		float y = transform.localPosition.y;
		float num = y / Mathf.Sin(x / 180f * (float)Math.PI);
		float z = vector.z - Mathf.Sqrt(num * num - y * y);
		Vector3 position = new Vector3(vector.x, y, z);
		transform.position = position;
	}

	public static void Rotate(Vector2 delta)
	{
		GameCamera.inst.transform.localEulerAngles += new Vector3(0f - delta.y, delta.x, 0f);
	}
}
