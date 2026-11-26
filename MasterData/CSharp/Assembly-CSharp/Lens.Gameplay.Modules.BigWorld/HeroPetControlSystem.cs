using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class HeroPetControlSystem : ISystem, IClass, ITransmit
{
	private EntityHandle m_entity;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "HeroPetControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	void IClass.OnReset()
	{
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_entity.GetEntity<HeroEntity>().data.controlProperty.SetMovementDirectionType(EMovementDirectionType.AI);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if ((type != ETransmitType.SkillStart && type != ETransmitType.PetSkillStart) || !(args is SkillTransmitArgs { isPetPuzzle: false, direction: var direction, slot: 5 } skillTransmitArgs))
		{
			return;
		}
		EntityHandle petEntity = m_entity.GetEntity<HeroEntity>().data.petEntity;
		if (petEntity == null)
		{
			return;
		}
		m_entity.GetEntity<HeroEntity>().data.skillProperty.GetSkillBySlot(skillTransmitArgs.slot);
		using PetUltimateBehaviorArgs petUltimateBehaviorArgs = ClassManager.Get<PetUltimateBehaviorArgs>();
		petUltimateBehaviorArgs.behaviorType = EFluentBehaviorType.PetUltimate;
		petUltimateBehaviorArgs.direction = direction;
		petEntity.entity.Transmit(ETransmitType.FluentBehavior, petUltimateBehaviorArgs);
	}
}
