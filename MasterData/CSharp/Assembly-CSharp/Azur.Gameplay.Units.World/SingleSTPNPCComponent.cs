using System;
using Azur.Gameplay.STP;
using Azur.Gameplay.Units.World.UnitRotate;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class SingleSTPNPCComponent : AzurUnitComponent, IWorldUnitViewLifeCycle
{
	private bool m_IsSTPState = true;

	private bool m_IsPlayingSTP;

	private int m_STPId;

	private STPStateComponent m_STPComp;

	private TagAbilityComponent m_TagAbilityComp;

	private UnitRotateComponent m_UnitRotateComp;

	private bool m_HasValidInstance;

	private GameplayTag m_ConversationTag;

	private GameplayTag m_ShopTag;

	private bool m_IsRotating;

	private int m_RotateId;

	private Action m_OnSTPStateComplete;

	private WorldNpc m_NpcUnit => m_Target as WorldNpc;

	private STPUnit m_STPUnit => AzurWorld.STPMgr.GetSTPUnit(m_STPId);

	protected override void OnCreate()
	{
		m_STPComp = m_Target.GetComponent<STPStateComponent>();
		m_TagAbilityComp = m_Target.GetComponent<TagAbilityComponent>();
		m_UnitRotateComp = m_Target.GetComponent<UnitRotateComponent>();
		InitGameplayTag2Check();
	}

	protected override void OnDispose()
	{
		m_STPComp = null;
	}

	public void Init(int stpId)
	{
		m_STPId = stpId;
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		if (!m_HasValidInstance)
		{
			return;
		}
		CheckStateTransition();
		if (m_IsSTPState)
		{
			if (!m_IsPlayingSTP)
			{
				StartSTPState();
			}
			UpdateForSTPState(deltaTime);
		}
	}

	private void StartSTPState()
	{
		if (m_STPUnit != null && (bool)m_STPUnit.STPBehavior)
		{
			m_IsPlayingSTP = true;
			if (!Rotate2STPDirection())
			{
				SetSTPStart();
			}
		}
	}

	private void StopSTPState()
	{
		m_IsPlayingSTP = false;
	}

	public void OnPreWorldUnitViewCreate()
	{
	}

	public void OnPostWorldUnitViewCreate()
	{
		m_HasValidInstance = true;
	}

	public void OnPreWorldUnitViewDestroy()
	{
	}

	public void OnPostWorldUnitViewDestroy()
	{
		m_HasValidInstance = false;
		ResetState();
	}

	private void ResetState()
	{
		m_IsSTPState = false;
		m_IsPlayingSTP = false;
		m_IsRotating = false;
		m_RotateId = 0;
	}

	private void InitGameplayTag2Check()
	{
		m_ConversationTag = new GameplayTag("Conversation");
		m_ShopTag = new GameplayTag("Shop");
	}

	private void CheckStateTransition()
	{
		if (m_IsSTPState)
		{
			if (m_NpcUnit.gameplayTagContainer.HasTag(m_ConversationTag) || m_NpcUnit.gameplayTagContainer.HasTag(m_ShopTag))
			{
				m_IsSTPState = false;
				TryStopSTP();
			}
		}
		else if (!m_NpcUnit.gameplayTagContainer.HasTag(m_ConversationTag) && !m_NpcUnit.gameplayTagContainer.HasTag(m_ShopTag))
		{
			m_IsSTPState = true;
		}
	}

	private void UpdateForSTPState(float dt)
	{
		if (m_IsRotating && m_UnitRotateComp.CheckRotateEnd(m_RotateId))
		{
			OnRotateComplete();
		}
	}

	private bool Rotate2STPDirection()
	{
		if (m_UnitRotateComp == null)
		{
			return false;
		}
		Quaternion rotation = m_STPUnit.STPBehavior.transform.rotation;
		m_RotateId = m_UnitRotateComp.StartRotate(rotation, 180f);
		m_IsRotating = true;
		return true;
	}

	private void OnRotateComplete()
	{
		m_RotateId = 0;
		m_IsRotating = false;
		SetSTPStart();
	}

	private void SetSTPStart()
	{
		STPUnit sTPUnit = m_STPUnit;
		STPAsset sTPAsset = sTPUnit.STPAsset;
		if (m_OnSTPStateComplete == null)
		{
			m_OnSTPStateComplete = OnSTPStateComplete;
		}
		m_STPComp.StartSTPState(sTPUnit.ConfigID, sTPAsset.minPlayTime, sTPAsset.stpActionList, sTPAsset.isRandomAction, m_OnSTPStateComplete);
	}

	private void OnSTPStateComplete()
	{
		StopSTPState();
	}

	private void TryStopSTP()
	{
		if (!m_STPComp.IsSitting)
		{
			m_IsRotating = false;
			m_IsPlayingSTP = false;
			m_STPComp.TryStopSTPState();
		}
	}
}
