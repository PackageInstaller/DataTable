using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;

namespace com.csnap.framework.Vehicle;

public class VehicleInputSystem : MonoUpdateSystemBase<Game>, IPreExecuteSystem, ISystem
{
	public VehicleInputSystem()
		: base((IMatcher)Matcher.AllOfTags(1022).AnyOfTags(28))
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
	}

	protected override void MonoUpdate(Entity entity, float deltaTime)
	{
		base.MonoUpdate(entity, deltaTime);
	}

	public void PreExecute()
	{
		GetWorld().GetService<IInputService>(EServiceType.Input);
		ClearMovementInput();
		PreExecuteMovementInput();
	}

	private void ClearMovementInput()
	{
		float2 zero = float2.zero;
		GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			entities[i].GetComponent<VehicleInputComponent, Game>().InputAxisMovement = zero;
		}
	}

	private void PreExecuteMovementInput()
	{
		float2 moveInputParam = GetWorld().GetService<IInputService>(EServiceType.Input).GetMoveInputParam(EInputParam.kMovementInput);
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		for (int i = 0; i < entities.Length; i++)
		{
			entities[i].GetComponent<VehicleInputComponent, Game>().InputAxisMovement = moveInputParam;
		}
	}
}
