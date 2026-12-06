using UnityEngine;

[ExecuteInEditMode]
public class MapBGMPoint : HotBehaviour
{
	public string soundsPath;

	public float radius;

	private void Start()
	{
	}

	public override void Update()
	{
		Common.DebugDrawCircle(transform.position, radius, Color.yellow);
	}
}
