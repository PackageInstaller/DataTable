using System;
using UnityEngine;

[ExecuteAlways]
public class QuadFillCamera : MonoBehaviour
{
	public Camera targetCamera;

	public float distanceFromCamera = 1f;

	private void MEHEFCNIMNG()
	{
		if (!(targetCamera == null))
		{
			transform.position = targetCamera.transform.position + targetCamera.transform.forward * distanceFromCamera;
			transform.rotation = targetCamera.transform.rotation;
			float num = 2f * distanceFromCamera * Mathf.Tan(targetCamera.fieldOfView * 0.5f * ((float)Math.PI / 180f));
			float x = num * targetCamera.aspect;
			transform.localScale = new Vector3(x, num, 1f);
		}
	}

	private void Update()
	{
		MEHEFCNIMNG();
	}
}
