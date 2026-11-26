using Unity.Mathematics;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public struct FarmOneStrokeCellInit
{
	public int2 grid;

	public string tag;

	public EFarmFieldType fieldType;

	public bool blocked;

	public bool sowable;
}
