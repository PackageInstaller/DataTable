using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class WorldDataPosPath : WorldDataObject
{
	public Color color = Color.red;

	private Vector3 m_direction = new Vector3(0f, 10f, 0f);

	public float raidus = 0.3f;

	public EWorldPosPathType funcType;

	public EWorldAreaType areaType;

	private Transform m_DirPos1;

	private Transform m_DirPos2;

	public int posPathGroup;

	public int posPathIndex;

	protected void OnDrawGizmos()
	{
	}
}
