using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class AliveVoiceSystem : ISystem, IClass, ITransmit
{
	private const string SWITCH_GROUP_SKIN = "Switch_VO_Skin_";

	private const string SWITCH_GROUP_STR = "Switch_VO_Left";

	private const string SWITCH_LEFT_STR = "Left";

	private const string SWITCH_NORMAL_STR = "Normal";

	protected EntityHandle m_entity;

	protected string m_voice;

	protected List<int> m_proprietaryKibo;

	protected readonly Dictionary<int, Action<ITransmitArgs>> m_transmitFunc = new Dictionary<int, Action<ITransmitArgs>>();

	private readonly Dictionary<int, float> m_voiceTime = new Dictionary<int, float>();

	private TDBattleMessageUnitrule m_currentRule;

	private AudioSourceWrap m_currentWrap;

	private int m_messageGroup;

	private int m_disableVoiceCounter;

	private ulong m_skinSwitchAkId;

	protected int m_VoiceIndex;

	private bool disableVoice => m_disableVoiceCounter > 0;

	protected abstract bool InBattleField { get; }

	public string className { get; set; } = "AliveVoiceSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_transmitFunc.Add(10, OnAttackHPChange);
		m_transmitFunc.Add(124, PlayVoice_Internal);
		m_transmitFunc.Add(125, StopVoice_Internal);
		m_transmitFunc.Add(126, EnableVoice_Internal);
		m_transmitFunc.Add(127, DisableVoice_Internal);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryStart, OnStoryStart);
		try
		{
			InitSkinSwitchState();
		}
		catch (Exception)
		{
		}
	}

	public virtual void OnReset()
	{
		OnVoiceEnd();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryStart, OnStoryStart);
		if (m_skinSwitchAkId != 0L)
		{
			AkSoundEngine.UnregisterCustomID(m_skinSwitchAkId, out var _);
			m_skinSwitchAkId = 0uL;
		}
		m_entity = null;
		m_voice = null;
		m_proprietaryKibo = null;
		m_currentRule = default;
		m_messageGroup = -1;
		m_disableVoiceCounter = 0;
		if (m_currentWrap.IsValid() && m_currentRule != null)
		{
			m_currentWrap.ManualFree();
		}
		m_currentWrap = default;
		m_transmitFunc.Clear();
		m_voiceTime.Clear();
	}

	public virtual void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (m_transmitFunc.TryGetValue((int)type, out var value))
		{
			value?.Invoke(args);
		}
	}

	public bool PlayVoice(AliveVoiceManager.VoiceType type, string dynamicText = "", bool forcePlay = false)
	{
		if (!CanPlayVoice(type, forcePlay, out var voiceUnitRule, out var sfxPath))
		{
			return false;
		}
		if (voiceUnitRule.messageGroup != 0 && !forcePlay)
		{
			AliveVoiceManager.AddGlobalGroup(m_entity.GetEntity<AliveEntity>().data.entityId, voiceUnitRule, sfxPath, dynamicText);
		}
		else
		{
			PlayVoiceDirectly(voiceUnitRule, sfxPath, dynamicText);
		}
		return true;
	}

	public void PlayVoiceDirectly(TDBattleMessageUnitrule rule, string sfxPath, string dynamicText)
	{
		using BattleInsertionDialogueArg battleInsertionDialogueArg = ClassManager.Get<BattleInsertionDialogueArg>();
		battleInsertionDialogueArg.entityId = m_entity.GetEntity<AliveEntity>().data.entityId;
		battleInsertionDialogueArg.rule = rule;
		battleInsertionDialogueArg.sfxPath = sfxPath;
		battleInsertionDialogueArg.dynamicText = dynamicText;
		battleInsertionDialogueArg.time = TimeManager.globalTime + (float)rule.blockTriggerDuration * 0.001f;
		AzurWorld.InsertionDialogueCoordinator.TryPlay(battleInsertionDialogueArg);
	}

	private void PlayVoice_Internal(ITransmitArgs args)
	{
		if (args is AliveVoiceTransmitArgs aliveVoiceTransmitArgs)
		{
			m_currentRule = aliveVoiceTransmitArgs.rule;
			m_currentWrap = AudioManager.CreateSource(aliveVoiceTransmitArgs.sfxPath);
			m_messageGroup = m_currentRule.messageGroup;
			m_voiceTime.set_Item(m_currentRule.id, aliveVoiceTransmitArgs.time);
			DispatchRule(aliveVoiceTransmitArgs.dynamicText);
			if (!m_currentWrap.IsValid())
			{
				OnVoiceEnd();
				return;
			}
			if (m_entity.entity.data is AliveData { IsMute: not false })
			{
				OnVoiceEnd();
				return;
			}
			AliveVoiceManager.ActivateGlobalGroup(m_messageGroup);
			m_currentWrap.SetAudioGameObject(m_entity.entity.transform.gameObject);
			m_currentWrap.SetPositionTransform(m_entity.entity.transform.gameObject.transform);
			m_currentWrap.SetEndCallBack(OnVoiceEnd);
			m_currentWrap.SetAutoRelease(isAutoRelease: true);
			AudioManager.SetSwitchState("Switch_VO_Left", InBattleField ? "Normal" : "Left", m_currentWrap.GameObjectID);
			m_currentWrap.Play();
		}
	}

	private void StopVoice_Internal(ITransmitArgs args)
	{
		if (m_currentWrap.IsValid())
		{
			m_currentWrap.Stop();
		}
	}

	private void OnVoiceEnd()
	{
		if (m_currentRule != null)
		{
			EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.VoiceStop, VarList.Get() < m_entity.entity.data.entityId < m_currentRule.id);
		}
		AliveVoiceManager.DeactivateGlobalGroup(m_messageGroup);
		m_messageGroup = -1;
		m_currentRule = default;
		m_currentWrap = default;
	}

	private void EnableVoice_Internal(ITransmitArgs args)
	{
		m_disableVoiceCounter--;
	}

	private void DisableVoice_Internal(ITransmitArgs args)
	{
		m_disableVoiceCounter++;
	}

	public virtual bool CanPlayVoice(AliveVoiceManager.VoiceType voiceType, bool forcePlay, out TDBattleMessageUnitrule voiceUnitRule, out string sfxPath)
	{
		voiceUnitRule = default;
		sfxPath = string.Empty;
		if (!m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			return false;
		}
		if (disableVoice)
		{
			return false;
		}
		if (AliveVoiceManager.EnableVoice < 0)
		{
			return false;
		}
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		voiceUnitRule = AliveVoiceManager.GetVoiceUnitRule(voiceType);
		if (voiceUnitRule == null)
		{
			return false;
		}
		if (!forcePlay && voiceUnitRule.messageGroup != 0 && AliveVoiceManager.IsInGlobalGroup(voiceUnitRule.messageGroup))
		{
			return false;
		}
		if (!forcePlay && (m_entity.GetEntity<AliveEntity>().data.aliveState != EEntityAliveState.Alive || m_entity.GetEntity<AliveEntity>().data.aliveProperty.hp <= 0f))
		{
			return false;
		}
		if (!forcePlay && voiceUnitRule.messageTagType == 1 && !BattleManager.IsInBattle(m_entity))
		{
			return false;
		}
		if (!forcePlay && voiceUnitRule.messageTagType == 2 && BattleManager.IsInBattle(m_entity))
		{
			return false;
		}
		int num = RandomUtility.Range(0, voiceUnitRule.GetMessageID().Count);
		m_VoiceIndex = num + 1;
		string text = voiceUnitRule.GetMessageID().get_Item(num);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		if (string.IsNullOrEmpty(m_voice))
		{
			return false;
		}
		sfxPath = text.Replace("{}", m_voice);
		if (m_voiceTime.TryGetValue((int)voiceType, out var value) && value > TimeManager.globalTime)
		{
			return false;
		}
		if (MyRandom.Range(0, 10000) > voiceUnitRule.triggerProbability)
		{
			return false;
		}
		if (m_currentWrap.IsValid() && m_currentRule != null && m_currentRule.priority <= voiceUnitRule.priority)
		{
			return false;
		}
		return true;
	}

	private void DispatchRule(string dynamicText)
	{
		TDBattleMessageUnitrule currentRule = m_currentRule;
		if (currentRule.messageType == 1)
		{
			AliveVoiceManager.DispatcherUnitRuleListener(m_entity.GetEntity<AliveEntity>().data.UUID, m_currentRule.id, m_VoiceIndex, dynamicText);
		}
	}

	private void OnAttackHPChange(ITransmitArgs args)
	{
		AttackHPChangeArgs attackHPChangeArgs = (AttackHPChangeArgs)args;
		if (attackHPChangeArgs.executorEntity != m_entity.GetEntity<AliveEntity>().data.entityId)
		{
			return;
		}
		AliveData data = m_entity.GetEntity<AliveEntity>().data;
		if (data == null)
		{
			return;
		}
		AliveProperty aliveProperty = data.aliveProperty;
		float hp = aliveProperty.hp;
		float maxHp = aliveProperty.maxHp;
		if (!(Mathf.Abs(maxHp) < Mathf.Epsilon))
		{
			if (attackHPChangeArgs.value > 0f)
			{
				OnHeal(attackHPChangeArgs.value, hp, maxHp);
			}
			else if (attackHPChangeArgs.value < 0f)
			{
				OnHurt(0f - attackHPChangeArgs.value, hp, maxHp);
				OnDanger(0f - attackHPChangeArgs.value, hp, maxHp);
			}
		}
	}

	protected virtual void OnHeal(float value, float nowHp, float maxHp)
	{
	}

	protected virtual void OnHurt(float value, float nowHp, float maxHp)
	{
	}

	protected virtual void OnDanger(float value, float nowHp, float maxHp)
	{
	}

	private void OnStoryStart(EWorldEvent id, VarList args)
	{
		if (m_currentWrap.IsValid())
		{
			m_currentWrap.Stop();
		}
	}

	public void InitSkinSwitchState()
	{
		HeroEntity heroEntity = m_entity?.GetEntity<HeroEntity>();
		if (heroEntity?.data == null)
		{
			return;
		}
		m_skinSwitchAkId = AkSoundEngine.GetAkGameObjectID(heroEntity.transform.gameObject);
		AkSoundEngine.RegisterCustomID(m_skinSwitchAkId, heroEntity.transform.gameObject.name, out var _);
		HeroData data = heroEntity.data;
		string text = string.Empty;
		if (GameUtil.IsMainHero(data.configId))
		{
			AvatarData avatarData = data.avatarData;
			if (avatarData != null)
			{
				text = TDBaseTable<TDClothingItemTable, TDClothingItem, int>.GetData(avatarData.GetClothId()).voice;
				text = ((!string.IsNullOrEmpty(text)) ? $"Audio_{data.configId}_{text}" : $"Audio_{data.configId}");
			}
		}
		else
		{
			TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(AzurWorld.heroMgr.GetUsingClothingId(data.UUID, data.configId));
			if (data2.rowOffset != 0)
			{
				text = data2.voice;
			}
			text = ((!string.IsNullOrEmpty(text)) ? $"Audio_{text}" : $"Audio_{data.configId}");
		}
		AudioManager.SetSwitchState(string.Format("{0}{1}", "Switch_VO_Skin_", data.configId), text, heroEntity.transform.gameObject);
	}

	private static string GetMainHeroSkinVoice(TDClothingItem clothingConfig)
	{
		return clothingConfig.voice;
	}

	private static string GetHeroSkinVoice(TDHeroClothing clothingConfig)
	{
		return string.Empty;
	}
}
