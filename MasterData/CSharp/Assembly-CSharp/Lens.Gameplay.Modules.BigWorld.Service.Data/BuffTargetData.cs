using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Service.Data;

internal struct BuffTargetData
{
	public ulong UUID;

	public int TargetIndex;

	public BuffOperator OP;

	public ulong OPTime;

	public ulong OPLocalTime;

	public uint BuffID;

	public uint ConfigID;

	public ulong BeginTime;

	public ulong DurationTime;

	public uint Layer;

	public uint TempID;

	public ulong attackerId;

	public ulong executorId;

	public ulong sourceId;

	public ulong creatorId;

	public uint skillId;

	public uint collisionType;

	public uint seed;

	public int[] randoms;
}
