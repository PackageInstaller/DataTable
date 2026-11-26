using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class MediaPackUtility
{
	public static Dictionary<int, double> s_AudioPack2CDMap = new Dictionary<int, double>();

	public const string pre_world_effect_fire = "22_0005";

	public const string pre_player_swimming_walk_01 = "pre_player_swimming_walk_01";

	public const string pre_player_swiming_run = "pre_player_swiming_run";

	public const string pre_player_swiming_run_shuihua = "pre_player_swiming_run_shuihua";

	public const string pre_common_monster_birth = "pre_common_monster_birth";

	public const string pre_rideoff_g_diss = "pre_rideoff_g_diss";

	public const string pre_kibo_dead = "pre_kibo_dead";

	public const string pre_kibo_dead2 = "pre_kibo_dead2";

	public const string pre_world_active_chest_wood = "pre_world_active_chest_wood";

	public const string pre_home_build_upgrade = "pre_home_build_upgrade";

	public const string pre_forward_f_ride_jll_water = "pre_forward_f_ride_jll_water";

	public const string pre_camera_water = "pre_camera_water";

	public const string pre_world_active_chest_silver = "pre_world_active_chest_silver";

	public const string pre_world_active_break_guanmu = "pre_world_active_break_guanmu";

	public const string pre_world_effect_common_arrive = "22_0002";

	public const string pre_popperparty_bomb_start_01 = "pre_popperparty_bomb_start_01";

	public const string pre_popperparty_bomb_loop_01 = "pre_popperparty_bomb_loop_01";

	public const string pre_popperparty_bomb_loop_02 = "pre_popperparty_bomb_loop_02";

	public const string pre_popperparty_bomb_loop_03 = "pre_popperparty_bomb_loop_03";

	public const string pre_popperparty_bomb_end_01 = "pre_popperparty_bomb_end_01";

	public const string pre_popperparty_ball = "pre_popperparty_ball";

	public const string pre_popperparty_ribbon_loop_01 = "pre_popperparty_ribbon_loop_01";

	public const string pre_popperparty_char_dead_01 = "pre_popperparty_char_dead_01";

	public const string pre_popperparty_paopao = "pre_popperparty_paopao";

	public const string pre_popperparty_paopao_end = "pre_popperparty_paopao_end";

	public const string pre_popperparty_lavaarmadillo_fire_spine = "pre_500083_party_fire_Spine";

	public const string pre_popperparty_lavaarmadillo_fire_ground = "pre_500083_party_fire_ground";

	public const string pre_popperparty_wild_boar_boss = "pre_500231_party_strike";

	public const string pre_RippleRing_01 = "pre_RippleRing_01";

	public static AudioSourceWrap MediaPackPlayAudioByMediaPack(GameObject node, string mediaPackName, Transform transform, bool isLocal = true)
	{
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return default;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		return MediaPackPlayAudioByMediaPack(node, mediaPack, transform, isLocal);
	}

	public static AudioSourceWrap MediaPackPlayAudioByMediaPack(GameObject node, string mediaPackName, Transform transform, bool isLocal, EntityHandle soundOwner, int audioRemoveDelayMs = 0)
	{
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return default;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		return MediaPackPlayAudioByMediaPack(node, mediaPack, transform, isLocal, soundOwner, audioRemoveDelayMs);
	}

	public static AudioSourceWrap MediaPackPlayAudioByMediaPack(GameObject node, TDMediaPack mediaPack, Transform transform, bool isLocal = true)
	{
		return MediaPackPlayAudioByMediaPack(node, mediaPack, transform, isLocal, null);
	}

	public static AudioSourceWrap MediaPackPlayAudioByMediaPack(GameObject node, TDMediaPack mediaPack, Transform transform, bool isLocal, EntityHandle soundOwner, int audioRemoveDelayMs = 0)
	{
		if (mediaPack != null)
		{
			bool flag = mediaPack.sfxConfig.TryGetValue(3, out var value) && value != 1;
			string sfxName = EntitySoundSystem.AppendArenaSuffix(mediaPack.GetSfxName(isLocal));
			bool autoRelease = flag;
			AudioSourceWrap audioSourceWrap = CreateSourceWrapBySFXName(node, sfxName, transform, default, autoRelease);
			audioSourceWrap.Play();
			EntitySoundUtility.Register(soundOwner, audioSourceWrap, audioRemoveDelayMs);
			return audioSourceWrap;
		}
		return default;
	}

	public static AudioSourceWrap MediaPackPlayAudioByAudioPack(GameObject node, string audioPackName, Transform transform, bool isLocal = true)
	{
		if (string.IsNullOrEmpty(audioPackName))
		{
			return default;
		}
		TDAudioPack audioPack = TDAudioPackTable.GetAudioPack(audioPackName);
		return MediaPackPlayAudioByAudioPack(node, audioPack, transform, isLocal);
	}

	public static AudioSourceWrap MediaPackPlayAudioByAudioPack(GameObject node, string audioPackName, Transform transform, bool isLocal, EntityHandle soundOwner, int audioRemoveDelayMs = 0)
	{
		if (string.IsNullOrEmpty(audioPackName))
		{
			return default;
		}
		TDAudioPack audioPack = TDAudioPackTable.GetAudioPack(audioPackName);
		return MediaPackPlayAudioByAudioPack(node, audioPack, transform, isLocal, soundOwner, audioRemoveDelayMs);
	}

	public static AudioSourceWrap MediaPackPlayAudioByAudioPack(GameObject node, TDAudioPack audioPack, Transform transform, bool isLocal = true)
	{
		return MediaPackPlayAudioByAudioPack(node, audioPack, transform, isLocal, null);
	}

	public static AudioSourceWrap MediaPackPlayAudioByAudioPack(GameObject node, TDAudioPack audioPack, Transform transform, bool isLocal, EntityHandle soundOwner, int audioRemoveDelayMs = 0)
	{
		if (audioPack != null)
		{
			if (s_AudioPack2CDMap.TryGetValue(audioPack.id, out var value) && value > TimeUtility.NowMillisecond)
			{
				return default;
			}
			bool flag = audioPack.sfxConfig.TryGetValue(3, out var value2) && value2 != 1;
			string sfxName = EntitySoundSystem.AppendArenaSuffix(audioPack.GetSfxName(isLocal));
			bool autoRelease = flag;
			AudioSourceWrap audioSourceWrap = CreateSourceWrapBySFXName(node, sfxName, transform, default, autoRelease);
			audioSourceWrap.Play();
			if (audioPack.cd > 0)
			{
				s_AudioPack2CDMap.set_Item(audioPack.id, TimeUtility.NowMillisecond + (double)audioPack.cd);
			}
			EntitySoundUtility.Register(soundOwner, audioSourceWrap, audioRemoveDelayMs);
			return audioSourceWrap;
		}
		return default;
	}

	public static AudioSourceWrap CreateSourceWrapBySFXName(GameObject node, string sfxName, Transform transform = null, Vector3 pos = default(Vector3), bool autoRelease = false)
	{
		if (string.IsNullOrEmpty(sfxName))
		{
			return default;
		}
		using (new ProfilerScopeName("CreateSourceWrapDirectly"))
		{
			AudioSourceWrap result = AudioManager.CreateSource(sfxName);
			result.SetAutoRelease(autoRelease);
			result.SetAudioGameObject(node);
			if (transform != null)
			{
				result.SetPositionTransform(transform);
			}
			else
			{
				result.UpdateSourceWorldPositionOnce(pos, Vector3.forward, Vector3.up);
			}
			return result;
		}
	}

	public static int MediaPackPlay(string mediaPackName, EntityHandle entity, float timeInSeconds, EEffectBindType bindType = EEffectBindType.World, string bindPoint = "", Vector3 pos = default(Vector3), EEffectBindTarget target = EEffectBindTarget.Self, bool isUseWorldEffectScale = false, Vector3 rotateEuler = default(Vector3), Vector3? customScale = null, Action<IEffect> onEffectCreated = null, bool ignoreEntityFade = false, EEffectRotateType rotateType = EEffectRotateType.BindPoint, bool freezeRot = false, EffectTag effectTag = EffectTag.None)
	{
		using (new ProfilerScopeName("MediaPackPlay"))
		{
			AliveEntity entity2 = entity.GetEntity<AliveEntity>();
			if (string.IsNullOrEmpty(mediaPackName))
			{
				return 0;
			}
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
			if (mediaPack == null)
			{
				return 0;
			}
			if (!string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
			{
				int effectId = EffectManager.GetEffectId();
				EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs.id = effectId;
				effectTransmitArgs.bindType = bindType;
				effectTransmitArgs.bindPoint = bindPoint;
				effectTransmitArgs.duration = (int)(timeInSeconds * 1000f);
				effectTransmitArgs.euler = rotateEuler;
				effectTransmitArgs.path = mediaPack.GetVfxPrefab(0);
				effectTransmitArgs.resourceId = mediaPack.GetVfxPrefab(0).GetHashCode();
				effectTransmitArgs.offset = pos;
				effectTransmitArgs.bindTarget = target;
				effectTransmitArgs.rotateType = rotateType;
				effectTransmitArgs.isFollowModelLayer = mediaPack.vfxHide;
				effectTransmitArgs.scale = customScale ?? Vector3.one;
				effectTransmitArgs.onEffectCreated = onEffectCreated;
				effectTransmitArgs.ignoreEntityFade = ignoreEntityFade;
				effectTransmitArgs.effectTag = effectTag;
				effectTransmitArgs.freezeRotX = freezeRot;
				effectTransmitArgs.freezeRotZ = freezeRot;
				effectTransmitArgs.freezeRotY = freezeRot;
				if (entity2 != null && entity2.data.unitConfig != null)
				{
					if (isUseWorldEffectScale)
					{
						effectTransmitArgs.scale *= (float)entity2.data.unitConfig.worldEffectScale / 1000f;
					}
					else
					{
						effectTransmitArgs.scale *= (float)entity2.data.unitConfig.effectScale / 1000f;
					}
				}
				effectTransmitArgs.mediaPackName = mediaPackName;
				effectTransmitArgs.ignoreAoiEffectCulling = IsMediaPackEffectNoCulling(effectTransmitArgs.mediaPackName);
				entity2?.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				effectTransmitArgs.Free();
				return effectId;
			}
			if (!string.IsNullOrEmpty(mediaPack.sfxName))
			{
				string sfxName = mediaPack.GetSfxName(entity2 == null || EntityUtility.IsPlayerCampMainControl(entity2.data));
				if (sfxName == string.Empty)
				{
					return 0;
				}
				AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(sfxName);
				audioSourceWrap.SetAutoRelease(isAutoRelease: true);
				if (entity2 != null)
				{
					AliveEntity aliveEntity = entity2.data.owner?.GetEntity<AliveEntity>();
					if (aliveEntity != null)
					{
						audioSourceWrap.SetAudioGameObject(aliveEntity.model.gameObject);
					}
					else
					{
						audioSourceWrap.SetAudioGameObject(entity2.model?.gameObject);
					}
					audioSourceWrap.SetPositionTransform(entity2.data.transform.gameObject.transform);
				}
				else
				{
					audioSourceWrap.SetAudioGameObject((EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.gameObject);
					audioSourceWrap.UpdateSourceWorldPositionOnce(pos, Vector3.forward, Vector3.up);
				}
				audioSourceWrap.Play();
			}
			return 0;
		}
	}

	public static int MediaPackPlay(string mediaPackName, EntityHandle entity, int time, EEffectBindType bindType, string bindPoint, EEffectRotateType rotateType, Vector3 pos, Vector3 euler, Vector3 scale, EffectTag effectTag = EffectTag.None)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return 0;
		}
		using (new ProfilerScopeName("MediaPackPlayVfx"))
		{
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
			if (mediaPack == null)
			{
				return 0;
			}
			if (!string.IsNullOrEmpty(mediaPack.GetVfxPrefab(0)))
			{
				int effectId = EffectManager.GetEffectId();
				EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
				effectTransmitArgs.id = effectId;
				effectTransmitArgs.bindType = bindType;
				effectTransmitArgs.duration = time;
				effectTransmitArgs.euler = euler;
				effectTransmitArgs.scale = scale;
				effectTransmitArgs.path = mediaPack.GetVfxPrefab(0);
				effectTransmitArgs.bindPoint = bindPoint;
				effectTransmitArgs.resourceId = mediaPack.GetVfxPrefab(0).GetHashCode();
				effectTransmitArgs.offset = pos;
				effectTransmitArgs.rotateType = rotateType;
				effectTransmitArgs.isFollowModelLayer = mediaPack.vfxHide;
				effectTransmitArgs.mediaPackName = mediaPackName;
				effectTransmitArgs.ignoreAoiEffectCulling = IsMediaPackEffectNoCulling(effectTransmitArgs.mediaPackName);
				effectTransmitArgs.effectTag = effectTag;
				entity2?.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
				effectTransmitArgs.Free();
				return effectId;
			}
			if (!string.IsNullOrEmpty(mediaPack.sfxName))
			{
				string sfxName = mediaPack.GetSfxName(entity2 == null || EntityUtility.IsPlayerCampMainControl(entity2.data));
				if (sfxName == string.Empty)
				{
					return 0;
				}
				AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(sfxName);
				audioSourceWrap.SetAutoRelease(isAutoRelease: true);
				if (entity2 != null)
				{
					AliveEntity aliveEntity = entity2.data.owner?.GetEntity<AliveEntity>();
					if (aliveEntity != null)
					{
						audioSourceWrap.SetAudioGameObject(aliveEntity.model.gameObject);
					}
					else
					{
						audioSourceWrap.SetAudioGameObject(entity2.model?.gameObject);
					}
					audioSourceWrap.SetPositionTransform(entity2.data.transform.gameObject.transform);
				}
				else
				{
					audioSourceWrap.SetAudioGameObject((EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.gameObject);
					audioSourceWrap.UpdateSourceWorldPositionOnce(pos, Vector3.forward, Vector3.up);
				}
				audioSourceWrap.Play();
			}
			return 0;
		}
	}

	public static int CustomMediaPackPlay(EntityHandle entity, EMediaPackBattleEvent battleEvent, Vector3 pos = default(Vector3))
	{
		if (battleEvent == EMediaPackBattleEvent.Invalid)
		{
			return 0;
		}
		using (new ProfilerScopeName("CustomMediaPackPlay"))
		{
			AliveEntity entity2 = entity.GetEntity<AliveEntity>();
			if (battleEvent == EMediaPackBattleEvent.ElementOverMaximum || battleEvent == EMediaPackBattleEvent.ElementBomb)
			{
				ETransmitType type = ETransmitType.None;
				if (battleEvent == EMediaPackBattleEvent.ElementOverMaximum)
				{
					type = ETransmitType.ElementOverMaximum;
				}
				if (battleEvent == EMediaPackBattleEvent.ElementBomb)
				{
					type = ETransmitType.ElementBomb;
				}
				entity2?.Transmit(type, null);
			}
			TDSoundBattle battleEvent2 = TDSoundBattleTable.GetBattleEvent((int)battleEvent);
			if (battleEvent2 == null || string.IsNullOrEmpty(battleEvent2.sfxName))
			{
				return 0;
			}
			string vfxName = battleEvent2.GetVfxName(entity2 == null || EntityUtility.IsPlayerCampMainControl(entity2.data));
			if (vfxName == string.Empty)
			{
				return 0;
			}
			AudioManager.Play(vfxName);
			return 0;
		}
	}

	public static void AnimatorTimelineEvaluate(EntityHandle entity, float deltaTime = 0f)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return;
		}
		using (new ProfilerScopeName("AnimatorTimelineEvaluate"))
		{
			AnimatorTimelineEvaluateArgs animatorTimelineEvaluateArgs = ClassManager.Get<AnimatorTimelineEvaluateArgs>();
			animatorTimelineEvaluateArgs.deltaTime = deltaTime;
			entity2.Transmit(ETransmitType.AnimatorTimelineEvaluate, animatorTimelineEvaluateArgs);
			animatorTimelineEvaluateArgs.Free();
		}
	}

	public static void PlayEffectEnterWater(EntityHandle entity)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null || !(entity2.state.globalData.lastVelocitySpeed < entity2.data.unitConfig.intowaterEffectSpeed * -1f))
		{
			return;
		}
		Transform rawTransform = entity2.data.transform.GetRawTransform();
		float y = entity2.data.characterControlProperty.waterLevel - rawTransform.position.y;
		if (entity2.data.unitConfig.GetSwimEffect() != null)
		{
			if (entity2.data.unitConfig.GetSwimEffect().Count >= 3)
			{
				MediaPackPlay(entity2.data.unitConfig.GetSwimEffect().get_Item(2), entity, (float)entity2.data.unitConfig.intowaterEffectTime / 1000f, EEffectBindType.World, "", new Vector3(0f, y, 0f));
			}
			if (entity2.data.unitConfig.GetSwimEffect().Count >= 4)
			{
				MediaPackPlay(entity2.data.unitConfig.GetSwimEffect().get_Item(3), entity, (float)entity2.data.unitConfig.intowaterBubbleEffectTime / 1000f, EEffectBindType.Local, "Hips");
			}
		}
	}

	public static void MediaPackPlayOnPosition(string mediaPackName, float time, Vector3 pos, Quaternion rot)
	{
		TDMediaPack media = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (!(media == null))
		{
			EffectManager.GetEffectHandleRef(media.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
			{
				effect.transform.SetParent(null);
				effect.transform.position = pos;
				effect.transform.rotation = rot;
				effect.atomSourceWrap = MediaPackPlayAudioByMediaPack(null, media, effect.transform);
				effect.Play();
				EffectManager.FreeEffectHandleRef(effectRef, (int)(time * 1000f));
			});
		}
	}

	public static void MediaPackPlayWithCustomParam(string mediaPackName, float time, Vector3 pos, Vector3 eulerRotation, Vector3 scale)
	{
		TDMediaPack media = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (!(media == null))
		{
			EffectManager.GetEffectHandleRef(media.GetVfxPrefab(0), Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
			{
				effect.transform.SetParent(null);
				effect.transform.position = pos;
				effect.transform.eulerAngles = eulerRotation;
				effect.transform.localScale = scale;
				effect.atomSourceWrap = MediaPackPlayAudioByMediaPack(null, media, effect.transform);
				effect.Play();
				EffectManager.FreeEffectHandleRef(effectRef, (int)(time * 1000f));
			});
		}
	}

	public static int MediaPackPlay(MediaPackOption option)
	{
		if (string.IsNullOrEmpty(option.packName))
		{
			return 0;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(option.packName);
		if (mediaPack == null)
		{
			return 0;
		}
		EntityHandle entity = option.entity;
		float duration = option.duration;
		Vector3 rotEuler = option.rotEuler;
		EEffectBindType bindType = option.bindType;
		string bindPoint = option.bindPoint;
		Vector3 posOffset = option.posOffset;
		EEffectBindTarget bindTarget = option.bindTarget;
		bool isUseWorldEffectScale = option.isUseWorldEffectScale;
		Action<IEffect> createCallback = option.createCallback;
		EffectTag effectTag = option.effectTag;
		return MediaPackPlay(mediaPack, entity, duration, rotEuler, bindType, bindPoint, posOffset, bindTarget, isUseWorldEffectScale, createCallback, default, 1f, playAudio: true, effectTag);
	}

	public static int MediaPackPlay(string mediaPackName, EntityHandle entity, float time, Vector3 euler, EEffectBindType bindType = EEffectBindType.World, string bindPoint = "", Vector3 pos = default(Vector3), EEffectBindTarget target = EEffectBindTarget.Self, bool isUseWorldEffectScale = false, EffectSourceInfo effectSourceInfo = default(EffectSourceInfo), float playSpeedRatio = 1f, bool playAudio = true, EffectTag effectTag = EffectTag.None)
	{
		if (string.IsNullOrEmpty(mediaPackName))
		{
			return 0;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (mediaPack == null)
		{
			return 0;
		}
		return MediaPackPlay(mediaPack, entity, time, euler, bindType, bindPoint, pos, target, isUseWorldEffectScale, null, effectSourceInfo, playSpeedRatio, playAudio, effectTag);
	}

	public static int MediaPackPlay(TDMediaPack media, EntityHandle entity, float time, Vector3 euler, Vector3 scale, EEffectBindType bindType = EEffectBindType.World, string bindPoint = "", Vector3 pos = default(Vector3), EEffectBindTarget target = EEffectBindTarget.Self, Action<IEffect> callback = null, EffectSourceInfo effectSourceInfo = default(EffectSourceInfo), float playSpeedRatio = 1f, bool playAudio = true, EffectTag effectTag = EffectTag.None)
	{
		if (null == media)
		{
			return 0;
		}
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (!string.IsNullOrEmpty(media.GetVfxPrefab(0)))
		{
			int effectId = EffectManager.GetEffectId();
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			effectTransmitArgs.bindType = bindType;
			effectTransmitArgs.bindPoint = bindPoint;
			effectTransmitArgs.duration = (int)(time * 1000f);
			effectTransmitArgs.euler = euler;
			effectTransmitArgs.path = media.GetVfxPrefab(0);
			effectTransmitArgs.resourceId = media.GetVfxPrefab(0).GetHashCode();
			effectTransmitArgs.offset = pos;
			effectTransmitArgs.bindTarget = target;
			effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
			effectTransmitArgs.isFollowModelLayer = media.vfxHide;
			effectTransmitArgs.onEffectCreated = callback;
			effectTransmitArgs.scale = scale;
			effectTransmitArgs.effectSourceInfo = effectSourceInfo;
			effectTransmitArgs.mediaPackName = media.mediaPackName;
			effectTransmitArgs.ignoreAoiEffectCulling = IsMediaPackEffectNoCulling(effectTransmitArgs.mediaPackName);
			effectTransmitArgs.overrideAudio = !playAudio;
			effectTransmitArgs.playSpeedRatio = playSpeedRatio;
			effectTransmitArgs.effectTag = effectTag;
			entity2?.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
			return effectId;
		}
		if (playAudio && !string.IsNullOrEmpty(media.sfxName))
		{
			string sfxName = media.GetSfxName(entity2 == null || EntityUtility.IsPlayerCampMainControl(entity2.data));
			if (sfxName == string.Empty)
			{
				return 0;
			}
			AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(sfxName);
			audioSourceWrap.SetAutoRelease(isAutoRelease: true);
			if (entity2 != null)
			{
				AliveEntity aliveEntity = entity2.data.owner?.GetEntity<AliveEntity>();
				if (aliveEntity != null)
				{
					audioSourceWrap.SetAudioGameObject(aliveEntity.model.gameObject);
				}
				else
				{
					audioSourceWrap.SetAudioGameObject(entity2.model?.gameObject);
				}
				audioSourceWrap.SetPositionTransform(entity2.data.transform.gameObject.transform);
			}
			else
			{
				audioSourceWrap.SetAudioGameObject((EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.gameObject);
				audioSourceWrap.UpdateSourceWorldPositionOnce(pos, Vector3.forward, Vector3.up);
			}
			audioSourceWrap.Play();
		}
		return 0;
	}

	public static int MediaPackPlay(TDMediaPack media, EntityHandle entity, float time, Vector3 euler, EEffectBindType bindType = EEffectBindType.World, string bindPoint = "", Vector3 pos = default(Vector3), EEffectBindTarget target = EEffectBindTarget.Self, bool isUseWorldEffectScale = false, Action<IEffect> callback = null, EffectSourceInfo effectSourceInfo = default(EffectSourceInfo), float playSpeedRatio = 1f, bool playAudio = true, EffectTag effectTag = EffectTag.None)
	{
		if (null == media)
		{
			return 0;
		}
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (!string.IsNullOrEmpty(media.GetVfxPrefab(0)))
		{
			int effectId = EffectManager.GetEffectId();
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			effectTransmitArgs.bindType = bindType;
			effectTransmitArgs.bindPoint = bindPoint;
			effectTransmitArgs.duration = (int)(time * 1000f);
			effectTransmitArgs.euler = euler;
			effectTransmitArgs.path = media.GetVfxPrefab(0);
			effectTransmitArgs.resourceId = media.GetVfxPrefab(0).GetHashCode();
			effectTransmitArgs.offset = pos;
			effectTransmitArgs.bindTarget = target;
			effectTransmitArgs.rotateType = EEffectRotateType.BindPoint;
			effectTransmitArgs.isFollowModelLayer = media.vfxHide;
			effectTransmitArgs.onEffectCreated = callback;
			effectTransmitArgs.effectSourceInfo = effectSourceInfo;
			effectTransmitArgs.playSpeedRatio = playSpeedRatio;
			if (entity2 != null && entity2.data.unitConfig != null)
			{
				if (isUseWorldEffectScale)
				{
					effectTransmitArgs.scale = Vector3.one * entity2.data.unitConfig.worldEffectScale / 1000f;
				}
				else
				{
					effectTransmitArgs.scale = Vector3.one * entity2.data.unitConfig.effectScale / 1000f;
				}
			}
			else
			{
				effectTransmitArgs.scale = Vector3.one;
			}
			effectTransmitArgs.mediaPackName = media.mediaPackName;
			effectTransmitArgs.ignoreAoiEffectCulling = IsMediaPackEffectNoCulling(effectTransmitArgs.mediaPackName);
			effectTransmitArgs.overrideAudio = !playAudio;
			effectTransmitArgs.effectTag = effectTag;
			entity2?.Transmit(ETransmitType.CreateEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
			return effectId;
		}
		if (playAudio && !string.IsNullOrEmpty(media.sfxName))
		{
			string sfxName = media.GetSfxName(entity2 == null || EntityUtility.IsPlayerCampMainControl(entity2.data));
			if (sfxName == string.Empty)
			{
				return 0;
			}
			AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(sfxName);
			audioSourceWrap.SetAutoRelease(isAutoRelease: true);
			if (entity2 != null)
			{
				AliveEntity aliveEntity = entity2.data.owner?.GetEntity<AliveEntity>();
				if (aliveEntity != null)
				{
					audioSourceWrap.SetAudioGameObject(aliveEntity?.model.gameObject);
				}
				else
				{
					audioSourceWrap.SetAudioGameObject(entity2.model?.gameObject);
				}
				audioSourceWrap.SetPositionTransform(entity2.data.transform.gameObject.transform);
			}
			else
			{
				audioSourceWrap.SetAudioGameObject((EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.model?.gameObject);
				audioSourceWrap.UpdateSourceWorldPositionOnce(pos, Vector3.forward, Vector3.up);
			}
			audioSourceWrap.Play();
		}
		return 0;
	}

	public static void MediaPackRemove(EntityHandle entity, int effectId)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			entity2.Transmit(ETransmitType.RemoveEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
	}

	public static void MediaPackExit(EntityHandle handle, int effectId)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity != null && entity.IsValid())
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			entity.Transmit(ETransmitType.ExitEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
	}

	public static void MediaPackRebind(EntityHandle entity, int effectId, Vector3 pos, EEffectBindType bindType = EEffectBindType.Surround, string bindPoint = "")
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			effectTransmitArgs.bindType = bindType;
			effectTransmitArgs.bindPoint = bindPoint;
			effectTransmitArgs.offset = pos;
			entity2.Transmit(ETransmitType.RebindEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
	}

	public static void ChangeEffectSpeed(EntityHandle entity, float speed, bool resume = false)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			ChangeEffectSpeedArgs changeEffectSpeedArgs = ClassManager.Get<ChangeEffectSpeedArgs>();
			changeEffectSpeedArgs.speed = speed;
			changeEffectSpeedArgs.resume = resume;
			entity2.Transmit(ETransmitType.ChangeEffectSpeed, changeEffectSpeedArgs);
			changeEffectSpeedArgs.Free();
		}
	}

	public static void MediaPackRemoveImmediately(EntityHandle entity, int effectId)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			entity2.Transmit(ETransmitType.RemoveEffectImmediately, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
	}

	private static bool IsMediaPackEffectNoCulling(string mediaPackName)
	{
		return TDGameTable.IsMediaPackEffectIgnoreCulling(mediaPackName);
	}
}
