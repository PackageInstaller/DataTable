using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomePetBehaveBase : IHomePetBehave
{
	public enum WorkInnerStatus
	{
		None,
		Work,
		Eating,
		WorkWaiting
	}

	private static Dictionary<Type, Queue<HomePetBehaveBase>> s_Cache = new Dictionary<Type, Queue<HomePetBehaveBase>>();

	protected bool m_AITreeStoped;

	protected HomePet m_Pet;

	private bool m_Started;

	private bool m_Pause;

	private bool m_Stop;

	protected WorkInnerStatus m_WorkStatus;

	private float m_EatingFoodEndTime = -1f;

	public HomePetEntity petEntity => m_Pet.handle?.GetEntity<HomePetEntity>();

	public bool Pause
	{
		get
		{
			return m_Pause;
		}
		set
		{
			if (m_Pause != value && !m_Stop)
			{
				m_Pause = value;
				OnStatusChange();
			}
		}
	}

	public bool Stoped => m_Stop;

	public virtual HomePetBehavePriority Priority => HomePetBehavePriority.Free;

	public virtual HomePetBehaveMutexType MutexType => HomePetBehaveMutexType.One;

	public static T Get<T>(HomePet pet) where T : HomePetBehaveBase
	{
		T val = null;
		Type typeFromHandle = typeof(T);
		val = ((!s_Cache.TryGetValue(typeFromHandle, out var value) || value.Count <= 0) ? (Activator.CreateInstance(typeFromHandle, nonPublic: true) as T) : (value.Dequeue() as T));
		val.m_Pet = pet;
		return val;
	}

	public static void ReleaseT<T>(T behave) where T : IHomePetBehave
	{
		if (behave != null && behave is HomePetBehaveBase behave2)
		{
			Release(behave2);
		}
	}

	public static void Release<T>(T behave) where T : HomePetBehaveBase
	{
		if (behave != null)
		{
			behave.Reset();
			Type typeFromHandle = typeof(T);
			if (!s_Cache.TryGetValue(typeFromHandle, out var value))
			{
				value = new Queue<HomePetBehaveBase>();
				s_Cache.set_Item(typeFromHandle, value);
			}
			value.Enqueue((HomePetBehaveBase)behave);
		}
	}

	private void Reset()
	{
		m_Started = false;
		m_Pause = false;
		m_Stop = false;
		m_Pet = null;
		OnReset();
	}

	protected HomePetBehaveBase()
	{
	}

	public void Start()
	{
		if (m_Started)
		{
			if (m_Pause)
			{
				Pause = false;
			}
		}
		else
		{
			m_Started = true;
			m_Pause = false;
			OnStart();
		}
	}

	public void Stop()
	{
		if (!m_Stop && m_Started)
		{
			m_Stop = true;
			OnStop();
		}
	}

	public void Update()
	{
		OnUpdate();
	}

	protected virtual void OnStatusChange()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected bool _CheckEat()
	{
		if (m_Pet.storeData.canteenId != 0 || m_Pet.storeData.workPause)
		{
			m_WorkStatus = WorkInnerStatus.Eating;
			petEntity.SetTreeBlackboard("isEating", value: true);
			petEntity.SetTreeBlackboard("isWorkPause", value: true);
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "UI/Icon/PetHomeState/tex_icon_homepetstate_eating.png", TDWordsTable.GetValue("ui_home_pet_state_01"));
			return true;
		}
		if (m_Pet.storeData.satietyVal == 0)
		{
			AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "UI/Icon/PetHomeState/tex_icon_homepetstate_hunger.png", TDWordsTable.GetValue("ui_home_pet_state_03"));
		}
		return false;
	}

	protected void _CheckBehaveTreeStatus()
	{
		if (!petEntity.ai.isRunning)
		{
			if (!m_AITreeStoped)
			{
				m_AITreeStoped = true;
				AzurWorld.HomeMgr.HudModule.SetHomePetEatVisible(m_Pet.storeData.guid, visible: false);
			}
		}
		else if (m_AITreeStoped)
		{
			m_AITreeStoped = false;
			AzurWorld.HomeMgr.HudModule.SetHomePetEatVisible(m_Pet.storeData.guid, visible: true);
		}
	}

	protected void _CheckEatComplete()
	{
		if (petEntity.GetTreeBlackboardGeneric<bool>("eatingFood"))
		{
			if (m_EatingFoodEndTime < 0f)
			{
				m_EatingFoodEndTime = Time.realtimeSinceStartup + 1.1f;
				m_Pet.handle.GetEntity<AliveEntity>()?.data.animator.SetBool(AnimParamHash.Fondle, value: true);
				AzurWorld.HomeMgr.HudModule.RefreshPetEatHud(m_Pet.storeData.guid, "UI/Icon/PetHomeState/tex_icon_homepetstate_eating.png", TDWordsTable.GetValue("ui_home_pet_state_02"));
			}
			else if (m_EatingFoodEndTime < Time.realtimeSinceStartup)
			{
				m_EatingFoodEndTime = -1f;
			}
			if (m_EatingFoodEndTime < 0f && (m_Pet.storeData.canteenId == 0 || !m_Pet.storeData.workPause))
			{
				m_WorkStatus = WorkInnerStatus.None;
				petEntity.SetTreeBlackboard("isEating", value: false);
				petEntity.SetTreeBlackboard("isWorkPause", value: false);
				petEntity.SetTreeBlackboard("eatingFood", value: false);
				m_Pet.handle.GetEntity<AliveEntity>()?.data.animator.SetBool(AnimParamHash.Fondle, value: false);
				AzurWorld.HomeMgr.HudModule.RemoveHomePetEat(m_Pet.storeData.guid);
			}
		}
	}
}
