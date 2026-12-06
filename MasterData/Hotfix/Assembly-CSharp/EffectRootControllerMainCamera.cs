using System;
using UnityEngine;

public class EffectRootControllerMainCamera : MonoBehaviour
{
	private Camera NKAPEHMHMDB;

	public float scale = 1f;

	public void Awake()
	{
		NKAPEHMHMDB = transform.parent.GetComponent<Camera>();
		transform.localPosition = new Vector3(0f, 0f, 1f);
	}

	public void Update()
	{
		if (NKAPEHMHMDB == null)
		{
			NKAPEHMHMDB = NKKIJGDCLGA.NKAPEHMHMDB;
		}
		if (NKAPEHMHMDB != null)
		{
			float num = Mathf.Tan(NKAPEHMHMDB.fieldOfView * 0.5f * ((float)Math.PI / 180f)) * 2f * scale;
			float x = num * NKAPEHMHMDB.aspect;
			transform.localScale = new Vector3(x, num, 1f);
		}
	}
}
