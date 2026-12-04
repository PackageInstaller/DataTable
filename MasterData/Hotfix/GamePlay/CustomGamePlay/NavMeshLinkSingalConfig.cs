using System;
using CSnap.Math;
using CustomGamePlay.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class NavMeshLinkSingalConfig
{
	public Seliz_float3 Position;

	public Seliz_float3 Rotation;

	public Seliz_float3 Scale;

	public int AgentTypeID;

	public Seliz_float3 StartPoint;

	public Seliz_float3 EndPoint;

	public float Width;

	public int CostModifier;

	public bool Bidirectional;

	public bool AutoUpdate;

	public int Area;

	public NavMeshLinkSingalConfig()
	{
	}

	public NavMeshLinkSingalConfig(Seliz_float3 position, Seliz_float3 rotation, Seliz_float3 scale, int agentTypeID, Seliz_float3 startPoint, Seliz_float3 endPoint, float width, int costModifier, bool bidirectional, bool autoUpdate, int area)
	{
		Position = position;
		Rotation = rotation;
		Scale = scale;
		AgentTypeID = agentTypeID;
		StartPoint = startPoint;
		EndPoint = endPoint;
		Width = width;
		CostModifier = costModifier;
		Bidirectional = bidirectional;
		AutoUpdate = autoUpdate;
		Area = area;
	}

	private Matrix4x4 GetTrsformMaxtrix()
	{
		Vector3 pos = Position.ToFloat3().ToVector3();
		Quaternion q = Quaternion.Euler(Rotation.ToFloat3().ToVector3());
		Vector3 s = Scale.ToFloat3().ToVector3();
		return Matrix4x4.TRS(pos, q, s);
	}

	private float3 GetWorldPosition(Vector3 point)
	{
		return GetTrsformMaxtrix().MultiplyPoint(point).ToFloat3();
	}

	public float3 GetWorldStartPoint()
	{
		Vector3 point = StartPoint.ToFloat3().ToVector3();
		return GetWorldPosition(point);
	}

	public float3 GetWorldEndPoint()
	{
		Vector3 point = EndPoint.ToFloat3().ToVector3();
		return GetWorldPosition(point);
	}
}
