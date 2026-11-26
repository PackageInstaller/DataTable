using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class ElevatorNotRepairedStateBehavior : IAzurUnitStateBehavior, IClass
{
	private WorldUnit m_Unit;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		m_Unit = null;
	}

	public void Init(WorldUnit unit)
	{
		m_Unit = unit;
	}

	public void OnEnterState()
	{
		WorldItemStateDriverHelper.TryGetWorldItemController(m_Unit)?.Play(null, "未修复");
	}

	public void OnUpdateState(float deltaTime)
	{
	}

	public void OnExitState()
	{
	}
}
