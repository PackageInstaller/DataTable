using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CSnap.Gameplay;

public class UnityDebugToolService : IDebugToolService, IService
{
	public EServiceType ServiceType => World.GetServiceType("DebugToolService");

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	private Color TransferColor(DebugColor color)
	{
		return DebugTool.TransferColor(color);
	}

	public void DrawBox(float3 origin, float3 halfExtents, quaternion orientation, DebugColor color, float duration = -1f)
	{
	}

	public void DrawCircle(float3 start, float3 end, float radius, DebugColor color, float duration = 0f, bool depthTest = true)
	{
	}

	public void GLDrawCircle(float3 start, float3 end, float radius, DebugColor color, float duration = 0f, bool depthTest = true)
	{
	}

	public void DrawSphereGizmos(float3 center, float raidus, DebugColor color, float duration = 0f)
	{
	}

	public void DrawCapsule(float3 start, float3 end, float radius, DebugColor color, float duration = 0f, bool depthTest = true)
	{
	}

	public void DrawGizmosCapsule(float3 start, float3 end, float radius)
	{
	}

	public void DrawLine(float3 start, float3 end, DebugColor color, float duration = 0f, bool depthTest = true)
	{
	}

	public void DrawRay(float3 start, float3 dir, DebugColor color, float duration = 0f, bool depthTest = true)
	{
	}

	public void Initialize()
	{
	}

	public void Reset()
	{
	}

	public void Shutdown()
	{
	}

	public void BeginProfiler(string name)
	{
		Profiler.BeginSample(name);
	}

	public void EndProfiler()
	{
		Profiler.EndSample();
	}
}
