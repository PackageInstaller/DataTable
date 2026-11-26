using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.PetBreak;

public class RemoveInvincibleBuffAction : EntityAction
{
	public EntityHandle heroEntity;

	public EntityHandle petEntity;

	public bool isFloatingGun;

	public bool m_isFinished;

	public override void OnEnter()
	{
		ulong uLongParameter = p_blackBoard.GetULongParameter("heroTemp10099Id");
		ulong uLongParameter2 = p_blackBoard.GetULongParameter("heroTemp10098Id");
		ulong uLongParameter3 = p_blackBoard.GetULongParameter("heroTemp10097Id");
		RemoveElement(heroEntity, uLongParameter);
		RemoveElement(heroEntity, uLongParameter2);
		RemoveElement(heroEntity, uLongParameter3);
		if (!isFloatingGun)
		{
			ulong uLongParameter4 = p_blackBoard.GetULongParameter("petTemp10099Id");
			ulong uLongParameter5 = p_blackBoard.GetULongParameter("petTemp10098Id");
			ulong uLongParameter6 = p_blackBoard.GetULongParameter("petTemp10097Id");
			RemoveElement(petEntity, uLongParameter4);
			RemoveElement(petEntity, uLongParameter5);
			RemoveElement(petEntity, uLongParameter6);
		}
		m_isFinished = false;
	}

	public void RemoveElement(EntityHandle entity, ulong uniqueId)
	{
		if (uniqueId == 0L || !entity.IsValid())
		{
			return;
		}
		using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
		filterElementTransmitArgs.uniqueId = uniqueId;
		entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
	}

	public override bool IsFinished()
	{
		return true;
	}

	public override void OnEnd()
	{
		base.OnEnd();
		m_isFinished = true;
	}

	public override void OnReset()
	{
		if (!m_isFinished && p_blackBoard != null)
		{
			ulong uLongParameter = p_blackBoard.GetULongParameter("heroTemp10099Id");
			ulong uLongParameter2 = p_blackBoard.GetULongParameter("heroTemp10098Id");
			ulong uLongParameter3 = p_blackBoard.GetULongParameter("heroTemp10097Id");
			RemoveElement(heroEntity, uLongParameter);
			RemoveElement(heroEntity, uLongParameter2);
			RemoveElement(heroEntity, uLongParameter3);
			if (!isFloatingGun)
			{
				ulong uLongParameter4 = p_blackBoard.GetULongParameter("petTemp10099Id");
				ulong uLongParameter5 = p_blackBoard.GetULongParameter("petTemp10098Id");
				ulong uLongParameter6 = p_blackBoard.GetULongParameter("petTemp10097Id");
				RemoveElement(petEntity, uLongParameter4);
				RemoveElement(petEntity, uLongParameter5);
				RemoveElement(petEntity, uLongParameter6);
			}
		}
		m_isFinished = false;
		base.OnReset();
	}
}
