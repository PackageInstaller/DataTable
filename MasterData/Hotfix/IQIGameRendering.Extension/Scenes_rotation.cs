using System;
using UnityEngine;

[AddComponentMenu("Custom/Scenes_rotation")]
public class Scenes_rotation : MonoBehaviour
{
	[Header("旋转轴开关")]
	[Tooltip("是否启用X轴旋转")]
	public bool enableX;

	[Tooltip("是否启用Y轴旋转")]
	public bool enableY;

	[Tooltip("是否启用Z轴旋转")]
	public bool enableZ;

	[Header("X轴旋转参数")]
	[Tooltip("X轴旋转速度（值越大摆动越快）")]
	public float xSpeed = 1f;

	[Tooltip("X轴旋转最小角度")]
	public float xMinAngle;

	[Tooltip("X轴旋转最大角度")]
	public float xMaxAngle = 90f;

	[Tooltip("X轴起始角度偏移（0-360，不同值让起始位置不同）")]
	public float xStartOffset;

	[Header("Y轴旋转参数")]
	[Tooltip("Y轴旋转速度（值越大摆动越快）")]
	public float ySpeed = 1f;

	[Tooltip("Y轴旋转最小角度")]
	public float yMinAngle;

	[Tooltip("Y轴旋转最大角度")]
	public float yMaxAngle = 90f;

	[Tooltip("Y轴起始角度偏移（0-360，不同值让起始位置不同）")]
	public float yStartOffset;

	[Header("Z轴旋转参数")]
	[Tooltip("Z轴旋转速度（值越大摆动越快）")]
	public float zSpeed = 1f;

	[Tooltip("Z轴旋转最小角度")]
	public float zMinAngle;

	[Tooltip("Z轴旋转最大角度")]
	public float zMaxAngle = 90f;

	[Tooltip("Z轴起始角度偏移（0-360，不同值让起始位置不同）")]
	public float zStartOffset;

	private Vector3 initialEulerAngles;

	private void Start()
	{
		initialEulerAngles = transform.eulerAngles;
	}

	private void Update()
	{
		float x = initialEulerAngles.x + GetSwingAngle(enableX, xSpeed, xMinAngle, xMaxAngle, xStartOffset);
		float y = initialEulerAngles.y + GetSwingAngle(enableY, ySpeed, yMinAngle, yMaxAngle, yStartOffset);
		float z = initialEulerAngles.z + GetSwingAngle(enableZ, zSpeed, zMinAngle, zMaxAngle, zStartOffset);
		transform.eulerAngles = new Vector3(x, y, z);
	}

	private float GetSwingAngle(bool isEnable, float speed, float minAngle, float maxAngle, float startOffset)
	{
		if (!isEnable)
		{
			return 0f;
		}
		float num = startOffset * ((float)Math.PI / 180f);
		float t = (Mathf.Sin(Time.time * speed + num) + 1f) / 2f;
		return Mathf.Lerp(minAngle, maxAngle, t);
	}
}
