using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageEventClip : MontageClip
{
	public override void OnEnter()
	{
		base.OnEnter();
		SendEvent();
	}

	public override void OnLeave()
	{
		base.OnLeave();
		CancelEvent();
	}

	private void SendEvent()
	{
		if (!(ClipData is MontageEventClipData montageEventClipData))
		{
			return;
		}
		if (montageEventClipData.eventType == EventClip.EEventType.Emoji)
		{
			Entity entity = GetEntity();
			if (entity != null)
			{
				EmojiTransmitArgs emojiTransmitArgs = ClassManager.Get<EmojiTransmitArgs>();
				emojiTransmitArgs.emojiName = montageEventClipData.emojiName;
				entity.Transmit(ETransmitType.Emoji, emojiTransmitArgs);
				emojiTransmitArgs.Free();
			}
		}
		else if (montageEventClipData.eventType == EventClip.EEventType.Playable)
		{
			Track.SubPlayer?.TriggerItemPlayerEvent(EWorldItemPlayerEventType.EventStart, VarList.Get() < montageEventClipData.eventName);
		}
	}

	private void CancelEvent()
	{
		if (!(ClipData is MontageEventClipData montageEventClipData))
		{
			return;
		}
		if (montageEventClipData.eventType == EventClip.EEventType.Emoji)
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
		else if (montageEventClipData.eventType == EventClip.EEventType.Playable)
		{
			Track.SubPlayer?.TriggerItemPlayerEvent(EWorldItemPlayerEventType.EventEnd, VarList.Get() < montageEventClipData.eventName);
		}
	}

	private Entity GetEntity()
	{
		MontagePlayer montagePlayer = Track.SubPlayer?.MainPlayer;
		if (!montagePlayer)
		{
			return null;
		}
		if (!Singleton<EntityManager>.isInstanced)
		{
			return null;
		}
		IModel model = montagePlayer.GetComponent<IModel>();
		if (model == null)
		{
			model = montagePlayer.GetComponentInParent<IModel>();
		}
		if (model == null)
		{
			return null;
		}
		int num = 0;
		if (model is ModelControl modelControl)
		{
			num = modelControl.entityId;
		}
		else if (model is ItemModelControl itemModelControl)
		{
			num = itemModelControl.entityId;
		}
		if (num == 0)
		{
			return null;
		}
		return EntityManager.GetEntity(num).entity;
	}
}
