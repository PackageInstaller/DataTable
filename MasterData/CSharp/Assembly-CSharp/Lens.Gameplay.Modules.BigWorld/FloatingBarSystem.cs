using System.Threading;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FloatingBarSystem : ISystem, IClass, IDead, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	private bool m_registered;

	private IUpdate _updateImplementation;

	private CancellationTokenSource m_ctsDelayRegistered;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "FloatingBarSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	void IClass.OnReset()
	{
		if (m_registered)
		{
			FloatingBarManager.UnregisterFloatingBar(EFloatingBarType.Default, m_entity);
		}
		m_registered = false;
		if (m_ctsDelayRegistered != null)
		{
			m_ctsDelayRegistered.Cancel();
			m_ctsDelayRegistered.Dispose();
			m_ctsDelayRegistered = null;
		}
		AzurWorld.PetCatchManagerMgr.RemovePetCatchEventHandler(OnPetCatchEventHandler);
	}

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_registered = false;
		m_ctsDelayRegistered = null;
		m_entity = entity;
		if (Macro.OPEN_ENTITY_FRAMES_LOAD)
		{
			m_ctsDelayRegistered = new CancellationTokenSource();
			UniTask.Void(async () =>
			{
				await UniTask.DelayFrame(Random.Range(5, 11), PlayerLoopTiming.FixedUpdate, m_ctsDelayRegistered.Token);
				Register();
				m_ctsDelayRegistered.Dispose();
				m_ctsDelayRegistered = null;
			});
		}
		else
		{
			Register();
		}
		AzurWorld.PetCatchManagerMgr.RegisterPetCatchEventHandler(OnPetCatchEventHandler);
	}

	private void Register()
	{
		if (!m_registered)
		{
			FloatingBarManager.RegisterFloatingBar(EFloatingBarType.Default, m_entity);
			m_registered = true;
		}
	}

	void IDead.OnDead()
	{
		if (m_registered)
		{
			FloatingBarManager.UnregisterFloatingBar(EFloatingBarType.Default, m_entity);
		}
		m_registered = false;
		if (m_ctsDelayRegistered != null)
		{
			m_ctsDelayRegistered.Cancel();
			m_ctsDelayRegistered.Dispose();
			m_ctsDelayRegistered = null;
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("FloatingBarSystem::OnUpdate"))
		{
			if (!m_registered && m_ctsDelayRegistered == null)
			{
				Register();
			}
		}
	}

	void IUpdate.OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.PetStartEnter:
			FloatingBarManager.RegisterPetEnter(EFloatingBarType.Default, m_entity);
			break;
		case ETransmitType.PetStartExit:
			FloatingBarManager.RegisterPetExit(EFloatingBarType.Default, m_entity);
			break;
		case ETransmitType.BattleBloodBarShow:
			Register();
			break;
		default:
			_ = 163;
			break;
		}
	}

	private void OnPetCatchEventHandler(EntityHandle entity, EPetCatchEventType catchEventType, EPetCatchTimelineEventType catchtTimelineEvent)
	{
		if (catchEventType == EPetCatchEventType.Catch_CountChange)
		{
			FloatingBarManager.RegisterMonsterCatchChange(EFloatingBarType.Default, entity);
		}
	}
}
