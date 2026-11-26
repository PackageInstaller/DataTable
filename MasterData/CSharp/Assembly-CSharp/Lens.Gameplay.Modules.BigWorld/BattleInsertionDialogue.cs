using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattleInsertionDialogue : InsertionDialogueBase
{
	private struct Info
	{
		public int entityId;

		public TDBattleMessageUnitrule rule;

		public string sfxPath;

		public string dynamicText;

		public float time;
	}

	private EDialogueState m_state;

	private List<Info> Infos = new List<Info>();

	private int Counter;

	public override EDialogueModule module => EDialogueModule.LeftSide;

	public override EDialogueSource source => EDialogueSource.Battle;

	public override EDialogueState state => m_state;

	public override bool AllowParallel => true;

	public override void Initialize(InsertionDialogueArgBase args, Action<IInsertionDialogue> playStopCb)
	{
		if (args is BattleInsertionDialogueArg battleInsertionDialogueArg)
		{
			Info item = new Info
			{
				entityId = battleInsertionDialogueArg.entityId,
				rule = battleInsertionDialogueArg.rule,
				sfxPath = battleInsertionDialogueArg.sfxPath,
				dynamicText = battleInsertionDialogueArg.dynamicText,
				time = battleInsertionDialogueArg.time
			};
			Infos.Add(item);
			m_state = EDialogueState.Idle;
			onPlayStopped = playStopCb;
			EventAdapter<EBattleEvents>.instance.RegisterEvent(EBattleEvents.VoiceStop, OnVoiceStop);
			AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogStart);
		}
	}

	public override void AddParallel(InsertionDialogueArgBase args)
	{
		if (!(args is BattleInsertionDialogueArg battleInsertionDialogueArg))
		{
			return;
		}
		Info item = new Info
		{
			entityId = battleInsertionDialogueArg.entityId,
			rule = battleInsertionDialogueArg.rule,
			sfxPath = battleInsertionDialogueArg.sfxPath,
			dynamicText = battleInsertionDialogueArg.dynamicText,
			time = battleInsertionDialogueArg.time
		};
		Infos.Add(item);
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(item.entityId);
		if (aliveEntity != null)
		{
			Counter++;
			using AliveVoiceTransmitArgs aliveVoiceTransmitArgs = ClassManager.Get<AliveVoiceTransmitArgs>();
			aliveVoiceTransmitArgs.rule = item.rule;
			aliveVoiceTransmitArgs.sfxPath = item.sfxPath;
			aliveVoiceTransmitArgs.dynamicText = item.dynamicText;
			aliveVoiceTransmitArgs.time = item.time;
			aliveEntity.entity.Transmit(ETransmitType.PlayVoice, aliveVoiceTransmitArgs);
		}
	}

	public override void Play()
	{
		m_state = EDialogueState.Playing;
		Info info = Infos.get_Item(0);
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(info.entityId);
		if (aliveEntity != null)
		{
			Counter++;
			using AliveVoiceTransmitArgs aliveVoiceTransmitArgs = ClassManager.Get<AliveVoiceTransmitArgs>();
			aliveVoiceTransmitArgs.rule = info.rule;
			aliveVoiceTransmitArgs.sfxPath = info.sfxPath;
			aliveVoiceTransmitArgs.dynamicText = info.dynamicText;
			aliveVoiceTransmitArgs.time = info.time;
			aliveEntity.entity.Transmit(ETransmitType.PlayVoice, aliveVoiceTransmitArgs);
		}
	}

	public override void OnReset()
	{
		EventAdapter<EBattleEvents>.instance.UnregisterEvent(EBattleEvents.VoiceStop, OnVoiceStop);
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Start, OnFreedomDialogStart);
		m_state = EDialogueState.None;
		Infos.Clear();
		Counter = 0;
		onPlayStopped = null;
	}

	public override bool IsSameDialogue(InsertionDialogueArgBase args)
	{
		return false;
	}

	public override void Stop()
	{
		m_state = EDialogueState.Stopping;
		Singleton<AliveVoiceManager>.Instance.StopAll();
		foreach (Info info in Infos)
		{
			EntityManager.GetAliveEntity(info.entityId)?.entity.Transmit(ETransmitType.StopVoice, null);
		}
	}

	public override void StopImmediately()
	{
		m_state = EDialogueState.Stopping;
		Singleton<AliveVoiceManager>.Instance.StopAll();
		foreach (Info info in Infos)
		{
			EntityManager.GetAliveEntity(info.entityId)?.entity.Transmit(ETransmitType.StopVoice, null);
		}
	}

	private void OnStop()
	{
		Counter--;
		if (Counter == 0)
		{
			m_state = EDialogueState.Idle;
			onPlayStopped?.Invoke(this);
		}
	}

	private void OnVoiceStop(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.VoiceStop)
		{
			OnStop();
		}
	}

	private void OnFreedomDialogStart(EFreedomDialogEvent id, VarList args)
	{
		StopImmediately();
	}

	public override string ToString()
	{
		return $"BattleInsertionDialogue:curState:{state}";
	}
}
