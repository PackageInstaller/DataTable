using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseWorldPlayAnimationHandler : IClass
{
	protected bool m_IsWeaponShowing;

	protected const float CROSS_ANIM_TIME = 0.1f;

	protected const float WEAPON_APPEAR_TIME = 0.5f;

	protected const float WEAPON_DISAPPEAR_TIME = 1f;

	protected WorldEntity m_WorldEntity;

	protected string m_AnimName;

	protected float m_MaxTime;

	protected Action<bool> m_EndCall;

	protected Action<bool> m_PreloadFinishCall;

	protected float m_PassTime;

	protected bool m_HaveListenStateChange;

	protected int m_WeaponID;

	protected int m_BindModelHandlerID;

	protected List<ReferenceClipLoadTaskHandle> m_ClipLoadTaskHandleList;

	private Action<int, StateNotifyType, string> m_StateChangeHandler;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int ID { get; private set; }

	public bool IsEnd { get; private set; }

	public bool IsStop { get; private set; }

	public bool IsPreloading { get; private set; }

	public bool IsValid => ID > 0;

	protected bool IsWeaponInited => m_BindModelHandlerID != 0;

	public virtual void OnReset()
	{
		ReleaseClipLoadTaskHandles();
		RecycleWeapon();
		m_WeaponID = 0;
		RemoveStateChangeListener();
		ID = 0;
		IsEnd = false;
		IsStop = false;
		IsPreloading = false;
		m_WorldEntity = null;
		m_AnimName = null;
		m_MaxTime = 0f;
		m_EndCall = null;
		m_PreloadFinishCall = null;
		m_PassTime = 0f;
		m_IsWeaponShowing = false;
	}

	public void Init(WorldEntity owner, int id)
	{
		if (m_StateChangeHandler == null)
		{
			m_StateChangeHandler = OnStateChange;
		}
		m_WorldEntity = owner;
		ID = id;
		OnInit();
	}

	public void PlayAnimation(string animName, float maxTime = 0f, Action<bool> endCall = null, Action<bool> preloadFinishCall = null, int weaponId = 0)
	{
		m_AnimName = animName;
		m_MaxTime = maxTime;
		m_EndCall = endCall;
		m_PreloadFinishCall = preloadFinishCall;
		m_WeaponID = weaponId;
		PreloadAnim();
	}

	public void Update(float deltaTime)
	{
		if (IsPreloading)
		{
			CheckPreloadStatus();
			return;
		}
		m_PassTime += deltaTime;
		OnUpdate(deltaTime);
	}

	public void Stop()
	{
		if (!IsEnd && !IsStop)
		{
			IsStop = true;
			OnStop();
		}
	}

	protected void PreloadAnim()
	{
		IsPreloading = true;
		OnPreloadAnim();
		CheckPreloadStatus();
	}

	protected void PreloadAnim(string animStateName)
	{
		ReferenceClipLoadTaskHandle item = AnimatorControllerManager.AsyncLoadClip(m_WorldEntity.worldData.controllerHash, animStateName, StatePriority.Lod1);
		if (item.isValid)
		{
			if (m_ClipLoadTaskHandleList == null)
			{
				m_ClipLoadTaskHandleList = new List<ReferenceClipLoadTaskHandle>();
			}
			m_ClipLoadTaskHandleList.Add(item);
		}
	}

	protected void Start()
	{
		AddStateChangeListener();
		InitWeapon();
		OnStart();
	}

	protected void End(bool success)
	{
		RemoveStateChangeListener();
		if (IsStop)
		{
			success = false;
		}
		PreloadFinish(!IsPreloading);
		if (m_EndCall != null)
		{
			Action<bool> endCall = m_EndCall;
			m_EndCall = null;
			endCall(success);
		}
		OnEnd();
		IsEnd = true;
		ReleaseClipLoadTaskHandles();
		IsPreloading = false;
	}

	protected void ReleaseClipLoadTaskHandles()
	{
		if (m_ClipLoadTaskHandleList == null)
		{
			return;
		}
		foreach (ReferenceClipLoadTaskHandle clipLoadTaskHandle in m_ClipLoadTaskHandleList)
		{
			clipLoadTaskHandle.Release();
		}
		m_ClipLoadTaskHandleList.Clear();
	}

	protected void AddStateChangeListener()
	{
		if (!m_HaveListenStateChange)
		{
			m_HaveListenStateChange = true;
			m_WorldEntity.handler.animatorStateChangeHandler.Add(m_StateChangeHandler);
		}
	}

	protected void RemoveStateChangeListener()
	{
		if (m_HaveListenStateChange)
		{
			m_HaveListenStateChange = false;
			m_WorldEntity.handler.animatorStateChangeHandler.Remove(m_StateChangeHandler);
		}
	}

	protected string GetAnimCenterStateName()
	{
		return "Idle";
	}

	protected string GetLogicCenterStateParamName()
	{
		return "Idle";
	}

	protected void CheckPreloadStatus()
	{
		if (m_ClipLoadTaskHandleList != null)
		{
			foreach (ReferenceClipLoadTaskHandle clipLoadTaskHandle in m_ClipLoadTaskHandleList)
			{
				if (clipLoadTaskHandle.status != ReferenceClipLoadStatus.Completed)
				{
					return;
				}
			}
		}
		IsPreloading = false;
		PreloadFinish(complete: true);
		Start();
	}

	protected void PreloadFinish(bool complete)
	{
		if (m_PreloadFinishCall != null)
		{
			m_PreloadFinishCall(complete);
		}
		m_PreloadFinishCall = null;
	}

	protected void InitWeapon()
	{
		if (m_WeaponID != 0 && m_WorldEntity.worldData.BindModelContainer != null)
		{
			m_IsWeaponShowing = true;
			m_BindModelHandlerID = m_WorldEntity.worldData.BindModelContainer.Bind(m_WeaponID, followAnimation: true);
			HideWeapon();
		}
	}

	protected void RecycleWeapon()
	{
		if (m_BindModelHandlerID != 0 && m_WorldEntity.worldData.BindModelContainer != null)
		{
			m_WorldEntity.worldData.BindModelContainer.Unbind(m_BindModelHandlerID, 1f);
			m_BindModelHandlerID = 0;
		}
	}

	protected void ShowWeapon()
	{
		if (m_BindModelHandlerID != 0 && m_WorldEntity.worldData.BindModelContainer != null)
		{
			m_WorldEntity.worldData.BindModelContainer.SetActive(active: true);
			m_IsWeaponShowing = true;
		}
	}

	protected void HideWeapon()
	{
		if (m_BindModelHandlerID != 0 && m_WorldEntity.worldData.BindModelContainer != null)
		{
			m_WorldEntity.worldData.BindModelContainer.SetActive(active: false);
			m_IsWeaponShowing = false;
		}
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnPreloadAnim()
	{
	}

	protected virtual void OnStart()
	{
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	protected virtual void OnStateChange(int layer, StateNotifyType type, string stateName)
	{
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnEnd()
	{
	}
}
