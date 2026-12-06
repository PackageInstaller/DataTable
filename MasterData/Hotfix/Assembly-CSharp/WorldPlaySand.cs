using Framework.Helper;
using Framework.Signal;
using GameLogic;
using UnityEngine;

public class WorldPlaySand : WorldMarkerArray
{
	public static WorldPlaySand Current { get; private set; }

	public bool InBox(Character character)
	{
		Transform transform = base.transform;
		Vector3 rhs = transform.rotation * Vector3.forward;
		Vector3 lhs = character.Position - transform.position;
		lhs.y = 0f;
		return Vector3.Dot(lhs, rhs) > 0f;
	}

	public WorldMarker GetMarker(int index)
	{
		if (array.Length != 0)
		{
			return array[index % array.Length];
		}
		return null;
	}

	private void OnEnable()
	{
		Current = this;
		Singleton<SignalManager>.Get().Find<Signal_World__PlaySandEnter>()?.Invoke();
	}

	private void OnDisable()
	{
		Singleton<SignalManager>.Get().Find<Signal_World__PlaySandExit>()?.Invoke();
		Current = null;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawLine(transform.position, transform.position + transform.rotation * Vector3.forward * 5f);
		Gizmos.color = Color.red;
		Gizmos.DrawLine(transform.position, transform.position - transform.rotation * Vector3.forward * 5f);
	}
}
