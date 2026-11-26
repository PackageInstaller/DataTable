using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Azur.Gameplay.World;

public class WorldAnimHandlerManager
{
	private class PlayAnimCallbackProcessor
	{
		private EntityHandle m_EntityHandle;

		private VATInstance m_Instance;

		private string m_AnimStateName;

		private Action m_Callback;

		private bool m_Inited;

		private bool m_EntityRegistered;

		private Action<int, StateNotifyType, string> m_EntityStateChangeHandler;

		private bool m_VATRegistered;

		private Action<string> m_VATStateExitHandler;

		public bool Play(EntityHandle entityHandle, string animStateName, float crossFadeTime, float atNormalizedTime, Action callback)
		{
			m_EntityHandle = entityHandle;
			m_AnimStateName = animStateName;
			m_Callback = callback;
			WorldEntity entity = m_EntityHandle.GetEntity<WorldEntity>();
			if (!entity.data.animator.HasState(animStateName))
			{
				return false;
			}
			entity.data.animator.CrossFade(animStateName, crossFadeTime, -1, atNormalizedTime);
			EntityRegisterStateChange(entity);
			m_Inited = true;
			return true;
		}

		public bool Play(VATInstance instance, string animStateName, float crossFadeTime, float atNormalizedTime, Action callback)
		{
			m_Instance = instance;
			m_AnimStateName = animStateName;
			m_Callback = callback;
			instance.PlayAnimAtNormalizedTime(animStateName, crossFadeTime, atNormalizedTime);
			VATRegisterStateExit(instance);
			m_Inited = true;
			return true;
		}

		public void OnSwitchViewType(EntityHandle entityHandle)
		{
			if (m_Inited)
			{
				VATDeregisterStateExit();
				m_Instance = null;
				m_EntityHandle = entityHandle;
				EntityRegisterStateChange(entityHandle.entity);
			}
		}

		public void OnSwitchViewType(VATInstance instance)
		{
			if (m_Inited)
			{
				EntityDeregisterStateChange();
				m_Instance = instance;
				m_EntityHandle = null;
				VATRegisterStateExit(instance);
			}
		}

		public void Clear()
		{
			EntityDeregisterStateChange();
			VATDeregisterStateExit();
			m_Inited = false;
			m_EntityHandle = null;
			m_AnimStateName = null;
			m_Callback = null;
		}

		private void EntityRegisterStateChange(Entity entity)
		{
			if (!m_EntityRegistered)
			{
				if (m_EntityStateChangeHandler == null)
				{
					m_EntityStateChangeHandler = EntityOnAnimStateChange;
				}
				entity.handler.animatorStateChangeHandler.Add(m_EntityStateChangeHandler);
				m_EntityRegistered = true;
			}
		}

		private void EntityDeregisterStateChange()
		{
			if (m_EntityHandle != null && m_EntityHandle.IsValid() && m_EntityRegistered)
			{
				if (m_EntityStateChangeHandler == null)
				{
					m_EntityStateChangeHandler = EntityOnAnimStateChange;
				}
				m_EntityHandle.entity.handler.animatorStateChangeHandler.Remove(m_EntityStateChangeHandler);
				m_EntityRegistered = false;
			}
		}

		private void EntityOnAnimStateChange(int layer, StateNotifyType type, string stateName)
		{
			if (layer == 0 && type == StateNotifyType.Exit && stateName == m_AnimStateName)
			{
				m_Callback?.Invoke();
				Clear();
			}
		}

		private void VATRegisterStateExit(VATInstance instance)
		{
			if (!m_VATRegistered)
			{
				if (m_VATStateExitHandler == null)
				{
					m_VATStateExitHandler = VATOnAnimStateExit;
				}
				instance.AddStateExitListener(m_VATStateExitHandler);
				m_VATRegistered = true;
			}
		}

		private void VATDeregisterStateExit()
		{
			if ((bool)m_Instance && m_VATRegistered)
			{
				if (m_VATStateExitHandler == null)
				{
					m_VATStateExitHandler = VATOnAnimStateExit;
				}
				m_Instance.RemoveStateExitListener(m_VATStateExitHandler);
				m_VATRegistered = false;
			}
		}

		private void VATOnAnimStateExit(string stateName)
		{
			if (stateName == m_AnimStateName)
			{
				m_Callback?.Invoke();
				Clear();
			}
		}
	}

	public const float WEAPON_DISAPPEAR_TIME = 1f;

	private int m_SelfIncreaseHandlerId;

	private SceneComponent m_SceneComp;

	private WorldUnitAnimComponent m_AnimComp;

	private PlayAnimCallbackProcessor m_PlayAnimCallbackProcessor;

	private List<(WorldAnimHandlerBase, Action<bool>)> m_WorldAnimHandlerList;

	private Action<int, bool> m_ThisOnGroupComplete;

	public SceneComponent SceneComp => m_SceneComp;

	public void Init(SceneComponent sceneComp, WorldUnitAnimComponent animComp)
	{
		m_SceneComp = sceneComp;
		m_AnimComp = animComp;
		m_WorldAnimHandlerList = new List<(WorldAnimHandlerBase, Action<bool>)>(2);
		m_SelfIncreaseHandlerId = 0;
		m_ThisOnGroupComplete = OnGroupComplete;
	}

	public void Clear()
	{
		if (m_WorldAnimHandlerList != null)
		{
			for (int i = 0; i < m_WorldAnimHandlerList.Count; i++)
			{
				ClassManager.Free(m_WorldAnimHandlerList.get_Item(i).Item1);
			}
			m_WorldAnimHandlerList.Clear();
			m_WorldAnimHandlerList = null;
		}
		m_AnimComp = null;
		m_SceneComp = null;
		m_PlayAnimCallbackProcessor = null;
		m_SelfIncreaseHandlerId = 0;
		m_ThisOnGroupComplete = null;
	}

	public int PlayWorldAnimGroup(string animName, float waitTime = 0f, int weaponId = 0, Action<bool> onGroupComplete = null, float crossFadeTime = 0.2f)
	{
		int num = 0;
		bool flag = false;
		WorldAnimHandlerBase worldAnimHandlerBase = null;
		if (HasLoopAnim(animName))
		{
			worldAnimHandlerBase = ClassManager.Get<WorldAnimLoop>();
			flag = true;
		}
		else if (HasAnim(animName))
		{
			worldAnimHandlerBase = ClassManager.Get<WorldAnimOnce>();
			flag = true;
		}
		if (flag)
		{
			num = GetNewHandlerId();
			worldAnimHandlerBase.Init(num, this);
			m_WorldAnimHandlerList.Add((worldAnimHandlerBase, onGroupComplete));
			worldAnimHandlerBase.PlayAnim(animName, waitTime, weaponId, m_ThisOnGroupComplete, crossFadeTime);
		}
		else
		{
			onGroupComplete?.Invoke(obj: false);
		}
		return num;
	}

	public bool StopWorldAnimGroup(int handlerId)
	{
		int num = FindHandler(handlerId);
		if (num == -1)
		{
			return true;
		}
		m_WorldAnimHandlerList.get_Item(num).Item1.ForceComplete(needCompleteCB: true);
		return false;
	}

	private void RecycleAnimationHandler(int handlerId, bool success = false, bool triggerCallback = false)
	{
		int num = FindHandler(handlerId);
		if (num >= 0 && m_WorldAnimHandlerList != null)
		{
			(WorldAnimHandlerBase, Action<bool>) tuple = m_WorldAnimHandlerList.get_Item(num);
			tuple.Item1.ForceComplete(needCompleteCB: false);
			m_WorldAnimHandlerList.RemoveAt(num);
			if (triggerCallback)
			{
				tuple.Item2?.Invoke(success);
			}
			ClassManager.Free(tuple.Item1);
		}
	}

	public void Update(float dt)
	{
		if (m_WorldAnimHandlerList != null)
		{
			for (int i = 0; i < m_WorldAnimHandlerList.Count; i++)
			{
				m_WorldAnimHandlerList.get_Item(i).Item1.Update(dt);
			}
		}
	}

	public void OnSwitchViewType(bool isEntity2VATInstance)
	{
		WorldEntity instance2;
		if (isEntity2VATInstance)
		{
			if (m_SceneComp.TryGetCertainInstance<VATInstance>(ESceneViewType.WorldInstance, out var instance))
			{
				m_PlayAnimCallbackProcessor?.OnSwitchViewType(instance);
			}
			ForceCompleteWeaponBoundAnim();
		}
		else if (m_SceneComp.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out instance2))
		{
			m_PlayAnimCallbackProcessor?.OnSwitchViewType(instance2.BindHandle);
		}
	}

	private void OnGroupComplete(int handlerId, bool success)
	{
		RecycleAnimationHandler(handlerId, success, triggerCallback: true);
	}

	private void ForceCompleteWeaponBoundAnim()
	{
		if (m_WorldAnimHandlerList == null)
		{
			return;
		}
		for (int num = m_WorldAnimHandlerList.Count - 1; num >= 0; num--)
		{
			(WorldAnimHandlerBase, Action<bool>) tuple = m_WorldAnimHandlerList.get_Item(num);
			if (tuple.Item1.BindWeaponHandlerId != 0)
			{
				tuple.Item1.ForceComplete(needCompleteCB: true);
			}
		}
	}

	private int FindHandler(int handlerId)
	{
		if (m_WorldAnimHandlerList == null)
		{
			return -1;
		}
		for (int i = 0; i < m_WorldAnimHandlerList.Count; i++)
		{
			if (m_WorldAnimHandlerList.get_Item(i).Item1.HandlerId == handlerId)
			{
				return i;
			}
		}
		return -1;
	}

	public bool PlayAnim(string animName, float crossFadeTime = 0.2f, float atNormalizedTime = 0f, Action onComplete = null, EWorldAnimHandlerPlayAnimType playType = EWorldAnimHandlerPlayAnimType.Default)
	{
		bool flag = false;
		switch (playType)
		{
		case EWorldAnimHandlerPlayAnimType.Default:
			flag = PlayAnimWithEntity(animName, crossFadeTime, atNormalizedTime, onComplete);
			if (!flag)
			{
				flag = PlayAnimWithVATInstance(animName, crossFadeTime, atNormalizedTime, onComplete);
			}
			break;
		case EWorldAnimHandlerPlayAnimType.Entity:
			flag = PlayAnimWithEntity(animName, crossFadeTime, atNormalizedTime, onComplete);
			break;
		case EWorldAnimHandlerPlayAnimType.VATInstance:
			flag = PlayAnimWithVATInstance(animName, crossFadeTime, atNormalizedTime, onComplete);
			break;
		default:
			MJLog.LogError("PlayAnim: 播放动画类型错误: {0}", playType, ELogModule.VAT);
			break;
		}
		return flag;
	}

	public void Back2Idle()
	{
		PlayAnim(m_AnimComp.CurrentIdle);
	}

	public float GetAnimLength(string animName)
	{
		VATInstance instance;
		float length;
		if (TryGetEntity(out var entity))
		{
			float? animatorStateLength = entity.data.animator.GetAnimatorStateLength(animName, 0);
			if (animatorStateLength.HasValue && animatorStateLength.Value != 0f)
			{
				return animatorStateLength.Value;
			}
		}
		else if (TryGetInstance(out instance) && instance.TryGetAnimInfo(animName, out length))
		{
			return length;
		}
		return 1f;
	}

	public bool HasAnim(string animName)
	{
		bool result = false;
		VATInstance instance;
		if (TryGetEntity(out var entity))
		{
			result = entity.data.animator.HasState(animName);
		}
		else if (TryGetInstance(out instance))
		{
			result = instance.HasAnimation(animName);
		}
		return result;
	}

	public bool HasLoopAnim(string animName)
	{
		return HasAnim(WorldAnimationConst.GetLoopName(animName));
	}

	public bool IsLoopState(string animName)
	{
		bool result = false;
		VATInstance instance;
		if (TryGetEntity(out var entity))
		{
			result = entity.data.animator.GetState(animName)?.isLooping ?? false;
		}
		else if (TryGetInstance(out instance))
		{
			result = instance.IsLoopState(animName);
		}
		return result;
	}

	public bool InitWeapon(int weaponId, out int handlerId)
	{
		handlerId = 0;
		if (weaponId == 0)
		{
			return false;
		}
		if (!TryGetEntity(out var entity))
		{
			return false;
		}
		if (entity.worldData.BindModelContainer == null)
		{
			return false;
		}
		handlerId = entity.worldData.BindModelContainer.Bind(weaponId, followAnimation: true);
		return handlerId != 0;
	}

	public void RecycleWeapon(int handlerId)
	{
		if (handlerId != 0 && TryGetEntity(out var entity) && entity.worldData.BindModelContainer != null)
		{
			entity.worldData.BindModelContainer.Unbind(handlerId, 1f);
		}
	}

	private bool PlayAnimWithEntity(string animName, float crossFadeTime = 0.2f, float atNormalizedTime = 0f, Action onComplete = null)
	{
		if (m_AnimComp.GetNpcInstanceType() != EWorldNpcInstanceType.Entity)
		{
			return false;
		}
		if (!TryGetEntity(out var entity))
		{
			return false;
		}
		if (m_PlayAnimCallbackProcessor == null)
		{
			m_PlayAnimCallbackProcessor = new PlayAnimCallbackProcessor();
		}
		m_PlayAnimCallbackProcessor.Clear();
		return m_PlayAnimCallbackProcessor.Play(entity.BindHandle, animName, crossFadeTime, atNormalizedTime, onComplete);
	}

	private bool PlayAnimWithVATInstance(string animName, float crossFadeTime = 0.2f, float atNormalizedTime = 0f, Action onComplete = null)
	{
		if (m_AnimComp.GetNpcInstanceType() != EWorldNpcInstanceType.VAT)
		{
			return false;
		}
		if (!TryGetInstance(out var instance))
		{
			return false;
		}
		if (m_PlayAnimCallbackProcessor == null)
		{
			m_PlayAnimCallbackProcessor = new PlayAnimCallbackProcessor();
		}
		m_PlayAnimCallbackProcessor.Clear();
		return m_PlayAnimCallbackProcessor.Play(instance, animName, crossFadeTime, atNormalizedTime, onComplete);
	}

	private int GetNewHandlerId()
	{
		return ++m_SelfIncreaseHandlerId;
	}

	private bool TryGetEntity(out WorldEntity entity)
	{
		return m_SceneComp.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out entity);
	}

	private bool TryGetInstance(out VATInstance instance)
	{
		return m_SceneComp.TryGetCertainInstance<VATInstance>(ESceneViewType.WorldInstance, out instance);
	}
}
