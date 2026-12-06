using UnityEngine;

namespace GameLogic.UI;

public class UIModelDragRotate : MonoBehaviour
{
	public static float RotateSpeed = 0.05f;

	public static float RotateSpeedLimit = 2f;

	public Transform uiTrans_dragRoot;

	private void OnDrag(Vector2 delta)
	{
		if (!(uiTrans_dragRoot != null))
		{
			return;
		}
		Transform[] componentsInChildren = uiTrans_dragRoot.GetComponentsInChildren<Transform>();
		float num = 0.5f;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.name == "Appearance")
			{
				num = ((RotateSpeed * delta.x > RotateSpeedLimit || RotateSpeed * delta.x < 0f - RotateSpeedLimit) ? RotateSpeedLimit : (RotateSpeed * delta.x));
				num = ((RotateSpeed * delta.x < 0f && num == RotateSpeedLimit) ? (0f - num) : num);
				componentsInChildren[i].transform.Rotate(Vector3.up, 0f - num);
				break;
			}
		}
	}

	public void ResetRotate()
	{
		if (!(uiTrans_dragRoot != null))
		{
			return;
		}
		Transform[] componentsInChildren = uiTrans_dragRoot.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].gameObject.name == "Appearance")
			{
				componentsInChildren[i].transform.localRotation = Quaternion.identity;
				break;
			}
		}
	}

	private void OnPress(bool isPressed)
	{
	}
}
