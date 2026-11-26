using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class SkillCastNotificationBlock : MonoBehaviour, IBlock, ITransmit
{
	public SkillCastNotificationComponent[] components;

	void IBlock.Initialize()
	{
	}

	void IBlock.OnStart()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.OnCastPetUltra)
		{
			return;
		}
		SkillCastNotificationArgs obj = args as SkillCastNotificationArgs;
		Entity unit = obj.unit;
		SkillProperty.Skill skill = obj.skill;
		if (unit == null || skill == null)
		{
			return;
		}
		SkillCastNotificationComponent[] array = components;
		foreach (SkillCastNotificationComponent skillCastNotificationComponent in array)
		{
			if (skillCastNotificationComponent.unit == null || skillCastNotificationComponent.unit == unit)
			{
				break;
			}
		}
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
	}

	void IBlock.OnReset()
	{
	}

	void IBlock.Dispose()
	{
	}
}
