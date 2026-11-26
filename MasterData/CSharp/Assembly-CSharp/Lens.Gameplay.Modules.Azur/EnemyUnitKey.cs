using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur;

public struct EnemyUnitKey
{
	public FightObjType ObjType;

	public int ObjID;

	public int ObjIndex;

	public override string ToString()
	{
		return $"{ObjType}-{ObjID}-{ObjIndex}";
	}
}
