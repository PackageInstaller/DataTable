using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct AbilityPointTargetPreEventParam
{
	[Header("预览特效")]
	public int PreVfxId;

	[Header("特效偏移(x沿角色朝向)")]
	public float3 VfxOffset;

	[Header("特效旋转")]
	public float3 VfxRotate;

	[Header("特效大小")]
	public float3 VfxScale;

	[Header("连线特效")]
	public int LineVfxId;

	[Header("连线起点socket")]
	public string LineVfxSocket;

	[Header("连线起点偏移(socket局部坐标系)")]
	public float3 LineVfxSocketBias;

	[Header("最大距离(xz平面)")]
	public float maxDistance;

	[Header("最小距离(xz平面)")]
	public float minDistance;

	[Header("默认距离(xz平面)")]
	public float defaultDistance;

	[Header("最大距离时仰角度数")]
	public float maxUpPitchDegree;

	[Header("最小距离时俯角度数")]
	public float maxDownPitchDegree;

	[Header("选点碰撞半径")]
	public float targetColliderRadius;

	[Header("目标过滤器")]
	public int targetFilterId;
}
