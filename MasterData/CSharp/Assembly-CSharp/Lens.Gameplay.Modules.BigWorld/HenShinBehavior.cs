using System;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class HenShinBehavior : SkillBehaviorBase
{
	private ConfigHenShinBehaviorData m_data;

	private AliveEntity m_entity;

	private IModel m_model;

	private AnimatorController m_controller;

	private Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator m_animator;

	private string m_currentStateName;

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.PostFrameUpdate;

	public override string behaviorName { get; set; } = "HenShinBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_data = data.ReadAs<ConfigHenShinBehaviorData>();
		m_entity = entity.entity as AliveEntity;
	}

	public override void Start()
	{
		base.Start();
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_data.enemyId).unitId);
		int modelId = data.model[0].GetHashCode();
		int controllerHash = data.animatorConfig[1].GetHashCode();
		UniTask.Void(async () =>
		{
			IModel model = await ModelManager.Get(modelId, m_entity.transform.GetRawTransform(), m_data.offsetPos, Quaternion.identity, autoActive: true, null, isHighPriority: true);
			m_model = model;
			if (m_model == null)
			{
				MJLog.LogError("模型未加载到，模型ID为：{0}", modelId, ELogModule.Entity);
			}
			m_entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
			m_animator = m_model.Get<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
			m_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			m_animator.SetOverrideTypeId(0);
			m_animator.SetControllerHash(controllerHash);
			m_controller = AnimatorControllerManager.Get(controllerHash);
			m_animator.defaultAnimatorController = m_controller;
			m_currentStateName = m_data.animationFrameDatas[0].stateName;
			m_animator.CrossFadeInFixedTime(m_data.animationFrameDatas[0].stateName, (float)m_data.animationFrameDatas[0].transitionFrameCount / 1000f);
			m_animator.updateMode = Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator.UpdateMode.Manual;
			m_animator.applyRootMotion = false;
		});
	}

	public override void Update(int frame)
	{
		base.Update(frame);
		int num = frame - startFrame;
		if (num < 0 || !(m_animator != null))
		{
			return;
		}
		int count = m_data.animationFrameDatas.Count;
		int index = 0;
		for (int i = 0; i < count; i++)
		{
			if (num > m_data.animationFrameDatas[i].frame)
			{
				index = i;
			}
		}
		ConfigHenShinBehaviorAnimationFrameData configHenShinBehaviorAnimationFrameData = m_data.animationFrameDatas[index];
		if (!m_currentStateName.Equals(configHenShinBehaviorAnimationFrameData.stateName, StringComparison.OrdinalIgnoreCase))
		{
			m_currentStateName = m_data.animationFrameDatas[index].stateName;
			m_animator.CrossFadeInFixedTime(m_data.animationFrameDatas[index].stateName, (float)m_data.animationFrameDatas[index].transitionFrameCount / 1000f);
		}
		m_animator.Update(TimeManager.fixedDeltaTime);
	}

	public override void End()
	{
		base.End();
		if (m_model != null)
		{
			ModelManager.Free(m_model);
			m_model = null;
		}
		if (m_animator != null)
		{
			m_animator.defaultAnimatorController = null;
			m_animator = null;
		}
		m_entity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
		m_controller = null;
		m_currentStateName = null;
	}
}
