using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveAnimatorSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_entity;

	public override bool isUpdateFrameAble { get; }

	public override string className { get; set; } = "AliveAnimatorSystem";

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		AliveData data = entity2.data;
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator playableAnimator = entity2.model.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
		playableAnimator.SetControllerHash(data.controllerHash);
		playableAnimator.defaultAnimatorController = AnimatorControllerManager.Get(data.controllerHash);
		BakeAnimationConfigInit(data);
		data.SetAnimator(playableAnimator);
		entity2.rootMotionController = entity2.model?.transform.GetComponentInChildren<RootMotionController>();
		if (entity2.rootMotionController == null)
		{
			GameObject gameObject = data.animator.gameObject;
			entity2.rootMotionController = gameObject.AddComponent<RootMotionController>();
		}
		string text = data.animator?.runtimeAnimatorController?.GetRuntimeLayer(0)?.defaultStateName;
		if (text != null)
		{
			data.animator.Play(text);
		}
		data.animator?.stateNotify.Add(entity2.StateNotifyCallBack);
		entity2.SetAnimatorInfo();
	}

	private void BakeAnimationConfigInit(AliveData data)
	{
		if (data.entityType == EEntityType.Hero || data.entityType == EEntityType.ControllableEntity || data.entityType == EEntityType.HomePet || data.entityType == EEntityType.Mount)
		{
			string[] animBakeConfig = data.unitConfig.animBakeConfig;
			if (animBakeConfig.Length != 0)
			{
				data.characterControlProperty.bakeAnimationConfig = BakeAnimationConfigManager.Get(animBakeConfig[0], data.entityId);
			}
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.data != null && aliveEntity.data.active && !aliveEntity.data.controlProperty.background)
		{
			float deltaTime2 = deltaTime * aliveEntity.timeScale;
			aliveEntity.data.animator.OnUpdate(deltaTime2);
		}
	}

	public override bool CheckDirty()
	{
		return m_entity != null;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	public override void OnReset()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator?.stateNotify.Remove(entity.StateNotifyCallBack);
		base.OnReset();
	}
}
