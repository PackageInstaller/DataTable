using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.CommonUnitState;
using Lens.Gameplay.Modules.Azur.Playable;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class ChangeUnitStateAction : WorldInteractActionBase
{
	private string m_PlayerName;

	private ECommonUnitStateType m_StateType;

	private int m_GoodsId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_GoodsId = 0;
		string[] array = Data.overrideParam.Split(',');
		int.TryParse(array[0], out var result);
		m_StateType = (ECommonUnitStateType)result;
		if (array.Length > 1 && int.TryParse(array[1], out var result2))
		{
			interact.Data.playAnimation = result2 >= 1;
		}
		if (array.Length > 2)
		{
			int.TryParse(array[2], out m_GoodsId);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (inRange)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity == null)
			{
				return false;
			}
			if (PlayableUnitHelper.GetEntityPlayableObject(worldEntity, out var playableObject))
			{
				LogicStateComponent component = playableObject.GetComponent<LogicStateComponent>();
				if (component != null)
				{
					return component.GetCurrentStateType() != m_StateType;
				}
			}
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			if (m_GoodsId > 0)
			{
				WorldAdapter.ShowItemRepairUI(m_GoodsId, null, null, OnRepairSuccessCallBack, OnRepairCancelCallBack);
			}
			else
			{
				SwitchState();
			}
		}
	}

	private void OnRepairSuccessCallBack()
	{
		SwitchState();
	}

	private void OnRepairCancelCallBack()
	{
	}

	private void SwitchState()
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null && PlayableUnitHelper.GetEntityPlayableObject(worldEntity, out var playableObject))
		{
			playableObject.GetComponent<LogicStateComponent>()?.ChangeUnitState(m_StateType);
		}
	}
}
