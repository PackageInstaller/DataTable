using UnityEngine;

namespace Azur.Gameplay.MapManager;

public struct CollectionTraceRoute
{
	public enum Kind : byte
	{
		SameMap,
		CrossMap,
		Blocked
	}

	public Kind kind;

	public int targetSceneId;

	public Vector3 anchorPos;

	public string message;
}
