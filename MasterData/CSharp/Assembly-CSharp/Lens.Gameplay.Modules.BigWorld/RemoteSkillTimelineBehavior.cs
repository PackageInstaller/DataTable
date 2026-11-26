using System.Collections.Generic;
using System.Threading;
using Azur.Core.MMap;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(20)]
public class RemoteSkillTimelineBehavior : SkillBehaviorBase, ISkillTimeBehavior, ISkillLoopListener
{
	private EntityHandle m_unit;

	private ConfigSkillTimelineData m_data;

	private SkillProperty.Skill m_skill;

	private bool m_isStart;

	private ITimeline m_playableDirector;

	private float m_time;

	private int m_CameraTacticsId;

	private List<int> m_hiddenUnits = new List<int>(8);

	public override BehaviorUpdateMode behaviorUpdateMode => BehaviorUpdateMode.TimeUpdate;

	public override string behaviorName { get; set; } = "RemoteSkillTimelineBehavior";

	public override void Initialize(EntityHandle unit, ConfigObject data)
	{
		base.Initialize(unit, data);
		m_unit = unit;
		m_data = data.ReadAs<ConfigSkillTimelineData>();
		if (m_unit.entity is AliveEntity aliveEntity)
		{
			m_skill = aliveEntity.data.skillProperty.GetSkill(((ISkillBehavior)this).skillId);
		}
	}

	public override void Start()
	{
		base.Start();
		m_isStart = false;
		m_time = 0f;
		if (string.IsNullOrEmpty(m_data.timelinePath))
		{
			Debug.LogErrorFormat("技能timeline镜头为空");
		}
		else
		{
			if (BattleManager.IsInKiBoBattle())
			{
				return;
			}
			SkillTimelineData.EHideUnitFlag hideUnitFlags = (SkillTimelineData.EHideUnitFlag)m_data.hideUnitFlags;
			if (hideUnitFlags != SkillTimelineData.EHideUnitFlag.None)
			{
				int entityId = m_unit.entity.data.entityId;
				List<EntityHandle> allEntities = EntityManager.GetAllEntities();
				for (int i = 0; i < allEntities.Count; i++)
				{
					if (allEntities.get_Item(i)?.entity is AliveEntity aliveEntity && aliveEntity.IsValid() && aliveEntity.data.entityId != entityId)
					{
						EEntityType entityType = aliveEntity.data.entityType;
						if (((hideUnitFlags & SkillTimelineData.EHideUnitFlag.Hero) != 0 && entityType == EEntityType.Hero) || ((hideUnitFlags & SkillTimelineData.EHideUnitFlag.Pet) != 0 && entityType == EEntityType.Pet) || ((hideUnitFlags & SkillTimelineData.EHideUnitFlag.Mount) != 0 && entityType == EEntityType.Mount))
						{
							aliveEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
							m_hiddenUnits.Add(aliveEntity.data.entityId);
						}
					}
				}
			}
			m_cancellationTokenSource = new CancellationTokenSource();
			UniTask.Void(async () =>
			{
				m_playableDirector = await TimelineManager.StoreNGet(m_data.timelinePath, m_unit.entity.data.entityId, m_cancellationTokenSource.Token);
				if (m_playableDirector != null)
				{
					foreach (PlayableBinding output in (m_playableDirector as TimelineControl).playableDirector.playableAsset.outputs)
					{
						if (output.sourceObject is CinemachineTrack cinemachineTrack)
						{
							cinemachineTrack.muted = true;
						}
						if (output.sourceObject is TimescaleTrack timescaleTrack)
						{
							timescaleTrack.muted = true;
						}
					}
				}
				m_playableDirector.Validate();
				m_playableDirector.Bind(m_unit.entity.data.transform.GetRawTransform(), m_data.timelineBindType, Vector3.zero, Vector3.zero, canBreak: false, null, EndTimeline);
				m_playableDirector.autoFree = false;
			});
			m_isStart = true;
		}
	}

	public override void UpdateTime(float deltaTime, int frame)
	{
		base.UpdateTime(deltaTime, frame);
		if (m_isStart && m_playableDirector != null)
		{
			m_time += deltaTime;
			m_playableDirector.SetTime(m_time);
		}
	}

	public override void End()
	{
		base.End();
		for (int i = 0; i < m_hiddenUnits.Count; i++)
		{
			if (EntityManager.GetEntity(m_hiddenUnits.get_Item(i))?.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
			{
				aliveEntity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.HideTargetBehavior, EEffectHiddenType.ModelHidden);
			}
		}
		m_hiddenUnits.Clear();
		EndTimeline();
		TryClearTokenSource(m_playableDirector);
		if (m_playableDirector != null)
		{
			m_playableDirector.SetTime(m_playableDirector.duration);
			m_playableDirector.Stop();
			TimelineManager.Free(m_playableDirector);
			m_playableDirector = null;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_skill = null;
		TryClearTokenSource(m_playableDirector);
		((ISkillBehavior)this).isStart = false;
		if (m_playableDirector != null)
		{
			m_playableDirector.Stop();
			m_playableDirector.SetTime(0f);
			TimelineManager.Free(m_playableDirector);
			m_playableDirector = null;
		}
	}

	private void EndTimeline()
	{
		if (m_isStart)
		{
			m_isStart = false;
		}
	}

	public void ResetTime(int frame)
	{
		m_time -= (float)frame * TimeManager.fixedDeltaTime;
	}
}
