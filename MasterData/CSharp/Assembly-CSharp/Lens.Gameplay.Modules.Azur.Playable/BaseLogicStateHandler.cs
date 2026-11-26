using Lens.Framework;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.Playable;

public class BaseLogicStateHandler : IClass
{
	protected LogicStateComponent m_Owner;

	protected ECommonUnitStateType m_StateType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public LogicStateComponent Owner => m_Owner;

	public WorldEntity Entity => m_Owner.BelongObject.entity;

	public virtual void OnReset()
	{
		m_Owner = null;
	}

	public void Bind(LogicStateComponent owner)
	{
		m_Owner = owner;
	}

	public virtual void ChangeState(ECommonUnitStateType stateType, bool immediately = false)
	{
		m_StateType = stateType;
	}
}
