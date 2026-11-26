using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineAudioBehavior : IAnimatorTimelineBehavior, IClass, IAnimatorTimelineAudioGroupContext
{
	private static readonly Dictionary<string, float> s_globalCdPlayTimes = new Dictionary<string, float>();

	private AnimatorTimelineSoundBehaviorData m_data;

	private EntityHandle m_entity;

	private AudioSourceWrap m_source;

	private string eventName;

	private string m_audioGroupId;

	private AnimatorTimelineAudioGroupScope m_audioGroupScope;

	private AnimatorTimelineAudioGroupRuntimeContextSet m_audioGroupContexts;

	private float m_currentPlayTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		End();
		((IAnimatorTimelineBehavior)this).isStart = false;
		if (m_source.IsValid())
		{
			EntitySoundUtility.Stop(m_entity, m_source);
		}
		m_source = default;
		m_data = null;
		m_entity = null;
		eventName = null;
		m_audioGroupId = null;
		m_audioGroupScope = AnimatorTimelineAudioGroupScope.Global;
		m_audioGroupContexts = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineSoundBehaviorData;
		m_entity = entity;
		Entity entity2 = m_entity.GetEntity<Entity>();
		if (entity2 != null && !IsSituationUIHero(entity2) && !UsesGroupCountCondition())
		{
			PrepareSource(entity2, ResolveAudioEventName(entity2, m_data.audioEventName, m_data.audioEventName_3P));
		}
	}

	public void SetAudioGroupContext(AnimatorTimelineAudioGroupScope scope, string audioGroupId, AnimatorTimelineAudioGroupRuntimeContextSet contexts)
	{
		m_audioGroupScope = scope;
		m_audioGroupId = audioGroupId;
		m_audioGroupContexts = contexts;
	}

	public void Start()
	{
		if (m_data == null || !m_entity.IsValid())
		{
			return;
		}
		Entity entity = m_entity.GetEntity<Entity>();
		if (entity == null || IsSituationUIHero(entity) || entity.data is AliveData { IsMute: not false })
		{
			return;
		}
		if (UsesGroupCountCondition())
		{
			AnimatorTimelineAudioGroupScope countConditionGroupScope = GetCountConditionGroupScope();
			if (m_audioGroupScope != countConditionGroupScope || m_audioGroupContexts == null || !m_audioGroupContexts.TryGetGroupCount(countConditionGroupScope, m_audioGroupId, out var count))
			{
				return;
			}
			AnimatorTimelineCountAudioEntry animatorTimelineCountAudioEntry = FindCountAudioEntry(count);
			if (animatorTimelineCountAudioEntry == null)
			{
				return;
			}
			string audioEventName = ResolveAudioEventName(entity, animatorTimelineCountAudioEntry.audioEventName, animatorTimelineCountAudioEntry.audioEventName_3P);
			if (!PrepareSource(entity, audioEventName) || !AnimatorTimelineAudioGroupUtility.TryPassGroupCD(m_audioGroupScope, m_audioGroupId, m_audioGroupContexts))
			{
				return;
			}
		}
		else
		{
			if (!m_source.IsValid() && !PrepareSource(entity, ResolveAudioEventName(entity, m_data.audioEventName, m_data.audioEventName_3P)))
			{
				return;
			}
			if (m_data.cdOpen)
			{
				switch (m_data.GetResolvedCDMode())
				{
				case AnimatorTimelineSoundBehaviorData.EAudioCDMode.GlobalGroup:
					if (m_audioGroupScope == AnimatorTimelineAudioGroupScope.Global && !AnimatorTimelineAudioGroupUtility.TryPassGroupCD(m_audioGroupScope, m_audioGroupId, m_audioGroupContexts))
					{
						return;
					}
					break;
				case AnimatorTimelineSoundBehaviorData.EAudioCDMode.EntityGroup:
					if (m_audioGroupScope == AnimatorTimelineAudioGroupScope.Entity && !AnimatorTimelineAudioGroupUtility.TryPassGroupCD(m_audioGroupScope, m_audioGroupId, m_audioGroupContexts))
					{
						return;
					}
					break;
				case AnimatorTimelineSoundBehaviorData.EAudioCDMode.ConfigGroup:
					if (m_audioGroupScope == AnimatorTimelineAudioGroupScope.Config && !AnimatorTimelineAudioGroupUtility.TryPassGroupCD(m_audioGroupScope, m_audioGroupId, m_audioGroupContexts))
					{
						return;
					}
					break;
				default:
				{
					int num = m_data.cdTime + RandomUtility.Range(0, m_data.cdAddOffsetTime) - RandomUtility.Range(0, m_data.cdDevOffsetTime);
					if (!EntitySoundSystem.CheckGlobalCd("at:" + m_data.audioEventName, (float)num * 0.001f))
					{
						return;
					}
					break;
				}
				}
			}
		}
		if (m_source.IsValid())
		{
			if (m_source.MaxAttenuationDistance > 0f)
			{
				m_source.SetPositionTransform(entity.transform.gameObject.transform);
			}
			m_source.Play();
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
		if (m_source.IsValid() && m_data.withTimeline)
		{
			if (m_data.fadeOut)
			{
				m_source.SetStopTransitionDuration(m_data.fadeOutDuration);
			}
			m_source.Stop();
		}
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
		End();
	}

	private float GetCurrentPlayTime()
	{
		if (m_data.GetResolvedCDMode() == AnimatorTimelineSoundBehaviorData.EAudioCDMode.PluginPrivate)
		{
			return m_currentPlayTime;
		}
		if (string.IsNullOrEmpty(m_data.audioEventName))
		{
			return 0f;
		}
		if (!s_globalCdPlayTimes.TryGetValue(m_data.audioEventName, out var value))
		{
			return 0f;
		}
		return value;
	}

	private void SetCurrentPlayTime(float playTime)
	{
		if (m_data.GetResolvedCDMode() == AnimatorTimelineSoundBehaviorData.EAudioCDMode.PluginPrivate)
		{
			m_currentPlayTime = playTime;
		}
		else if (!string.IsNullOrEmpty(m_data.audioEventName))
		{
			s_globalCdPlayTimes.set_Item(m_data.audioEventName, playTime);
		}
	}

	public void PreStop()
	{
	}

	private bool UsesGroupCountCondition()
	{
		if (m_data == null || !m_data.cdOpen || !m_data.useGroupCountCondition)
		{
			return false;
		}
		AnimatorTimelineSoundBehaviorData.EAudioCDMode resolvedCDMode = m_data.GetResolvedCDMode();
		if (resolvedCDMode != AnimatorTimelineSoundBehaviorData.EAudioCDMode.EntityGroup)
		{
			return resolvedCDMode == AnimatorTimelineSoundBehaviorData.EAudioCDMode.ConfigGroup;
		}
		return true;
	}

	private AnimatorTimelineAudioGroupScope GetCountConditionGroupScope()
	{
		if (m_data.GetResolvedCDMode() != AnimatorTimelineSoundBehaviorData.EAudioCDMode.ConfigGroup)
		{
			return AnimatorTimelineAudioGroupScope.Entity;
		}
		return AnimatorTimelineAudioGroupScope.Config;
	}

	private AnimatorTimelineCountAudioEntry FindCountAudioEntry(int groupCount)
	{
		if (m_data.countAudioEntries == null)
		{
			return null;
		}
		for (int i = 0; i < m_data.countAudioEntries.Count; i++)
		{
			AnimatorTimelineCountAudioEntry animatorTimelineCountAudioEntry = m_data.countAudioEntries.get_Item(i);
			if (animatorTimelineCountAudioEntry != null && animatorTimelineCountAudioEntry.Pass(groupCount))
			{
				return animatorTimelineCountAudioEntry;
			}
		}
		return null;
	}

	private bool PrepareSource(Entity entity, string audioEventName)
	{
		if (entity == null || string.IsNullOrEmpty(audioEventName))
		{
			return false;
		}
		if (m_source.IsValid() && eventName == audioEventName)
		{
			return true;
		}
		if (m_source.IsValid())
		{
			m_source.Stop();
			EntitySoundUtility.Stop(m_entity, m_source);
			m_source = default;
		}
		eventName = audioEventName;
		m_source = EntitySoundUtility.CreateManaged(m_entity, audioEventName);
		return m_source.IsValid();
	}

	private static string ResolveAudioEventName(Entity entity, string mainEventName, string thirdPersonEventName)
	{
		if (!EntityUtility.IsPlayerCampMainControl(entity.data as AliveData))
		{
			return thirdPersonEventName;
		}
		return mainEventName;
	}

	private static bool IsSituationUIHero(Entity entity)
	{
		if (entity is UIHeroEntity uIHeroEntity)
		{
			return uIHeroEntity.uiHeroEntityData.entityEntranceType == EUIEntityEntranceType.Situation;
		}
		return false;
	}
}
