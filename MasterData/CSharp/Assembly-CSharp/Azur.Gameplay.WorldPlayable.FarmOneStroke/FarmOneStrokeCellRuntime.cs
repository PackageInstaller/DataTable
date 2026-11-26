using Unity.Mathematics;

namespace Azur.Gameplay.WorldPlayable.FarmOneStroke;

public sealed class FarmOneStrokeCellRuntime
{
	public int2 grid;

	public EFarmFieldType fieldType;

	public bool isStart;

	public bool isEnd;

	public bool blocked;

	public bool sowable;

	public EFarmNormalFieldState normalState;

	public EFarmFieldMarkState markState_cur;

	public EFarmFieldMarkState markState_pre;

	public bool isLegal;
}
