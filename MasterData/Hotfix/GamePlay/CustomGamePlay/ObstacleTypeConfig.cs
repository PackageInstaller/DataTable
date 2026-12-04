using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct ObstacleTypeConfig
{
	[Header("障碍物高度")]
	public float Height;

	[Header("是否可翻越")]
	public bool IsVaultable;

	[Header("可翻越障碍物宽度(小于这个才可翻越)")]
	public float VaultalbeWidth;

	[HideInInspector]
	[Header("是否可攀爬")]
	public bool IsClimbable;
}
