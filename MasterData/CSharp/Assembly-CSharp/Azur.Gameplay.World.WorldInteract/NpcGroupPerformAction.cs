using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class NpcGroupPerformAction : WorldInteractActionBase
{
	private int m_ConfigId;

	private int m_EcologyId;

	private NpcGroupPerformData m_PerformData;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryStart, OnStoryStart);
		if (!string.IsNullOrEmpty(Data.overrideParam))
		{
			ParamReader.SetStr(Data.overrideParam);
			m_ConfigId = ParamReader.ReadInt();
			m_PerformData = new NpcGroupPerformData();
			m_PerformData.Init(m_ConfigId);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (m_PerformData != null && (uint)(reason - 1) <= 1u && !AzurWorld.StoryMgr.IsPlaying && !AzurWorld.FreedomDialogMgr.IsPlayBlockingFreedom())
		{
			AzurWorld.EcologyMgr.StartEcology(m_PerformData, out m_EcologyId);
		}
	}

	protected override void OnDestroy()
	{
		KillEcologyAction();
		m_ConfigId = 0;
		m_EcologyId = 0;
		m_PerformData = null;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryStart, OnStoryStart);
		base.OnDestroy();
	}

	private void OnStoryStart(EWorldEvent ev, VarList args)
	{
		KillEcologyAction();
	}

	private void KillEcologyAction()
	{
		if (m_PerformData != null && m_EcologyId != 0 && AzurWorld.EcologyMgr.StopEcology(m_PerformData.GetEcologyActionType(), m_EcologyId))
		{
			m_EcologyId = 0;
		}
	}
}
