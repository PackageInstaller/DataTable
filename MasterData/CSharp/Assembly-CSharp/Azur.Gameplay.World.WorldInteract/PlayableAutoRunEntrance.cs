using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class PlayableAutoRunEntrance : WorldInteractActionBase
{
	private int m_PlayableId;

	private int m_CreatedTargetEntityId;

	public override void InitAction(WorldInteractObject interact)
	{
		string overrideParam = Data.overrideParam;
		if (!string.IsNullOrEmpty(overrideParam) && int.TryParse(overrideParam, out m_PlayableId) && TDBaseTable<TDPlayableTable, TDPlayable, int>.GetData(m_PlayableId) == null)
		{
			MJLog.LogError("自动创建玩法交互初始化失败,找不到对应id的玩法:{0}", m_PlayableId, ELogModule.Playable);
			m_PlayableId = 0;
		}
		RefreshPresentationAvailability();
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!base.CanTrigger(inRange, data))
		{
			return false;
		}
		if (m_PlayableId == 0)
		{
			return false;
		}
		return ShouldShowEntrance();
	}

	protected override void OnDestroy()
	{
		UnregisterPlayableStateCallback();
		DestroyCreatedPlayableUnit();
		m_PlayableId = 0;
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			CheckAndAutoStart();
		}
	}

	private void CheckAndAutoStart()
	{
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null || m_PlayableId == 0)
		{
			return;
		}
		PlayableUnit playableUnit = GetCreatedPlayableUnit();
		if (playableUnit == null)
		{
			playableUnit = AzurWorld.PlayableUnitMgr.CreateUnit(m_PlayableId, worldEntity.GetTransform().position, EPlayableCreateReason.InteractAutoRun, 0, isDisableNodeAoiMode: true);
			if (playableUnit == null)
			{
				return;
			}
			m_CreatedTargetEntityId = playableUnit.id;
		}
		AutoRunPlayableModuleController autoRunPlayableModuleController = playableUnit.GetComponent<AutoRunPlayableModuleController>();
		if (autoRunPlayableModuleController == null)
		{
			autoRunPlayableModuleController = playableUnit.AddComponent<AutoRunPlayableModuleController>();
		}
		autoRunPlayableModuleController?.StartPlayable();
		RegisterPlayableStateCallback();
		RefreshPresentationAvailability();
	}

	private PlayableUnit GetCreatedPlayableUnit()
	{
		if (m_PlayableId == 0)
		{
			return null;
		}
		return AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId);
	}

	private void DestroyCreatedPlayableUnit()
	{
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_CreatedTargetEntityId);
		if (unit != null)
		{
			if (unit.isRunning)
			{
				AzurWorld.PlayableUnitMgr.TryStopPlayable(unit);
			}
			AzurWorld.PlayableUnitMgr.DestroyUnit(unit);
		}
		m_CreatedTargetEntityId = 0;
	}

	protected virtual void RefreshPresentationAvailability()
	{
		Owner?.SetPresentationAvailable(ShouldShowEntrance());
	}

	protected bool ShouldShowEntrance()
	{
		if (m_PlayableId == 0)
		{
			return false;
		}
		if (!PlayableUnitHelper.CheckPlayableUnitExists(m_PlayableId) || PlayableUnitHelper.CheckPlayableFinish(m_PlayableId) || PlayableUnitHelper.CheckAllRewardClaimed(m_PlayableId) || AzurWorld.PlayableUnitMgr.IsPlayableRunning(m_PlayableId))
		{
			return false;
		}
		return true;
	}

	private void RegisterPlayableStateCallback()
	{
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_CreatedTargetEntityId);
		if (unit?.node != null)
		{
			unit.node.OnPlayableSetStepEvent -= OnPlayableSetStep;
			unit.node.OnPlayableSetStepEvent += OnPlayableSetStep;
			unit.node.OnPlayableStartEvent -= OnPlayableStart;
			unit.node.OnPlayableStartEvent += OnPlayableStart;
			unit.node.OnPlayableStopEvent -= OnPlayableStop;
			unit.node.OnPlayableStopEvent += OnPlayableStop;
		}
	}

	private void UnregisterPlayableStateCallback()
	{
		PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(m_CreatedTargetEntityId);
		if (unit?.node != null)
		{
			unit.node.OnPlayableSetStepEvent -= OnPlayableSetStep;
			unit.node.OnPlayableStartEvent -= OnPlayableStart;
			unit.node.OnPlayableStopEvent -= OnPlayableStop;
		}
	}

	private void OnPlayableSetStep(PlayableUnit unit, int step)
	{
		RefreshPresentationAvailability();
	}

	private void OnPlayableStart(PlayableUnit unit)
	{
		RefreshPresentationAvailability();
	}

	private void OnPlayableStop(PlayableUnit unit)
	{
		RefreshPresentationAvailability();
	}
}
