using System;
using UnityEngine;
using UnityEngine.AI;

namespace RootMotion.Demos;

[Serializable]
public class Navigator
{
	public enum GOODCJDADJL
	{
		Idle,
		Seeking,
		OnPath
	}

	[Tooltip("Should this Navigator be actively seeking a path.")]
	public bool activeTargetSeeking;

	[Tooltip("Increase this value if the character starts running in a circle, not able to reach the corner because of a too large turning radius.")]
	public float cornerRadius = 0.5f;

	[Tooltip("Recalculate path if target position has moved by this distance from the position it was at when the path was originally calculated")]
	public float recalculateOnPathDistance = 1f;

	[Tooltip("Sample within this distance from sourcePosition.")]
	public float maxSampleDistance = 5f;

	[Tooltip("Interval of updating the path")]
	public float nextPathInterval = 3f;

	private Transform transform;

	private int cornerIndex;

	private Vector3[] corners = new Vector3[0];

	private NavMeshPath path;

	private Vector3 lastTargetPosition;

	private bool initiated;

	private float nextPathTime;

	public Vector3 normalizedDeltaPosition { get; private set; }

	public GOODCJDADJL state { get; private set; }

	public void Update(Vector3 AIKBEILBMJH)
	{
		if (!initiated)
		{
			Debug.LogError("Trying to update an uninitiated Navigator.");
			return;
		}
		switch (state)
		{
		case GOODCJDADJL.Seeking:
			normalizedDeltaPosition = Vector3.zero;
			if (path.status == NavMeshPathStatus.PathComplete)
			{
				corners = path.corners;
				cornerIndex = 0;
				if (corners.Length == 0)
				{
					Debug.LogWarning("Zero Corner Path", transform);
					OFCHJEBIIKP();
				}
				else
				{
					state = GOODCJDADJL.OnPath;
				}
			}
			if (path.status == NavMeshPathStatus.PathPartial)
			{
				Debug.LogWarning("Path Partial", transform);
			}
			if (path.status == NavMeshPathStatus.PathInvalid)
			{
				Debug.LogWarning("Path Invalid", transform);
			}
			break;
		case GOODCJDADJL.OnPath:
			if (activeTargetSeeking && Time.time > nextPathTime && IPCGLABKHDK(AIKBEILBMJH, lastTargetPosition) > recalculateOnPathDistance)
			{
				MIELPGNNDKD(AIKBEILBMJH);
			}
			else
			{
				if (cornerIndex >= corners.Length)
				{
					break;
				}
				Vector3 vector = corners[cornerIndex] - transform.position;
				vector.y = 0f;
				float magnitude = vector.magnitude;
				if (magnitude > 0f)
				{
					normalizedDeltaPosition = vector / vector.magnitude;
				}
				else
				{
					normalizedDeltaPosition = Vector3.zero;
				}
				if (magnitude < cornerRadius)
				{
					cornerIndex++;
					if (cornerIndex >= corners.Length)
					{
						OFCHJEBIIKP();
					}
				}
			}
			break;
		case GOODCJDADJL.Idle:
			if (activeTargetSeeking && Time.time > nextPathTime)
			{
				MIELPGNNDKD(AIKBEILBMJH);
			}
			break;
		}
	}

	private bool JICBBPKPFFC(Vector3 AIKBEILBMJH)
	{
		if (IPCGLABKHDK(transform.position, AIKBEILBMJH) < cornerRadius * 2f)
		{
			return false;
		}
		if (NavMesh.CalculatePath(transform.position, AIKBEILBMJH, -1, path))
		{
			return true;
		}
		NavMeshHit hit = default;
		if (NavMesh.SamplePosition(AIKBEILBMJH, out hit, maxSampleDistance, -1) && NavMesh.CalculatePath(transform.position, hit.position, -1, path))
		{
			return true;
		}
		return false;
	}

	public void EHFLFMAAHCL()
	{
		if (state == GOODCJDADJL.Idle)
		{
			Gizmos.color = Color.gray;
		}
		if (state == GOODCJDADJL.Seeking)
		{
			Gizmos.color = Color.red;
		}
		if (state == GOODCJDADJL.OnPath)
		{
			Gizmos.color = Color.green;
		}
		if (corners.Length != 0 && state == GOODCJDADJL.OnPath && cornerIndex == 0)
		{
			Gizmos.DrawLine(transform.position, corners[0]);
		}
		for (int i = 0; i < corners.Length; i++)
		{
			Gizmos.DrawSphere(corners[i], 0.1f);
		}
		if (corners.Length > 1)
		{
			for (int j = 0; j < corners.Length - 1; j++)
			{
				Gizmos.DrawLine(corners[j], corners[j + 1]);
			}
		}
		Gizmos.color = Color.white;
	}

	public void DIJEBFFMCGA(Transform PPJGFEAOAKE)
	{
		transform = PPJGFEAOAKE;
		path = new NavMeshPath();
		initiated = true;
		cornerIndex = 0;
		corners = new Vector3[0];
		state = GOODCJDADJL.Idle;
		lastTargetPosition = new Vector3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity);
	}

	private float IPCGLABKHDK(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE)
	{
		return Vector2.Distance(new Vector2(DHJCDCCAMOA.x, DHJCDCCAMOA.z), new Vector2(MMDAOCFNNBE.x, MMDAOCFNNBE.z));
	}

	private void MIELPGNNDKD(Vector3 AIKBEILBMJH)
	{
		if (JICBBPKPFFC(AIKBEILBMJH))
		{
			lastTargetPosition = AIKBEILBMJH;
			state = GOODCJDADJL.Seeking;
		}
		else
		{
			OFCHJEBIIKP();
		}
		nextPathTime = Time.time + nextPathInterval;
	}

	private void OFCHJEBIIKP()
	{
		state = GOODCJDADJL.Idle;
		normalizedDeltaPosition = Vector3.zero;
	}
}
