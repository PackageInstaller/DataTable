using System;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using EZ_Pooling;

namespace BlackJack.ProjectU.Battle;

public abstract class BattleStateLoader
{
	public enum ELoadState
	{
		None = -1,
		LoadStart,
		LoadEnd,
		UnloadStart,
		UnloadEnd
	}

	private Action m_actionOnLoadEnd;

	private Action m_actionOnUnloadEnd;

	private ELoadState m_loadState = ELoadState.None;

	protected BattleStateBase m_battleState;

	public ELoadState loadState => m_loadState;

	public void Init(BattleStateBase _1)
	{
		m_battleState = _1;
	}

	public void Uninit()
	{
		OnUninit();
	}

	public void StartLoad(object[] _1, Action _1)
	{
		m_loadState = ELoadState.LoadStart;
		m_actionOnLoadEnd = _1;
		OnStartLoad(_1);
	}

	public void StartUnload(object[] _1, Action _1)
	{
		m_loadState = ELoadState.UnloadStart;
		m_actionOnUnloadEnd = _1;
		OnStartUnload(_1);
	}

	public void Reset()
	{
		m_loadState = ELoadState.None;
		OnReset();
	}

	protected void LoadEnd()
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.BattleStateTypeChange, m_battleState.battleStateType);
		m_loadState = ELoadState.LoadEnd;
		if (m_actionOnLoadEnd != null)
		{
			m_actionOnLoadEnd();
			m_actionOnLoadEnd = null;
		}
	}

	protected void UnloadEnd()
	{
		m_loadState = ELoadState.UnloadEnd;
		if (m_actionOnUnloadEnd != null)
		{
			m_actionOnUnloadEnd();
			m_actionOnUnloadEnd = null;
		}
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			if (Singleton<EZ_PoolManager>.HasInstance)
			{
				Singleton<EZ_PoolManager>.Instance.ClearUnusedPool();
			}
			if (MonoSingleton<CharacterPrefabPoolManager>.HasInstance())
			{
				MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool(CharResType.Spine);
			}
			if (ResourceManager.Instance != null)
			{
				ResourceManager.Instance.UnloadUnusedResourceAll();
			}
		}
	}

	protected virtual void OnUninit()
	{
	}

	protected virtual void OnStartLoad(object[] _1)
	{
		LoadEnd();
	}

	protected virtual void OnStartUnload(object[] _1)
	{
		UnloadEnd();
	}

	protected virtual void OnReset()
	{
		m_loadState = ELoadState.None;
	}

	public virtual void OnTick(float _1)
	{
	}
}
