using System.Collections.Generic;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldAnimationSystem : ISystem, IClass, ITransmit, IUpdate
{
	private EntityHandle m_EntityHandle;

	private BaseWorldPlayAnimationHandler m_PlayAnimationHandler;

	private WorldPlayAnimationHandlerFactory m_HandlerFactory;

	private List<BaseWorldPlayAnimationHandler> m_WaitRecycleHandlerList = new List<BaseWorldPlayAnimationHandler>();

	public string className { get; set; } = "WorldAnimationSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle handle)
	{
		m_EntityHandle = handle;
		if (m_HandlerFactory == null)
		{
			m_HandlerFactory = new WorldPlayAnimationHandlerFactory();
		}
		m_HandlerFactory.Init(handle);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.WorldPlayAnimation || !(args is WorldPlayAnimationArgs worldPlayAnimationArgs))
		{
			return;
		}
		if (worldPlayAnimationArgs.operateType == EWorldPlayAnimationOperateType.Start)
		{
			StopAnimation();
			m_PlayAnimationHandler = m_HandlerFactory.CreateAnimationHandler(worldPlayAnimationArgs.animName);
			if (m_PlayAnimationHandler == null)
			{
				MJLog.LogError("[{0}]没有动画[{1}]，无法播放！！", m_EntityHandle.entity, worldPlayAnimationArgs.animName);
				worldPlayAnimationArgs.createCall?.Invoke(0);
				worldPlayAnimationArgs.preloadFinishCall?.Invoke(obj: false);
				worldPlayAnimationArgs.endCall?.Invoke(obj: false);
			}
			else
			{
				worldPlayAnimationArgs.createCall?.Invoke(m_PlayAnimationHandler.ID);
				m_PlayAnimationHandler.PlayAnimation(worldPlayAnimationArgs.animName, worldPlayAnimationArgs.maxTime, worldPlayAnimationArgs.endCall, worldPlayAnimationArgs.preloadFinishCall, worldPlayAnimationArgs.weaponId);
			}
		}
		else
		{
			StopAnimation(worldPlayAnimationArgs.handlerID);
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		using (new ProfilerScopeName("WorldAnimationSystem::OnUpdate"))
		{
			deltaTime *= m_EntityHandle.entity.data.timeScale;
			if (m_PlayAnimationHandler != null)
			{
				if (m_PlayAnimationHandler.IsEnd)
				{
					StopAnimation();
				}
				else
				{
					m_PlayAnimationHandler?.Update(deltaTime);
				}
			}
			HandleWaitRecycleList(deltaTime);
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		StopAnimation();
		HandleWaitRecycleList(0f, force: true);
	}

	private void StopAnimation(int handlerID = 0)
	{
		if (m_PlayAnimationHandler != null && (handlerID <= 0 || m_PlayAnimationHandler.ID == handlerID))
		{
			m_PlayAnimationHandler.Stop();
			m_WaitRecycleHandlerList.Add(m_PlayAnimationHandler);
			m_PlayAnimationHandler = null;
		}
	}

	private void HandleWaitRecycleList(float deltaTime, bool force = false)
	{
		for (int num = m_WaitRecycleHandlerList.Count - 1; num >= 0; num--)
		{
			BaseWorldPlayAnimationHandler baseWorldPlayAnimationHandler = m_WaitRecycleHandlerList.get_Item(num);
			if (force || baseWorldPlayAnimationHandler.IsEnd)
			{
				m_WaitRecycleHandlerList.RemoveAt(num);
				m_HandlerFactory.RecycleAnimationHandler(baseWorldPlayAnimationHandler);
			}
			else
			{
				baseWorldPlayAnimationHandler.Update(deltaTime);
			}
		}
	}
}
