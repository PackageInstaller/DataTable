#define LOG_WARNING
#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class AbilityPhaseFSMMgr : IResetable
{
	public readonly List<IAbilityPhase> m_SkillPhaseList = new List<IAbilityPhase>();

	private IAbilityPhase? _currentPhase;

	private World _ownerWorld;

	private uint _ownerEntityID;

	private int _abilityID;

	private AbilityBase _abilityBase;

	public IAbilityPhase? CurrentPhase => _currentPhase;

	public bool IsActivating => _currentPhase != null;

	public bool CanAcceptPreInput
	{
		get
		{
			if (_currentPhase == null)
			{
				if (_abilityBase == null)
				{
					Log.Warning("[AbilityPhaseFSMMgr]对一个currentPhase为空的phaseMgr检查是否能接受预输入,abilityBase is null!");
				}
				else
				{
					Log.Warning($"[AbilityPhaseFSMMgr]对一个currentPhase为空的phaseMgr检查是否接受预输入,abilityID:{_abilityBase.AbilityID}");
				}
				return false;
			}
			return _currentPhase.CanAcceptPreInput;
		}
	}

	public bool CanBeInterrupted
	{
		get
		{
			if (_currentPhase == null)
			{
				if (_abilityBase == null)
				{
					Log.Warning("[AbilityPhaseFSMMgr]对一个currentPhase为空的phaseMgr检查是否可打断,abilityBase is null!");
				}
				else
				{
					Log.Warning($"[AbilityPhaseFSMMgr]对一个currentPhase为空的phaseMgr检查是否可打断,abilityID:{_abilityBase.AbilityID}");
				}
				return false;
			}
			return _currentPhase.CanBeInterrupted;
		}
	}

	public void Init(AbilityBase abilityBase, World world, AbilityCfg? m_AbilityCfg, uint OwnerEntityID, int netId, EAbilitySlotType abilitySlotType)
	{
		if (m_AbilityCfg == null || world == null)
		{
			return;
		}
		_ownerEntityID = OwnerEntityID;
		_abilityID = m_AbilityCfg.AbilityID;
		_abilityBase = abilityBase;
		_ownerWorld = world;
		TbAbilityPhaseConfig tbAbilityPhaseConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAbilityPhaseConfig;
		for (int i = 0; i < m_AbilityCfg.SkillPhaseIDList.Count; i++)
		{
			int num = m_AbilityCfg.SkillPhaseIDList[i];
			if (tbAbilityPhaseConfig.Get(num) == null)
			{
				Log.Error($"[AbilityBase] phaseID:{num} not found");
				continue;
			}
			AbilityPhase oneObject = CommonObjectPool.Instance().GetOneObject<AbilityPhase>();
			oneObject.Init(world, num, OwnerEntityID, m_AbilityCfg.AbilityID, netId, abilitySlotType, i == m_AbilityCfg.SkillPhaseIDList.Count - 1);
			m_SkillPhaseList.Add(oneObject);
		}
		_currentPhase = null;
	}

	public void Activate(EAbilityInputAction inputAction)
	{
		if (!IsActivating && m_SkillPhaseList.Count != 0)
		{
			IAbilityPhase next = m_SkillPhaseList[0];
			ChangePhase(next);
		}
	}

	private void MoveNextPhase()
	{
		if (!IsActivating)
		{
			return;
		}
		int num = m_SkillPhaseList.IndexOf(_currentPhase);
		if (num < 0)
		{
			OnEnd();
			Log.Error($"[AbilityPhaseFSMMgr] something wrong, _ownerEntityID:{_ownerEntityID}, _abilityID:{_abilityID}, _currentPhase:{_currentPhase?.AbilityPhaseID ?? 0}");
			return;
		}
		num++;
		if (num >= Enumerable.Count(m_SkillPhaseList) || _currentPhase.Status != EAbilityPhaseStatus.Succ)
		{
			OnEnd();
			return;
		}
		int abilityPhaseID = _currentPhase.AbilityPhaseID;
		IAbilityPhase abilityPhase = m_SkillPhaseList[num];
		EAbilityPhaseSyncType syncType = _currentPhase.SyncType;
		int abilityPhaseID2 = abilityPhase.AbilityPhaseID;
		ChangePhase(abilityPhase);
		if (syncType == EAbilityPhaseSyncType.Server_Notify)
		{
			SendPhaseChangeToOtherClient(abilityPhaseID, abilityPhaseID2, isDebug: true);
		}
	}

	private void ChangePhase(IAbilityPhase next)
	{
		_currentPhase?.OnLeavePhase();
		IAbilityPhase currentPhase = _currentPhase;
		_currentPhase = next;
		_currentPhase.OnEnterPhase();
		_abilityBase?.OnPhaseChange(currentPhase, _currentPhase);
	}

	public void Execute()
	{
		if (_currentPhase != null)
		{
			_currentPhase.Execute();
			if (!_currentPhase.IsActivating())
			{
				MoveNextPhase();
			}
		}
	}

	public void HandleInput(EAbilityInputAction inputAction)
	{
		if (_currentPhase != null)
		{
			_currentPhase.HandleInput(inputAction);
			if (!_currentPhase.IsActivating())
			{
				MoveNextPhase();
			}
		}
	}

	private void OnEnd()
	{
		if (_currentPhase != null)
		{
			_currentPhase.OnLeavePhase();
			if (_currentPhase.SyncType == EAbilityPhaseSyncType.Server_Notify)
			{
				SendPhaseChangeToOtherClient(_currentPhase.AbilityPhaseID, 0);
			}
			_abilityBase.OnPhaseChange(_currentPhase, null);
			_currentPhase = null;
		}
	}

	public void TryCancel()
	{
		if (_currentPhase != null)
		{
			_currentPhase.TryCancel();
			OnEnd();
		}
	}

	public void Reset()
	{
		_currentPhase = null;
		_abilityBase = null;
		for (int num = m_SkillPhaseList.Count - 1; num >= 0; num--)
		{
			IAbilityPhase obj = m_SkillPhaseList[num];
			CommonObjectPool.Instance().RecycleToPool(ref obj);
			m_SkillPhaseList.RemoveAt(num);
		}
	}

	public IAbilityPhase? GetCurrentListenAbilityPhase()
	{
		if (_currentPhase != null)
		{
			return _currentPhase;
		}
		if (m_SkillPhaseList.Count <= 0)
		{
			return null;
		}
		return m_SkillPhaseList[0];
	}

	private void SendPhaseChangeToOtherClient(int BeforePhaseID, int NextPhaseID, bool isDebug = false)
	{
		if (_ownerWorld != null && _ownerWorld.IsRunningDedicatedServer())
		{
			ActorRemoteEvent_SendAbilityInfoNotify oneObject = CommonObjectPool.Instance().GetOneObject<ActorRemoteEvent_SendAbilityInfoNotify>();
			oneObject.AbilityID = _abilityBase.AbilityID;
			oneObject.AbilityOperation = EAbilityOperation.PhaseChange;
			oneObject.targetEntityID = _abilityBase.OwnerEntityID;
			oneObject.CasterEntityID = _abilityBase.OwnerEntityID;
			oneObject.AbilityPhaseChangeInfo = new FAbilityPhaseChangeInfo
			{
				BeforePhaseID = BeforePhaseID,
				NextPhaseID = NextPhaseID
			};
			_ownerWorld.GetEntity(_abilityBase.OwnerEntityID).GetComponent<ActorEventComponent>()?.AddActorRemoteEvent(_ownerWorld, _ownerWorld.GetEntity(_abilityBase.OwnerEntityID), oneObject);
		}
	}

	public void OtherClientHandlePhaseChangeNotify(FAbilityPhaseChangeInfo phaseChangeInfo)
	{
		if (IsActivating)
		{
			if (_currentPhase.IsActivating())
			{
				_currentPhase.TryCancel();
			}
			if (phaseChangeInfo.NextPhaseID == 0)
			{
				OnEnd();
			}
			if (TryFindAbilityPhase(phaseChangeInfo.NextPhaseID, out IAbilityPhase abilityPhase))
			{
				ChangePhase(abilityPhase);
			}
		}
	}

	private bool TryFindAbilityPhase(int id, out IAbilityPhase? abilityPhase)
	{
		abilityPhase = null;
		foreach (IAbilityPhase skillPhase in m_SkillPhaseList)
		{
			if (skillPhase.AbilityPhaseID == id)
			{
				abilityPhase = skillPhase;
				return true;
			}
		}
		return false;
	}
}
