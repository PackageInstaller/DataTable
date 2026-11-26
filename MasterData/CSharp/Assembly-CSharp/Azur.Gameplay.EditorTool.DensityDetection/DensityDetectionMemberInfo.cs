using Lens.Gameplay.Modules.Azur;
using NativeTrees;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.DensityDetection;

public class DensityDetectionMemberInfo
{
	public int ID;

	public int Index;

	public Vector3 Position;

	public EDensityDetectionObjType ObjType;

	public int Cost;

	public bool IsSkip;

	public bool IsWarning;

	public ETimePeriod TimePeriod;

	public DensityDetectionMemberIndex IndexInfo => new DensityDetectionMemberIndex
	{
		ID = ID,
		Index = Index
	};

	public Vector2 Position2D => new Vector2(Position.x, Position.z);

	public AABB2D Bounds => new AABB2D(Position2D, Position2D);

	public void Reset()
	{
	}
}
