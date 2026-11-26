using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorTimelineEventBehavior : IAnimatorTimelineBehavior, IClass
{
	private AnimatorTimelineEventBehaviorData m_data;

	private EntityHandle m_entity;

	private AudioSourceWrap m_source;

	private Dictionary<EAnimatorTimelineEventEnum, string> _animatorTimelineEvent = new Dictionary<EAnimatorTimelineEventEnum, string> { 
	{
		EAnimatorTimelineEventEnum.FeedNTickle,
		"喂食&蹭痒"
	} };

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AnimatorTimelineBehaviorData data => m_data;

	public int startFrame { get; set; }

	public int endFrame { get; set; }

	public bool isStart { get; set; }

	public bool isLoop => false;

	public void OnReset()
	{
		m_entity = null;
	}

	public void Initialize(EntityHandle entity, AnimatorTimelineBehaviorData data)
	{
		m_data = data as AnimatorTimelineEventBehaviorData;
		m_entity = entity;
	}

	public void Start()
	{
		Entity entity = m_entity.GetEntity<Entity>();
		if (entity != null)
		{
			entity.Transmit(ETransmitType.AnimatorEvent, VarList.Get() < (int)m_data.eventEnum);
			if (m_data.eventEnum == EAnimatorTimelineEventEnum.FeedNTickle && AzurWorld.RandomEvtMgr != null)
			{
				AzurWorld.RandomEvtMgr.OnTriggerEntityEvt(ERandomEvtEntityEvtType.AnimEvt, VarList.Get() < m_entity < (int)m_data.eventEnum);
			}
			if (PlayerPrefsUtility.GetInt("KEY_ANIMATOR_TIMELINE_EVENTLOG_ENABLE", 0, forceNoEncrypt: true) == 1)
			{
				_animatorTimelineEvent.TryGetValue(m_data.eventEnum, out var _);
			}
			if (m_data.eventEnum == EAnimatorTimelineEventEnum.GrounderIK)
			{
				GroundIKLockFootTransmitArgs groundIKLockFootTransmitArgs = ClassManager.Get<GroundIKLockFootTransmitArgs>();
				groundIKLockFootTransmitArgs.active = m_data.boolValue;
				groundIKLockFootTransmitArgs.index = m_data.intValue;
				entity.Transmit(ETransmitType.GrounderIKLockFoot, groundIKLockFootTransmitArgs);
				groundIKLockFootTransmitArgs.Free();
			}
		}
	}

	public void Update(int frame)
	{
	}

	public void End()
	{
	}

	public void Evaluate(int frame)
	{
	}

	public void Stop()
	{
	}

	public void PreStop()
	{
	}
}
