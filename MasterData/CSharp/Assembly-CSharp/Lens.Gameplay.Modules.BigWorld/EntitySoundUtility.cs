using AK.Wwise;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EntitySoundUtility
{
	public static AudioSourceWrap Play(EntityHandle entity, string eventName, GameObject followTarget = null, EventCallback endCallback = null, string cdKey = null, float cdSeconds = 0f)
	{
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.eventName = eventName;
		entitySoundTransmitArgs.followTarget = followTarget;
		entitySoundTransmitArgs.endCallback = endCallback;
		entitySoundTransmitArgs.cdKey = cdKey;
		entitySoundTransmitArgs.cdSeconds = cdSeconds;
		Transmit(entity, ETransmitType.PlayEntitySound, entitySoundTransmitArgs);
		return entitySoundTransmitArgs.result;
	}

	public static AudioSourceWrap CreateManaged(EntityHandle entity, string eventName, GameObject followTarget = null, bool autoRelease = false, string cdKey = null, float cdSeconds = 0f, int audioRemoveDelayMs = 0)
	{
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.eventName = eventName;
		entitySoundTransmitArgs.followTarget = followTarget;
		entitySoundTransmitArgs.autoRelease = autoRelease;
		entitySoundTransmitArgs.audioRemoveDelayMs = audioRemoveDelayMs;
		entitySoundTransmitArgs.cdKey = cdKey;
		entitySoundTransmitArgs.cdSeconds = cdSeconds;
		Transmit(entity, ETransmitType.CreateEntitySound, entitySoundTransmitArgs);
		return entitySoundTransmitArgs.result;
	}

	public static void Stop(EntityHandle entity, AudioSourceWrap wrap, int fadeOutMs = 300)
	{
		if (!wrap.IsValid())
		{
			return;
		}
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.wrap = wrap;
		entitySoundTransmitArgs.fadeOutMs = fadeOutMs;
		Transmit(entity, ETransmitType.StopEntitySound, entitySoundTransmitArgs);
	}

	public static void Register(EntityHandle entity, AudioSourceWrap wrap, int audioRemoveDelayMs = 0)
	{
		if (!wrap.IsValid())
		{
			return;
		}
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.wrap = wrap;
		entitySoundTransmitArgs.audioRemoveDelayMs = audioRemoveDelayMs;
		Transmit(entity, ETransmitType.RegisterEntitySound, entitySoundTransmitArgs);
	}

	public static void Unregister(EntityHandle entity, AudioSourceWrap wrap)
	{
		if (!wrap.IsValid())
		{
			return;
		}
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.wrap = wrap;
		Transmit(entity, ETransmitType.UnregisterEntitySound, entitySoundTransmitArgs);
	}

	public static void StopAll(EntityHandle entity, int fadeOutMs = 300)
	{
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.fadeOutMs = fadeOutMs;
		Transmit(entity, ETransmitType.StopAllSound, entitySoundTransmitArgs);
	}

	public static bool CheckCd(EntityHandle entity, string cdKey, float cdSeconds)
	{
		using EntitySoundTransmitArgs entitySoundTransmitArgs = ClassManager.Get<EntitySoundTransmitArgs>();
		entitySoundTransmitArgs.cdKey = cdKey;
		entitySoundTransmitArgs.cdSeconds = cdSeconds;
		Transmit(entity, ETransmitType.CheckEntitySoundCd, entitySoundTransmitArgs);
		return entitySoundTransmitArgs.cdPass;
	}

	private static void Transmit(EntityHandle entity, ETransmitType type, EntitySoundTransmitArgs args)
	{
		Entity entity2 = entity?.entity;
		if (entity2 != null && entity2.IsValid())
		{
			entity2.Transmit(type, args);
		}
	}
}
