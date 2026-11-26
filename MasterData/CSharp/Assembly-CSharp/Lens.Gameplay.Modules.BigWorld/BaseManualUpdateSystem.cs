using Cysharp.Threading.Tasks;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BaseManualUpdateSystem : ISystem, IClass, IUpdate, IManualUpdate
{
	private string _className;

	private int _classNameHash;

	private int m_DegradeParam = 100;

	private int m_DegradeAcc;

	private bool m_HasExecuted;

	private readonly LiteTimer m_timerOnUpdate = new LiteTimer();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual string className
	{
		get
		{
			return GetCachedClassName();
		}
		set
		{
			_className = value;
		}
	}

	public abstract bool isUpdateFrameAble { get; }

	public virtual bool staticBeforeUpdateCondition { get; }

	public virtual bool staticLateUpdateCondition { get; }

	public virtual bool staticUpdateCondition => true;

	public string ClassName => className;

	public int ClassNameHash
	{
		get
		{
			if (_classNameHash == 0)
			{
				_classNameHash = ClassName.GetHashCode();
			}
			return _classNameHash;
		}
	}

	public virtual bool IsUpdateOnce => true;

	public virtual bool ForceUpdateEveryFrame { get; }

	public bool IsNeedUpdate { get; set; }

	public virtual int CheckDirtyInterval => 1;

	public int ManagedIndex { get; set; } = -1;

	public virtual int UpdateInterval { get; } = 1;

	public int degradeParam => m_DegradeParam;

	public bool isDegradeSilenced => m_DegradeParam <= 0;

	private string GetCachedClassName()
	{
		if (string.IsNullOrEmpty(_className))
		{
			_className = GetType().Name;
		}
		return _className;
	}

	public virtual void OnReset()
	{
		m_timerOnUpdate.OnReset();
		m_DegradeParam = 100;
		m_DegradeAcc = 0;
		m_HasExecuted = false;
	}

	public abstract UniTask Initialize(EntityHandle entity);

	public virtual void OnBeforeUpdate()
	{
	}

	public virtual void OnLateUpdate()
	{
	}

	public abstract void OnUpdateDeltaTime(float deltaTime);

	public abstract bool CheckDirty();

	public abstract void OnManualUpdate(float deltaTime);

	public void ManualUpdate()
	{
		if (!m_HasExecuted || CheckDegradeGate())
		{
			m_timerOnUpdate.Update(TimeManager.globalTimeAsDouble);
			if (m_timerOnUpdate.deltaTime == 0f)
			{
				m_timerOnUpdate.deltaTime = Time.deltaTime;
			}
			m_HasExecuted = true;
			OnManualUpdate(m_timerOnUpdate.deltaTime);
		}
	}

	public void ResetTime()
	{
		m_timerOnUpdate.OnReset();
	}

	public void SetDegradeParam(int param)
	{
		param = WorldDegradeParam.Clamp(param);
		if (m_DegradeParam != param)
		{
			m_DegradeParam = param;
			m_DegradeAcc = (int)((ManagedIndex >= 0) ? ((long)ManagedIndex * 37L % 100) : 0);
		}
	}

	public void ClearDegradeParam()
	{
		SetDegradeParam(100);
	}

	private bool CheckDegradeGate()
	{
		if (m_DegradeParam >= 100)
		{
			return true;
		}
		if (m_DegradeParam <= 0)
		{
			return false;
		}
		m_DegradeAcc += m_DegradeParam;
		if (m_DegradeAcc < 100)
		{
			return false;
		}
		m_DegradeAcc -= 100;
		return true;
	}
}
