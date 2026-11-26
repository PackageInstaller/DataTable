using Cysharp.Threading.Tasks;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterCatchSystem : BaseManualUpdateSystem, ITransmit
{
	private enum EFadeState
	{
		None,
		FadeOut
	}

	private EntityHandle m_monsterEntity;

	private MonsterData m_monsterData;

	private bool m_IsBreakCatch;

	private EFadeState m_fadeState;

	public float m_curPer;

	public float m_targetPer;

	public float m_fadeTime = 0.5f;

	public float m_curTime;

	public override string className { get; set; } = "MonsterCatchSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
		m_monsterEntity.GetEntity<MonsterEntity>().handler.aliveStateChangeHandler.Remove(OnAliveStateChange);
		m_monsterEntity = null;
		m_monsterData = null;
		m_IsBreakCatch = false;
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_IsBreakCatch = false;
		m_monsterEntity = entity;
		m_monsterData = entity.GetEntity<MonsterEntity>().data;
		m_fadeState = EFadeState.None;
		m_monsterEntity.GetEntity<MonsterEntity>().handler.aliveStateChangeHandler.Add(OnAliveStateChange);
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		MonsterEntity monsterEntity = m_monsterEntity?.GetEntity<MonsterEntity>();
		if (monsterEntity == null || !monsterEntity.IsValid() || m_monsterData == null || m_monsterData.catchProperty == null)
		{
			return;
		}
		switch (catchEventType)
		{
		case EPetCatchEventType.Catch_EnterCatch:
			if (m_monsterData.catchProperty.catchState != MonsterCatchProperty.ECatchState.CanCatch)
			{
				monsterEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.MonsterCatch, EEffectHiddenType.KiBoCatch);
			}
			else
			{
				monsterEntity.SetEffectActive(hide: true, EEffectHiddenType.SkillHidden);
			}
			StopFade();
			break;
		case EPetCatchEventType.Catch_ExitCatch:
			monsterEntity.ClearShowSourceType(EntityVisibleData.EEntityVisibleSourceType.MonsterCatch, EEffectHiddenType.KiBoCatch);
			monsterEntity.SetEffectActive(hide: false, EEffectHiddenType.SkillHidden);
			monsterEntity.SetEffectActive(hide: false, EEffectHiddenType.KiBoCatch);
			m_monsterData.catchProperty.SetCatchState(MonsterCatchProperty.ECatchState.Normal);
			OnFadeIn();
			break;
		case EPetCatchEventType.Catch_StartCatch:
			if (m_monsterData.catchProperty.IsCatchMonster && m_monsterData.catchProperty.catchState == MonsterCatchProperty.ECatchState.CanCatch && m_monsterData.entityId != entity.GetEntity<HeroEntity>().data.catchProperty.curCatchMonster.entity.data.entityId)
			{
				OnFadeOut();
				monsterEntity.SetEffectActive(hide: true, EEffectHiddenType.KiBoCatch);
			}
			break;
		}
	}

	private void OnAliveStateChange(EEntityAliveState state)
	{
		if (state == EEntityAliveState.Dying || state == EEntityAliveState.Dead)
		{
			AzurWorld.PetCatchManagerMgr.RemoveCanCatchMonster(m_monsterEntity);
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
	}

	private void OnFadeIn()
	{
		m_fadeState = EFadeState.None;
		m_monsterEntity.GetEntity<MonsterEntity>().avatarBehaviour.renderBev.ApplyFade(1f, ERenderLayer.Camera);
	}

	private void OnFadeOut()
	{
		m_fadeState = EFadeState.FadeOut;
		m_curPer = 1f;
		m_targetPer = 0f;
		m_curTime = 0f;
	}

	private void StopFade()
	{
		m_fadeState = EFadeState.None;
		m_monsterEntity.GetEntity<MonsterEntity>().avatarBehaviour.renderBev.ApplyFade(1f, ERenderLayer.Camera);
	}

	private void OnUpdateFade(float deltaTime)
	{
		if (m_fadeState == EFadeState.None)
		{
			return;
		}
		RenderBevAgent renderBevAgent = m_monsterEntity.GetEntity<MonsterEntity>().model.agentProxy.Get<RenderBevAgent>();
		if (renderBevAgent != null)
		{
			m_curTime += deltaTime;
			float value = Mathf.Lerp(m_curPer, m_targetPer, m_curTime / m_fadeTime);
			value = Mathf.Clamp01(value);
			renderBevAgent.ApplyFade(value, ERenderLayer.Camera);
			if (m_curTime > m_fadeTime)
			{
				m_fadeState = EFadeState.None;
			}
		}
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			OnUpdateFade(deltaTime);
		}
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		if (m_monsterEntity != null)
		{
			return m_fadeState != EFadeState.None;
		}
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}
}
