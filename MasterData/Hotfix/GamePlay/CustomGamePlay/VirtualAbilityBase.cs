using System;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class VirtualAbilityBase : IAbilityCore, IResetable, IVirtualAbilityBase
{
	protected AbilityCfg? m_AbilityCfg;

	protected uint OwnerEntityID;

	protected uint CasterEntityID;

	protected bool IsEnable;

	protected World? OwnerWorld;

	private FAbilityActiveReasonParam m_ActiveReasonParam;

	private const float PredictionKeyTimeout = 8f;

	private Action OnVirtualAbilityInterrupt;

	public EAbilityState CurrentState { get; private set; }

	public int AbilityID => m_AbilityCfg?.AbilityID ?? 0;

	public int GetUsageCount()
	{
		return 1;
	}

	public bool CanAcceptPreInput()
	{
		return true;
	}

	public bool CanBePreInput()
	{
		return false;
	}

	public bool CanBeInterrupted()
	{
		return false;
	}

	public void Execute()
	{
	}

	public bool IsActivating()
	{
		EAbilityState currentState = CurrentState;
		if ((uint)(currentState - 1) <= 2u)
		{
			return true;
		}
		return false;
	}

	public void TryCancelAbility(World world, uint cancelSourceEntityId, bool isClientForced = false)
	{
		FinishVirtualAbility();
		OnVirtualAbilityInterrupt?.Invoke();
	}

	public AbilityCfg GetAbilityCfg()
	{
		return m_AbilityCfg;
	}

	public void Init(World world, int abilityID, uint ownerEntityID, uint casterEntityId, int abilityLevel)
	{
		m_AbilityCfg = LoadAbilityCfg(world, abilityID, abilityLevel);
		OwnerEntityID = ownerEntityID;
		CasterEntityID = casterEntityId;
		OwnerWorld = world;
		RegisterAbilityTrigger();
		CurrentState = EAbilityState.Init;
		CurrentState = EAbilityState.Prepare;
	}

	private AbilityCfg LoadAbilityCfg(World world, int abilityID, int abilityLevel)
	{
		AbilityCfg oneObject = CommonObjectPool.Instance().GetOneObject<AbilityCfg>();
		oneObject.Init(world, abilityID, abilityLevel);
		return oneObject;
	}

	private void RegisterAbilityTrigger()
	{
		if (OwnerWorld != null && m_AbilityCfg != null)
		{
			AbilityUtils.EquipAbilityToEntity(OwnerWorld, OwnerEntityID, m_AbilityCfg.SlotType, this);
		}
	}

	public EAbilityTriggerResult TryActiveAbility(World world, FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		if (m_AbilityCfg == null || OwnerWorld == null)
		{
			return EAbilityTriggerResult.SYS_ERROR;
		}
		if (IsActivating())
		{
			return EAbilityTriggerResult.IS_ACTIVATING;
		}
		if (!world.IsRunningClient())
		{
			return EAbilityTriggerResult.SYS_ERROR;
		}
		if (!CheckPreActive(world, abilityActiveReasonParam))
		{
			return EAbilityTriggerResult.NOT_EXECUTABLE;
		}
		CurrentState = EAbilityState.PreActive;
		return EAbilityTriggerResult.SUCCESS;
	}

	protected virtual bool CheckPreActive(World world, FAbilityActiveReasonParam abilityActiveReasonParam)
	{
		return AbilityUtils.CheckExecutable(world, OwnerEntityID, this, abilityActiveReasonParam);
	}

	private bool CheckActiveCondition(bool isIgnoreCd)
	{
		return CheckBlock();
	}

	private bool CheckBlock()
	{
		if (CheckBlockByTag())
		{
			return CheckBlockByID();
		}
		return false;
	}

	private bool CheckBlockByTag()
	{
		if (m_AbilityCfg == null || OwnerWorld == null || m_AbilityCfg.AbilityTag.Count == 0)
		{
			return true;
		}
		AbilityComponent abilityComponent = OwnerWorld.GetEntity(OwnerEntityID)?.GetComponent<AbilityComponent, Game>();
		if (abilityComponent == null)
		{
			return true;
		}
		for (int i = 0; i < abilityComponent.AbilityCompData.AbilityBases.Count; i++)
		{
			IAbilityCore abilityCore = abilityComponent.AbilityCompData.AbilityBases[i];
			if (abilityCore.IsActivating())
			{
				AbilityCfg abilityCfg = abilityCore.GetAbilityCfg();
				if (abilityCfg != null && abilityCfg.BlockTags.HasAnyTags(OwnerWorld, m_AbilityCfg.AbilityTag))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckBlockByID()
	{
		return true;
	}

	public bool CheckAvailable()
	{
		if (!CheckBlock())
		{
			return false;
		}
		AbilityUtils.AbilityExecuteType abilityExecuteType = AbilityUtils.CheckAbilityExecutable(OwnerWorld, OwnerEntityID, this);
		if ((uint)abilityExecuteType <= 1u)
		{
			return true;
		}
		return false;
	}

	public void OnRemove()
	{
	}

	public void FinishVirtualAbility()
	{
		CurrentState = EAbilityState.Prepare;
		m_ActiveReasonParam = default;
	}

	public EAbilityPhaseInputType GetAbilityInputType()
	{
		return EAbilityPhaseInputType.Default;
	}

	public void HandleInput(EAbilityInputAction inputAction)
	{
	}

	public void RegisterOnVirtualAbilityInterrupt(Action callback)
	{
		OnVirtualAbilityInterrupt = (Action)Delegate.Combine(OnVirtualAbilityInterrupt, callback);
	}

	public void UnregisterOnVirtualAbilityInterrupt(Action callback)
	{
		OnVirtualAbilityInterrupt = (Action)Delegate.Remove(OnVirtualAbilityInterrupt, callback);
	}

	public void PreExecute()
	{
	}

	public void ClientCancelAbilityWhenEntityActorShutdown()
	{
	}

	public void Reset()
	{
		CommonObjectPool.Instance().RecycleToPool(ref m_AbilityCfg);
		OwnerEntityID = 0u;
		CasterEntityID = 0u;
		IsEnable = true;
		CurrentState = EAbilityState.Init;
		OnVirtualAbilityInterrupt = null;
	}
}
