using Lens.Framework;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroCatchProperty : IClass
{
	public bool hasStartCatch;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public HeroCatchState heroCatchState { get; private set; }

	public EPetCatchResultType petCatchResultType { get; private set; }

	public EntityHandle curCatchMonster { get; private set; }

	public void OnReset()
	{
		curCatchMonster = null;
		heroCatchState = HeroCatchState.None;
		hasStartCatch = false;
	}

	public void SetCatchResultType(EPetCatchResultType resultType)
	{
		petCatchResultType = resultType;
	}

	public void SetStartCatchFlag(bool startCatch)
	{
		hasStartCatch = startCatch;
	}

	public void SetCurCatchState(HeroCatchState _heroCatchState)
	{
		heroCatchState = _heroCatchState;
	}

	public void SetCurCatchTarget(EntityHandle _monsterEntity)
	{
		curCatchMonster = _monsterEntity;
	}
}
