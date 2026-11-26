using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetRebornBehavior : FluentBehavior
{
	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		PetData data = (aliveEntity.entity as PetEntity).data;
		BaseData data2 = data.heroEntity.entity.data;
		Vector3 position = data2.transform.position;
		Vector3 vector = data2.transform.rotation * BattleConfigManager.Data.petEnterOffset;
		Vector3 vector2 = position + vector;
		float positionHeightIgnoreWaterDepth = WorldSceneManager.GetPositionHeightIgnoreWaterDepth(position);
		if (positionHeightIgnoreWaterDepth > float.MinValue)
		{
			vector2.y = positionHeightIgnoreWaterDepth;
		}
		PetFindRebornPointAction petFindRebornPointAction = ClassManager.Get<PetFindRebornPointAction>();
		petFindRebornPointAction.m_startPos = vector2 + UniversalRenderPipeline.rootNode.position;
		petFindRebornPointAction.m_targetPos = data2.transform.position + UniversalRenderPipeline.rootNode.position;
		m_actions.Enqueue((EntityAction)petFindRebornPointAction);
		SetEntityDisplayAction setEntityDisplayAction = ClassManager.Get<SetEntityDisplayAction>();
		setEntityDisplayAction.isShow = true;
		setEntityDisplayAction.isUseBlackBoardValue = true;
		setEntityDisplayAction.position = vector2;
		setEntityDisplayAction.rotation = MyQuaternion.LookRotation((data2.transform.position - vector2).toXZ());
		m_actions.Enqueue((EntityAction)setEntityDisplayAction);
		PlayDissolveAction playDissolveAction = ClassManager.Get<PlayDissolveAction>();
		playDissolveAction.isShow = true;
		playDissolveAction.dissolveTime = 0f;
		m_actions.Enqueue((EntityAction)playDissolveAction);
		MoveDirectionAction moveDirectionAction = ClassManager.Get<MoveDirectionAction>();
		moveDirectionAction.finishCondition = MoveDirectionAction.FinishCondition.Time;
		moveDirectionAction.isUseBlackBoardValue = true;
		moveDirectionAction.direction = (data2.transform.position - vector2).ToVector2XZ().normalized;
		moveDirectionAction.duration = MyFloat.Half;
		moveDirectionAction.isFadeIn = true;
		moveDirectionAction.fadeTime = MyFloat.Half;
		moveDirectionAction.startFadeTime = TimeManager.globalTime;
		m_actions.Enqueue((EntityAction)moveDirectionAction);
		if (data.config.petStayType == 1)
		{
			SetPetStayAction setPetStayAction = ClassManager.Get<SetPetStayAction>();
			setPetStayAction.isStay = true;
			m_actions.Enqueue((EntityAction)setPetStayAction);
		}
	}

	public override void OnStart()
	{
		base.OnStart();
		MovementUtility.StopMove(m_entity);
		if (m_entity.entity.data is PetData petData)
		{
			petData.SetIsManualStopBT(isStop: true);
		}
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.Reborn);
		m_entity.GetEntity<AliveEntity>().handler.fadeHandler?.Invoke(1, 1f);
	}

	public override void OnFinish()
	{
		base.OnFinish();
		if (m_entity.entity.data is PetData petData)
		{
			petData.SetIsManualStopBT(isStop: false);
		}
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}
}
