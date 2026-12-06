using System;
using UnityEngine;

namespace Pathfinding;

[RequireComponent(typeof(Collider))]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_dynamic_grid_obstacle.php")]
public class DynamicGridObstacle : GraphModifier
{
	private Collider coll;

	private Transform tr;

	public float updateError = 1f;

	public float checkTime = 0.2f;

	private Bounds prevBounds;

	private Quaternion prevRotation;

	private bool prevEnabled;

	private float lastCheckTime = -9999f;

	protected override void Awake()
	{
		base.Awake();
		coll = GetComponent<Collider>();
		tr = transform;
		if (coll == null)
		{
			throw new Exception("A collider must be attached to the GameObject for the DynamicGridObstacle to work");
		}
		prevBounds = coll.bounds;
		prevRotation = tr.rotation;
		prevEnabled = false;
	}

	public override void OnPostScan()
	{
		prevEnabled = coll.enabled;
	}

	private void Update()
	{
		if (!coll)
		{
			Debug.LogError("Removed collider from DynamicGridObstacle", this);
			enabled = false;
		}
		else
		{
			if (AstarPath.active == null || AstarPath.active.isScanning || Time.realtimeSinceStartup - lastCheckTime < checkTime || !Application.isPlaying)
			{
				return;
			}
			lastCheckTime = Time.realtimeSinceStartup;
			if (coll.enabled)
			{
				Bounds bounds = coll.bounds;
				Quaternion rotation = tr.rotation;
				Vector3 vector = prevBounds.min - bounds.min;
				Vector3 vector2 = prevBounds.max - bounds.max;
				float num = bounds.extents.magnitude * Quaternion.Angle(prevRotation, rotation) * (MathF.PI / 180f);
				if (vector.sqrMagnitude > updateError * updateError || vector2.sqrMagnitude > updateError * updateError || num > updateError || !prevEnabled)
				{
					DoUpdateGraphs();
				}
			}
			else if (prevEnabled)
			{
				DoUpdateGraphs();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (AstarPath.active != null && Application.isPlaying)
		{
			GraphUpdateObject ob = new GraphUpdateObject(prevBounds);
			AstarPath.active.UpdateGraphs(ob);
		}
	}

	public void DoUpdateGraphs()
	{
		if (coll == null)
		{
			return;
		}
		if (!coll.enabled)
		{
			AstarPath.active.UpdateGraphs(prevBounds);
		}
		else
		{
			Bounds bounds = coll.bounds;
			Bounds bounds2 = bounds;
			bounds2.Encapsulate(prevBounds);
			if (BoundsVolume(bounds2) < BoundsVolume(bounds) + BoundsVolume(prevBounds))
			{
				AstarPath.active.UpdateGraphs(bounds2);
			}
			else
			{
				AstarPath.active.UpdateGraphs(prevBounds);
				AstarPath.active.UpdateGraphs(bounds);
			}
			prevBounds = bounds;
		}
		prevEnabled = coll.enabled;
		prevRotation = tr.rotation;
		lastCheckTime = Time.realtimeSinceStartup;
	}

	private static float BoundsVolume(Bounds b)
	{
		return Math.Abs(b.size.x * b.size.y * b.size.z);
	}
}
