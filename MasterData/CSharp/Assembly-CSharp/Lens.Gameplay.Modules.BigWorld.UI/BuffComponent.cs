using System;
using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BuffComponent : MonoManualUpdate, IHeadAsset
{
	public enum BuffType
	{
		buff = 1,
		debuff,
		stackBuff,
		stackDebuff
	}

	public enum StackElementStep
	{
		NORMAL = 1,
		OVER,
		MAX
	}

	protected class SimpleTimer
	{
		public Action finishHandle;

		public float countDown;

		public bool stop;

		public void Update(float deltaTime)
		{
			countDown -= deltaTime;
			if (countDown <= 0f)
			{
				stop = true;
				finishHandle?.Invoke();
			}
		}

		public bool IsTimeUp()
		{
			return countDown <= 0f;
		}

		public void Stop()
		{
			finishHandle = null;
			stop = true;
		}

		public void Start(float time, Action finishHandle)
		{
			stop = false;
			countDown = time;
			this.finishHandle = finishHandle;
		}

		public void SetFinishHandle()
		{
		}
	}

	protected SimpleTimer m_ani1Timer = new SimpleTimer();

	protected SimpleTimer m_ani2Timer = new SimpleTimer();

	protected SimpleTimer m_ani3Timer = new SimpleTimer();

	private readonly LiteTimer _manualUpdateTimer = new LiteTimer();

	public BaseElement element { get; private set; }

	public int elementConfigId { get; private set; }

	public float addTime { get; private set; }

	public override string ClassName => GetType().Name;

	public override bool IsUpdateOnce => false;

	public override int UpdateInterval { get; set; } = 1;

	public override bool ForceUpdateEveryFrame => true;

	public InstantiateHandle instantiateHandle { get; set; }

	public virtual void RefreshElement(BaseElement ele)
	{
		element = ele;
		MarkDirty();
	}

	public bool Free()
	{
		if (element != null)
		{
			if (!element.free)
			{
				return element.config == null;
			}
			return true;
		}
		return true;
	}

	public virtual void SetElement(BaseElement e)
	{
		element = e;
		addTime = Time.time;
		if (element.config != null)
		{
			elementConfigId = element.elementConfigId;
		}
		Init();
		MarkDirty();
	}

	public virtual void ApplyLayoutPosition(Vector2 anchoredPos)
	{
		if (transform is RectTransform rectTransform)
		{
			rectTransform.anchoredPosition = anchoredPos;
		}
	}

	public virtual void DoReset()
	{
		elementConfigId = -1;
		IsNeedUpdate = false;
	}

	protected override void OnEnable()
	{
		_manualUpdateTimer.OnReset();
		EnsureNativeFallbackDriver();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected static void RestoreOnceAnimationPose(Animation ani)
	{
		if (ani == null)
		{
			return;
		}
		bool flag = false;
		foreach (AnimationState item in ani)
		{
			if (!(item == null) && !(item.weight <= 0f) && item.wrapMode != WrapMode.Loop && item.wrapMode != WrapMode.PingPong)
			{
				if (!item.enabled)
				{
					item.enabled = true;
				}
				item.time = item.length;
				flag = true;
			}
		}
		if (flag)
		{
			ani.Sample();
		}
	}

	private void EnsureNativeFallbackDriver()
	{
		ManualUpdateNativeFallbackDriver.EnsureDriver<BuffComponent, BuffComponentFallbackDriver>(this);
	}

	public void MonoUpdate()
	{
		if (!Application.isPlaying || !Macro._OPEN_MANUALUPDATE)
		{
			InternalUpdate(TimeManager.localDeltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (Macro._OPEN_MANUALUPDATE)
		{
			InternalUpdate(deltaTime);
		}
	}

	public override void ManualUpdate()
	{
		_manualUpdateTimer.Update(TimeManager.localTimeAsDouble);
		InternalUpdate(_manualUpdateTimer.deltaTime);
		ClearDirty();
	}

	public virtual void InternalUpdate(float deltaTime)
	{
		if (!m_ani1Timer.stop)
		{
			m_ani1Timer.Update(deltaTime);
		}
		if (!m_ani2Timer.stop)
		{
			m_ani2Timer.Update(deltaTime);
		}
		if (!m_ani3Timer.stop)
		{
			m_ani3Timer.Update(deltaTime);
		}
	}

	public virtual void Init()
	{
	}

	public virtual void OnReset()
	{
	}

	public virtual void Refresh()
	{
		MarkDirty();
	}

	protected override bool CheckDirty()
	{
		if (m_ani1Timer.stop && m_ani2Timer.stop && m_ani3Timer.stop)
		{
			if (element != null)
			{
				return !Free();
			}
			return false;
		}
		return true;
	}
}
