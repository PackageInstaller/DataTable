using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldPlayable;

public class ItemControlComponent : AzurUnitComponentBase
{
	public ECommonUnitStateType itemStateType { get; private set; }

	internal override void OnInit()
	{
		if (m_Target is WorldUnit)
		{
			AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
			if (component != null)
			{
				component.InternalOnInstanceCreated -= OnInstanceCreated;
				component.InternalOnInstanceCreated += OnInstanceCreated;
			}
		}
	}

	protected override void OnDispose()
	{
		AzurUnitInstanceComponentBase component = m_Target.GetComponent<AzurUnitInstanceComponentBase>();
		if (component != null)
		{
			component.InternalOnInstanceCreated -= OnInstanceCreated;
		}
		ChangeItemState(ECommonUnitStateType.Init);
		base.OnDispose();
	}

	private void OnInstanceCreated(AzurUnitInstanceComponentBase obj)
	{
		if (belongObject?.belongUnit != null)
		{
			ECommonUnitStateType stateType = (belongObject.StateComplete ? ECommonUnitStateType.Complete : ECommonUnitStateType.Init);
			ChangeItemState(stateType);
		}
	}

	public virtual void ChangeItemState(ECommonUnitStateType stateType, bool immediately = false)
	{
		if (itemStateType != stateType)
		{
			itemStateType = stateType;
			if (m_Target is WorldUnit worldUnit && EntityManager.GetEntity(worldUnit.TryGetEntityId()).entity is WorldEntity { isAlive: not false } worldEntity && (bool)worldEntity.worldData.WorldItemContrl)
			{
				worldEntity.worldData.WorldItemContrl.SwitchState(stateType, immediately);
			}
		}
	}
}
