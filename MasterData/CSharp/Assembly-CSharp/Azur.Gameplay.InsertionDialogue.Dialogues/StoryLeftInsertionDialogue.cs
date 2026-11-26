using System;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;

namespace Azur.Gameplay.InsertionDialogue.Dialogues;

public class StoryLeftInsertionDialogue : InsertionDialogueBase
{
	private EDialogueState m_State;

	private bool m_HasStarted;

	public override EDialogueModule module => EDialogueModule.LeftSide;

	public override EDialogueSource source => EDialogueSource.Story;

	public override EDialogueState state => m_State;

	public override bool AllowParallel => false;

	public int freedomDialogId { get; private set; }

	public IExternalCallbackParam freedomDialogueCbParam { get; private set; }

	public override void Initialize(InsertionDialogueArgBase args, Action<IInsertionDialogue> playStopCb)
	{
		if (args is StoryLeftInsertionDialogueArg { isValid: not false } storyLeftInsertionDialogueArg)
		{
			freedomDialogId = storyLeftInsertionDialogueArg.freedomDialogId;
			freedomDialogueCbParam = storyLeftInsertionDialogueArg.freedomDialogueCbParam;
			onPlayStopped = playStopCb;
			m_State = EDialogueState.Idle;
			m_HasStarted = false;
			AzurWorld.FreedomDialogMgr.RegisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogueStop);
		}
	}

	public override void AddParallel(InsertionDialogueArgBase args)
	{
	}

	public override bool IsSameDialogue(InsertionDialogueArgBase args)
	{
		if (args is StoryLeftInsertionDialogueArg storyLeftInsertionDialogueArg)
		{
			return storyLeftInsertionDialogueArg.freedomDialogId == freedomDialogId;
		}
		return false;
	}

	public override void Play()
	{
		m_HasStarted = true;
		AzurWorld.FreedomDialogMgr.PlayFreedomDialog(freedomDialogId, freedomDialogueCbParam);
		m_State = EDialogueState.Playing;
	}

	public override void Stop()
	{
		AzurWorld.FreedomDialogMgr.StopFreedomDialog(freedomDialogId, skipAnim: true);
		m_State = EDialogueState.Stopping;
	}

	public override void StopImmediately()
	{
		AzurWorld.FreedomDialogMgr.StopFreedomDialog(freedomDialogId, skipAnim: true);
		if (m_State != EDialogueState.Idle)
		{
			OnStop();
		}
	}

	public override void OnStopPending()
	{
		IExternalCallbackParam externalCallbackParam = freedomDialogueCbParam;
		int cfgId = freedomDialogId;
		externalCallbackParam.OnPlayStart(succeed: false, cfgId);
		externalCallbackParam.OnPlayEnd(succeed: true, cfgId);
	}

	public override void OnReset()
	{
		AzurWorld.FreedomDialogMgr.UnregisterEvent(EFreedomDialogEvent.Stop, OnFreedomDialogueStop);
		m_State = EDialogueState.None;
		onPlayStopped = null;
		if (!m_HasStarted && freedomDialogueCbParam != null)
		{
			ClassManager.Free(freedomDialogueCbParam);
		}
		freedomDialogueCbParam = null;
		m_HasStarted = false;
	}

	public override string ToString()
	{
		return $"StoryLeftInsertionDialogue:freedomDialogueId:{freedomDialogId},curState:{state}";
	}

	private void OnFreedomDialogueStop(EFreedomDialogEvent id, VarList varList)
	{
		if (id == EFreedomDialogEvent.Stop && varList.GetInt(0) == freedomDialogId)
		{
			OnStop();
		}
	}

	private void OnStop()
	{
		m_State = EDialogueState.Idle;
		onPlayStopped?.Invoke(this);
	}
}
