using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine.Util;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Obsolete("已经废弃")]
public class AnimatorTimelineFootAudioBehavior : IAnimatorTimelineBehavior, IClass
{
	private EntityHandle m_entity;

	private AnimatorTimelineFootAudioBehaviorData m_data;

	private List<PlayFootAudioControl> m_audioControls = new List<PlayFootAudioControl>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		for (int i = 0; i < m_audioControls.Count; i++)
		{
			ClassManager.Free(m_audioControls.get_Item(i));
		}
		m_audioControls.Clear();
		m_entity = null;
		m_data = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_entity = entity;
		m_data = data as AnimatorTimelineFootAudioBehaviorData;
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if (entity2 != null && m_data.footAudioInfos != null)
		{
			for (int i = 0; i < m_data.footAudioInfos.Count; i++)
			{
				FootAudioInfo footAudioInfo = m_data.footAudioInfos.get_Item(i);
				PlayFootAudioControl playFootAudioControl = ClassManager.Get<PlayFootAudioControl>();
				playFootAudioControl.maxDistance = footAudioInfo.maxDistance;
				playFootAudioControl.bone = entity2.model.GetTransform(footAudioInfo.boneKey);
				playFootAudioControl.target = entity2.transform.gameObject;
				playFootAudioControl.audioEventName = (EntityUtility.IsPlayerCampMainControl(entity2.data) ? footAudioInfo.audioEventName : footAudioInfo.audioEventName_3P);
				playFootAudioControl.withTimeline = footAudioInfo.withTimeline;
				playFootAudioControl.fadeOut = footAudioInfo.fadeOut;
				playFootAudioControl.fadeOutDuration = footAudioInfo.fadeOutDuration;
				playFootAudioControl.m_entity = entity;
				playFootAudioControl.Init();
				m_audioControls.Add(playFootAudioControl);
			}
		}
	}

	public void Start()
	{
	}

	public void Update(int frame)
	{
		for (int i = 0; i < m_audioControls.Count; i++)
		{
			m_audioControls.get_Item(i).Update();
		}
	}

	public void End()
	{
		if (m_data.withTimeline)
		{
			for (int i = 0; i < m_audioControls.Count; i++)
			{
				m_audioControls.get_Item(i).End();
			}
		}
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
		End();
	}

	public void PreStop()
	{
	}
}
