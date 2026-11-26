using System;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools;

[Serializable]
public class EventPlayable : PlayableBehaviour
{
	[NonSerialized]
	public EventClip clipAsset;

	[NonSerialized]
	public GameObject owner;

	private bool m_haveEnter;

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		SendEvent();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		CancelEvent();
	}

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
		m_haveEnter = false;
	}

	public override void OnGraphStop(Playable playable)
	{
		base.OnGraphStop(playable);
		CancelEvent();
	}

	public override void OnPlayableDestroy(Playable playable)
	{
		base.OnPlayableDestroy(playable);
		CancelEvent();
	}

	private void SendEvent()
	{
		m_haveEnter = true;
		if (clipAsset == null)
		{
			return;
		}
		if (clipAsset.eventType == EventClip.EEventType.Emoji)
		{
			Entity entity = GetEntity();
			if (entity != null)
			{
				EmojiTransmitArgs emojiTransmitArgs = ClassManager.Get<EmojiTransmitArgs>();
				emojiTransmitArgs.emojiName = clipAsset.emojiName;
				entity.Transmit(ETransmitType.Emoji, emojiTransmitArgs);
				emojiTransmitArgs.Free();
			}
		}
		else if (clipAsset.eventType == EventClip.EEventType.Playable)
		{
			TimelineEventHelper timelineEventHelper = GetTimelineEventHelper();
			if (timelineEventHelper != null)
			{
				timelineEventHelper.OnEventStart(clipAsset.eventName);
			}
		}
	}

	private void CancelEvent()
	{
		if (!m_haveEnter)
		{
			return;
		}
		m_haveEnter = false;
		if (clipAsset == null)
		{
			return;
		}
		if (clipAsset.eventType == EventClip.EEventType.Emoji)
		{
			Entity entity = GetEntity();
			if (entity != null)
			{
				EmojiTransmitArgs emojiTransmitArgs = ClassManager.Get<EmojiTransmitArgs>();
				emojiTransmitArgs.emojiName = null;
				entity.Transmit(ETransmitType.Emoji, emojiTransmitArgs);
				emojiTransmitArgs.Free();
			}
		}
		else if (clipAsset.eventType == EventClip.EEventType.Playable)
		{
			TimelineEventHelper timelineEventHelper = GetTimelineEventHelper();
			if (timelineEventHelper != null)
			{
				timelineEventHelper.OnEventEnd(clipAsset.eventName);
			}
		}
	}

	private Entity GetEntity()
	{
		if (owner == null)
		{
			return null;
		}
		if (!Singleton<EntityManager>.isInstanced)
		{
			return null;
		}
		IModel componentInParent = owner.GetComponentInParent<IModel>(includeInactive: true);
		if (componentInParent == null)
		{
			return null;
		}
		if (componentInParent is ModelControl modelControl)
		{
			return EntityManager.GetEntity(modelControl.entityId).entity;
		}
		if (componentInParent is ItemModelControl itemModelControl)
		{
			return EntityManager.GetEntity(itemModelControl.entityId).entity;
		}
		return null;
	}

	private TimelineEventHelper GetTimelineEventHelper()
	{
		if (owner == null)
		{
			return null;
		}
		return owner.GetComponent<TimelineEventHelper>();
	}

	private string GetPlayableInfo()
	{
		return $"ID：{GetHashCode()} Playable: {owner} Entity: {GetEntity()} ModelCtrl: {owner.GetComponentInParent<IModel>()}";
	}
}
