using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntitySoundSystem : ISystem, IClass, IUpdate, ITransmit, IDead
{
	private const string QBF_SUFFIX = "_QBF";

	private const string WATER_SWITCH_GROUP = "Mount_LP";

	private const string SWITCH_STATE_NONE = "None";

	private const string SWITCH_STATE_IDLE = "Idle";

	private const string SWITCH_STATE_RUN = "Run";

	private const string SWITCH_STATE_WATER = "Water";

	private static readonly Dictionary<string, float> s_globalCdPlayTimes = new Dictionary<string, float>();

	private readonly Dictionary<string, float> m_entityCdPlayTimes = new Dictionary<string, float>();

	private readonly List<AudioSourceWrap> m_registeredSources = new List<AudioSourceWrap>();

	private EntityHandle m_entity;

	private string m_currentSwitchState;

	private bool m_IsStayAudioPlaying;

	private AudioSourceWrap m_StayAudioSource;

	private const string FLY_HEIGHT_RTPC = "Height";

	private const string HERO_SWITCH_GROUP_PREFIX = "Switch_";

	private const string HERO_SWITCH_STATE_IN = "In";

	private const string HERO_SWITCH_STATE_OUT = "Out";

	private bool? m_wasMainControlHero;

	public string className { get; set; } = "EntitySoundSystem";

	public bool isUpdateFrameAble { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => true;

	public UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryStart, OnStoryStart);
		entity.GetEntity<AliveEntity>()?.handler?.AddOnLogicActiveChangeHandler(OnLogicActiveChanged);
		return UniTask.CompletedTask;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (args is EntitySoundTransmitArgs entitySoundTransmitArgs)
		{
			switch (type)
			{
			case ETransmitType.PlayEntitySound:
				entitySoundTransmitArgs.result = PlayInternal(entitySoundTransmitArgs);
				break;
			case ETransmitType.CreateEntitySound:
				entitySoundTransmitArgs.result = CreateManagedInternal(entitySoundTransmitArgs);
				break;
			case ETransmitType.StopEntitySound:
				StopInternal(entitySoundTransmitArgs);
				break;
			case ETransmitType.RegisterEntitySound:
				Register(entitySoundTransmitArgs.wrap, entitySoundTransmitArgs.audioRemoveDelayMs);
				break;
			case ETransmitType.UnregisterEntitySound:
				Unregister(entitySoundTransmitArgs.wrap);
				break;
			case ETransmitType.CheckEntitySoundCd:
				entitySoundTransmitArgs.cdPass = CheckCd(entitySoundTransmitArgs.cdKey, entitySoundTransmitArgs.cdSeconds);
				break;
			case ETransmitType.StopAllSound:
				StopAll(entitySoundTransmitArgs.fadeOutMs);
				break;
			}
		}
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnLateUpdate()
	{
		RefreshFlyHeightRTPC();
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		UpdateWaterSwitch();
		RefreshStayAudio();
		RefreshHeroControlState();
	}

	private void UpdateWaterSwitch()
	{
		if (m_entity == null || !m_entity.IsValid())
		{
			return;
		}
		Entity entity = m_entity.entity;
		if (!(entity is AliveEntity aliveEntity) || !IsSwitchTarget(entity) || !IsMainControlled(aliveEntity))
		{
			return;
		}
		string text = ResolveSwitchState(aliveEntity);
		if (text != null && !(text == m_currentSwitchState))
		{
			if (m_currentSwitchState == "Water")
			{
				m_currentSwitchState = ((text == "None") ? "None" : null);
				AudioManager.SetState("Mount_LP", "None");
			}
			else
			{
				m_currentSwitchState = text;
				AudioManager.SetState("Mount_LP", text);
			}
		}
	}

	private bool IsSwitchTarget(Entity entity)
	{
		if (entity is HeroEntity || entity is MountEntity)
		{
			return true;
		}
		if (entity is PetEntity pet)
		{
			return IsMountPet(pet);
		}
		return false;
	}

	private bool IsMountPet(PetEntity pet)
	{
		EntityHandle entityHandle = (pet.GetPlayer()?.GetEntity<PlayerEntity>())?.data?.mountEntity;
		if (entityHandle != null && entityHandle.IsValid())
		{
			return entityHandle.entity == pet;
		}
		return false;
	}

	private bool IsMainControlled(AliveEntity aliveEntity)
	{
		EntityHandle entityHandle = (aliveEntity.GetPlayer()?.GetEntity<PlayerEntity>())?.data?.controllingEntity;
		if (entityHandle != null && entityHandle.IsValid())
		{
			return entityHandle.entity == aliveEntity;
		}
		return false;
	}

	private string ResolveSwitchState(AliveEntity aliveEntity)
	{
		CharacterControlProperty characterControlProperty = aliveEntity.data?.characterControlProperty;
		if (characterControlProperty == null)
		{
			return null;
		}
		if (characterControlProperty.IsInWater())
		{
			if (aliveEntity.state != null && aliveEntity.state.IsSwimming())
			{
				return "None";
			}
			if (!IsFsmMoving(aliveEntity))
			{
				return "Idle";
			}
			return "Water";
		}
		if (!(aliveEntity is MountEntity) && !(aliveEntity is PetEntity))
		{
			if (aliveEntity is HeroEntity)
			{
				EFsmStateType eFsmStateType = aliveEntity.state?.currentFsmStateType ?? EFsmStateType.None;
				if (eFsmStateType != EFsmStateType.Run && eFsmStateType != EFsmStateType.FastRun && eFsmStateType != EFsmStateType.Evade)
				{
					return "Idle";
				}
				return "Run";
			}
			return null;
		}
		EFsmStateType eFsmStateType2 = aliveEntity.state?.currentFsmStateType ?? EFsmStateType.None;
		if (eFsmStateType2 != EFsmStateType.Run && eFsmStateType2 != EFsmStateType.MountSprint && eFsmStateType2 != EFsmStateType.RunWater && eFsmStateType2 != EFsmStateType.SprintW && eFsmStateType2 != EFsmStateType.Fly && eFsmStateType2 != EFsmStateType.FlySprint && eFsmStateType2 != EFsmStateType.FlyIdleUp && eFsmStateType2 != EFsmStateType.FlyIdleDown && eFsmStateType2 != EFsmStateType.GlideMove && eFsmStateType2 != EFsmStateType.GlideSprint && eFsmStateType2 != EFsmStateType.HookFly && eFsmStateType2 != EFsmStateType.HookFlySprint && eFsmStateType2 != EFsmStateType.FlightTravelMove && eFsmStateType2 != EFsmStateType.FlightTravelRush && eFsmStateType2 != EFsmStateType.CoolRunningMove)
		{
			return "Idle";
		}
		return "Run";
	}

	private static bool IsFsmMoving(AliveEntity aliveEntity)
	{
		return ((aliveEntity.state?.currentState?.fsmStateTag).GetValueOrDefault() & EFsmStateTagType.Moving) != 0;
	}

	private void RefreshStayAudio()
	{
		if (m_entity == null || !m_entity.IsValid())
		{
			StopStayAudio();
			return;
		}
		if (!(m_entity.entity is AliveEntity aliveEntity))
		{
			StopStayAudio();
			return;
		}
		bool flag;
		if (aliveEntity is HeroEntity || aliveEntity is MountEntity || aliveEntity is PetEntity)
		{
			int num;
			if (aliveEntity.data.isMainControl && IsMainControlled(aliveEntity))
			{
				HeroData obj = aliveEntity.data as HeroData;
				num = ((obj == null || !obj.IsAIControl) ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			flag = (byte)num != 0;
		}
		else
		{
			flag = false;
		}
		bool flag2 = flag;
		if (flag2)
		{
			flag2 = aliveEntity.data.controlProperty.show;
		}
		if (flag2 && !m_IsStayAudioPlaying)
		{
			PlayStayAudio(aliveEntity);
		}
		else if (!flag2 && m_IsStayAudioPlaying)
		{
			StopStayAudio();
		}
	}

	private void PlayStayAudio(AliveEntity aliveEntity)
	{
		string text;
		if (aliveEntity is HeroEntity heroEntity)
		{
			text = $"Play_SFX_CHAR_{heroEntity.data.configId}_LP";
		}
		else if (aliveEntity is MountEntity mountEntity)
		{
			text = ((mountEntity.data.mountType == EMountType.Kibo) ? $"Play_SFX_Mount_CREAT_{mountEntity.data.configId}_LP" : $"Play_SFX_Mount_Carrier_{mountEntity.data.configId}_LP");
		}
		else
		{
			text = ((!(aliveEntity is PetEntity petEntity)) ? null : $"Play_SFX_CREAT_{petEntity.data.configId}_LP");
		}
		string text2 = text;
		if (!string.IsNullOrEmpty(text2))
		{
			m_IsStayAudioPlaying = true;
			m_StayAudioSource = AudioManager.CreateSource(text2);
			if (m_StayAudioSource.IsValid())
			{
				BindToTarget(m_StayAudioSource, aliveEntity.transform.gameObject);
				m_StayAudioSource.Play();
			}
		}
	}

	private void OnLogicActiveChanged(bool isActive)
	{
		if (!isActive)
		{
			StopStayAudio();
		}
	}

	private void StopStayAudio()
	{
		m_IsStayAudioPlaying = false;
		if (m_StayAudioSource.IsValid())
		{
			AudioManager.FreeSource(m_StayAudioSource);
			m_StayAudioSource = default;
		}
	}

	private void RefreshFlyHeightRTPC()
	{
		if (m_entity == null || !m_entity.IsValid())
		{
			return;
		}
		Entity entity = m_entity.entity;
		if (!(entity is MountEntity mountEntity))
		{
			if (!(entity is PetEntity pet) || !IsMountPet(pet))
			{
				return;
			}
		}
		else if (!MountUtil.CheckMountCanFlyByConfigId(mountEntity.data.configId))
		{
			return;
		}
		RelativeTransform transform = m_entity.entity.transform;
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		WorldSceneManager.GetPositionHeight(position, out var height, out var waterDepth);
		if (Mathf.Approximately(height, float.MinValue))
		{
			return;
		}
		float num = height;
		if (waterDepth > float.MinValue)
		{
			float num2 = height + waterDepth;
			if (num2 > num)
			{
				num = num2;
			}
		}
		AudioManager.SetRTPCValue("Height", Mathf.Max(0f, position.y - num), transform.gameObject);
	}

	private void RefreshHeroControlState()
	{
		if (m_entity != null && m_entity.IsValid() && m_entity.entity is HeroEntity heroEntity)
		{
			bool flag = heroEntity.data.isMainControl && IsMainControlled(heroEntity) && !heroEntity.data.IsAIControl;
			if (flag != (m_wasMainControlHero == true))
			{
				m_wasMainControlHero = flag;
				AudioManager.SetState("Switch_" + heroEntity.data.configId, flag ? "In" : "Out");
			}
		}
	}

	private AudioSourceWrap PlayInternal(EntitySoundTransmitArgs args)
	{
		if (!PassCd(args))
		{
			return default;
		}
		GameObject gameObject = ResolveFollowTarget(args.followTarget);
		string text = AppendArenaSuffix(args.eventName);
		if (string.IsNullOrEmpty(text) || gameObject == null)
		{
			return default;
		}
		AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(text);
		if (!audioSourceWrap.IsValid())
		{
			return default;
		}
		BindToTarget(audioSourceWrap, gameObject);
		if (args.endCallback != null)
		{
			audioSourceWrap.SetEndCallBack(args.endCallback);
		}
		audioSourceWrap.SetAutoRelease(isAutoRelease: true);
		audioSourceWrap.Play();
		return audioSourceWrap;
	}

	private AudioSourceWrap CreateManagedInternal(EntitySoundTransmitArgs args)
	{
		if (!PassCd(args))
		{
			return default;
		}
		GameObject gameObject = ResolveFollowTarget(args.followTarget);
		string text = AppendArenaSuffix(args.eventName);
		if (string.IsNullOrEmpty(text) || gameObject == null)
		{
			return default;
		}
		AudioSourceWrap audioSourceWrap = AudioManager.CreateSource(text);
		if (!audioSourceWrap.IsValid())
		{
			return default;
		}
		BindToTarget(audioSourceWrap, gameObject);
		audioSourceWrap.SetAutoRelease(args.autoRelease);
		Register(audioSourceWrap, args.audioRemoveDelayMs);
		return audioSourceWrap;
	}

	private bool PassCd(EntitySoundTransmitArgs args)
	{
		if (string.IsNullOrEmpty(args.cdKey) || args.cdSeconds <= 0f)
		{
			return true;
		}
		return CheckCd(args.cdKey, args.cdSeconds);
	}

	private void Register(AudioSourceWrap wrap, int audioRemoveDelayMs = 0)
	{
		if (wrap.IsValid())
		{
			if (audioRemoveDelayMs > 0)
			{
				wrap.SetAutoRelease(isAutoRelease: true);
				Singleton<SoundManager>.GetInstance().ScheduleRelease(wrap, audioRemoveDelayMs);
			}
			else
			{
				m_registeredSources.Add(wrap);
			}
		}
	}

	private void Unregister(AudioSourceWrap wrap)
	{
		m_registeredSources.Remove(wrap);
	}

	private void StopInternal(EntitySoundTransmitArgs args)
	{
		AudioSourceWrap wrap = args.wrap;
		Unregister(wrap);
		if (wrap.IsValid())
		{
			if (args.fadeOutMs > 0)
			{
				wrap.SetStopTransitionDuration(args.fadeOutMs);
			}
			wrap.Stop();
			if (!wrap.IsAutoRelease)
			{
				AudioManager.FreeSource(wrap);
			}
		}
	}

	private void StopAll(int fadeOutMs = 300, bool skipAutoRelease = false)
	{
		for (int i = 0; i < m_registeredSources.Count; i++)
		{
			AudioSourceWrap audioSourceWrap = m_registeredSources.get_Item(i);
			if (audioSourceWrap.IsValid() && (!skipAutoRelease || !audioSourceWrap.IsAutoRelease))
			{
				if (fadeOutMs > 0)
				{
					audioSourceWrap.SetStopTransitionDuration(fadeOutMs);
				}
				audioSourceWrap.Stop();
			}
		}
	}

	private bool CheckCd(string key, float cdSeconds)
	{
		float globalTime = TimeManager.globalTime;
		if (m_entityCdPlayTimes.TryGetValue(key, out var value) && globalTime - value < cdSeconds)
		{
			return false;
		}
		m_entityCdPlayTimes.set_Item(key, globalTime);
		return true;
	}

	public static bool CheckGlobalCd(string key, float cdSeconds)
	{
		float globalTime = TimeManager.globalTime;
		if (s_globalCdPlayTimes.TryGetValue(key, out var value) && globalTime - value < cdSeconds)
		{
			return false;
		}
		s_globalCdPlayTimes.set_Item(key, globalTime);
		return true;
	}

	public static string Resolve3PEventName(string eventName)
	{
		if (string.IsNullOrEmpty(eventName) || eventName.EndsWith("_3P"))
		{
			return eventName;
		}
		return eventName + "_3P";
	}

	public static string AppendArenaSuffix(string eventName)
	{
		if (string.IsNullOrEmpty(eventName) || eventName.EndsWith("_QBF"))
		{
			return eventName;
		}
		if (!KiboDuelAPI.IsInKiBoArena())
		{
			return eventName;
		}
		return eventName + "_QBF";
	}

	public void OnDead()
	{
		StopStayAudio();
		StopAll(300, skipAutoRelease: true);
	}

	private void OnStoryStart(EWorldEvent id, VarList args)
	{
		StopAll();
	}

	public void OnReset()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryStart, OnStoryStart);
		for (int i = 0; i < m_registeredSources.Count; i++)
		{
			AudioSourceWrap wrap = m_registeredSources.get_Item(i);
			if (wrap.IsValid())
			{
				wrap.Stop();
				if (!wrap.IsAutoRelease)
				{
					AudioManager.FreeSource(wrap);
				}
			}
		}
		m_registeredSources.Clear();
		m_entityCdPlayTimes.Clear();
		m_currentSwitchState = null;
		if (m_wasMainControlHero == true && m_entity != null && m_entity.IsValid() && m_entity.entity is HeroEntity heroEntity)
		{
			AudioManager.SetState("Switch_" + heroEntity.data.configId, "Out");
		}
		m_wasMainControlHero = null;
		StopStayAudio();
		if (m_entity != null && m_entity.IsValid())
		{
			m_entity.GetEntity<AliveEntity>()?.handler?.RemoveOnLogicActiveChangeHandler(OnLogicActiveChanged);
		}
		m_entity = null;
	}

	private GameObject ResolveFollowTarget(GameObject followTarget)
	{
		if (followTarget != null)
		{
			return followTarget;
		}
		return m_entity?.entity?.transform?.gameObject;
	}

	private static void BindToTarget(AudioSourceWrap wrap, GameObject target)
	{
		wrap.SetAudioGameObject(target);
		wrap.SetPositionTransform(target.transform);
	}
}
