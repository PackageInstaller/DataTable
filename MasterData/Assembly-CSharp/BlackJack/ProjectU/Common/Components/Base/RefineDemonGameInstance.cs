using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

[Serializable]
public class RefineDemonGameInstance
{
	public enum State
	{
		BeforeStart,
		Running,
		Pause,
		Finish
	}

	public RefineDemonGameContext m_context;

	public State m_state;

	public bool m_isServerCheckInstance;

	[CompilerGenerated]
	private Action<RefineDemonOrder> _0024Wrb;

	[CompilerGenerated]
	private Action<RefineDemonOrder> _0024xrb;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace> _0024Xrb;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace> _0024yrb;

	[CompilerGenerated]
	private Action<int> _0024Yrb;

	[CompilerGenerated]
	private Action<int, int, RefineDemonOrder> _0024zrb;

	[CompilerGenerated]
	private Action _0024Zrb;

	public DemonRefineServerAgent m_serverAgent;

	private List<int> _0024aRb;

	public static int MaxFurnaceCount = 3;

	public event Action<RefineDemonOrder> EventOnAddOrder
	{
		[CompilerGenerated]
		add
		{
			Action<RefineDemonOrder> action = _0024Wrb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Wrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RefineDemonOrder> action = _0024Wrb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Wrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<RefineDemonOrder> EventOnRemoveOrder
	{
		[CompilerGenerated]
		add
		{
			Action<RefineDemonOrder> action = _0024xrb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024xrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RefineDemonOrder> action = _0024xrb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024xrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DemonRefiningFurnace> EventOnUpdateFurnaceMat
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace> action = _0024Xrb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace> action = _0024Xrb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DemonRefiningFurnace> EventOnChangeFireLevel
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace> action = _0024yrb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace> action = _0024yrb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnUpdateScore
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Yrb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Yrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Yrb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Yrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int, RefineDemonOrder> EventOnFurnaceAddScore
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, RefineDemonOrder> action = _0024zrb;
			Action<int, int, RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<int, int, RefineDemonOrder> value2 = (Action<int, int, RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, RefineDemonOrder> action = _0024zrb;
			Action<int, int, RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<int, int, RefineDemonOrder> value2 = (Action<int, int, RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnEndGame
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Zrb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zrb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Zrb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Zrb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static RefineDemonGameInstance _0024asc(IGamePlayerYunShanBase _1, int _1, RandomFix64 _1, bool _1)
	{
		RefineDemonGameInstance refineDemonGameInstance = new RefineDemonGameInstance();
		refineDemonGameInstance.m_context = RefineDemonGameContext._0024ZRc(_1, _1, _1);
		refineDemonGameInstance.m_state = State.BeforeStart;
		refineDemonGameInstance.m_isServerCheckInstance = _1;
		if (refineDemonGameInstance.m_isServerCheckInstance)
		{
			refineDemonGameInstance.m_serverAgent = DemonRefineServerAgent._0024RRc(refineDemonGameInstance);
		}
		refineDemonGameInstance._0024aRb = new List<int>();
		return refineDemonGameInstance;
	}

	private bool _0024Asc(int _1)
	{
		if (_1 < 0 || _1 >= m_context.m_furnaces.Count)
		{
			DebugUtility._0024rdb("炉子序号错误");
			return false;
		}
		return true;
	}

	public bool _0024bsc(int _1, RefineDemonFireLevel _1)
	{
		if (!_0024Asc(_1))
		{
			return false;
		}
		DemonRefiningFurnace demonRefiningFurnace = m_context.m_furnaces.get_Item(_1);
		if (demonRefiningFurnace.m_state != DemonRefiningFurnace.State.Idle)
		{
			DebugUtility._0024rdb("只能在炉子idle状态改变火力");
			return false;
		}
		if (demonRefiningFurnace.m_fireLevel == _1)
		{
			return false;
		}
		if (_1 == RefineDemonFireLevel.RefineDemonFireLevel_HighFire && !m_context.m_canUseHighFireLevel)
		{
			return false;
		}
		demonRefiningFurnace.m_fireLevel = _1;
		if (_0024yrb != null)
		{
			_0024yrb(demonRefiningFurnace);
		}
		return true;
	}

	public void _0024Bsc(int _1)
	{
		if (!this._0024Msc(_1, _0024aRb))
		{
			DebugUtility._0024qdb($"TryGetNewRecipes currentSeconds:{_1} 无新派单 ");
			return;
		}
		DebugUtility._0024qdb($"TryGetNewRecipes currentSeconds:{_1} 拉取新派单数:{_0024aRb.Count}");
		foreach (int item in _0024aRb)
		{
			_0024Isc(_0024isc(item, _1: false));
		}
		_0024aRb.Clear();
	}

	public float _0024csc()
	{
		return m_context.m_totalMillSeconds - m_context.m_usedMillSeconds;
	}

	public int _0024Csc()
	{
		return m_context.m_currentScore;
	}

	public int _0024dsc(int _1, int _1)
	{
		if (!_0024Asc(_1))
		{
			return -1;
		}
		ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(_1);
		DemonRefiningFurnace demonRefiningFurnace = m_context.m_furnaces.get_Item(_1);
		switch (configDataRefineDemonMaterialInfo.Type)
		{
		case RefineDemonMaterialType.RefineDemonMaterialType_Armor:
			demonRefiningFurnace.m_weaponId = ((demonRefiningFurnace.m_weaponId != _1) ? _1 : 0);
			break;
		case RefineDemonMaterialType.RefineDemonMaterialType_Color:
			if (demonRefiningFurnace.m_gemIds.Contains(_1))
			{
				demonRefiningFurnace.m_gemIds.Remove(_1);
				break;
			}
			if (demonRefiningFurnace.m_gemIds.Count < 3)
			{
				demonRefiningFurnace.m_gemIds.Add(_1);
				break;
			}
			return 6;
		case RefineDemonMaterialType.RefineDemonMaterialType_Demon:
			demonRefiningFurnace.m_demonId = ((demonRefiningFurnace.m_demonId != _1) ? _1 : 0);
			break;
		}
		if (_0024Xrb != null)
		{
			_0024Xrb(demonRefiningFurnace);
		}
		return 0;
	}

	public int _0024Dsc(int _1)
	{
		if (!_0024Asc(_1))
		{
			return -1;
		}
		return m_context.m_furnaces.get_Item(_1)._0024vRc();
	}

	public int _0024esc(int _1)
	{
		if (!_0024Asc(_1))
		{
			return -1;
		}
		RefineDemonOrder refineDemonOrder = m_context.m_furnaces.get_Item(_1)._0024VRc();
		if (refineDemonOrder == null)
		{
			return 5;
		}
		if (refineDemonOrder.m_isBonusOrder)
		{
			m_context.m_completedBonusOrderCount++;
		}
		else if (refineDemonOrder.m_isConditionalOrder)
		{
			m_context.m_completedConditionalOrdersThisGame.Add(refineDemonOrder.m_orderConfigId);
		}
		else
		{
			m_context.m_completedRandomOrderCount++;
		}
		_0024Esc(refineDemonOrder, _1);
		_0024Fsc(_1);
		_0024Jsc(refineDemonOrder);
		return 0;
	}

	private void _0024Esc(RefineDemonOrder _1, int _1)
	{
		int num = _0024fsc(_1);
		m_context.m_currentScore += num;
		if (_0024Yrb != null)
		{
			_0024Yrb(m_context.m_currentScore);
		}
		if (_0024zrb != null)
		{
			_0024zrb(_1, num, _1);
		}
	}

	private int _0024fsc(RefineDemonOrder _1)
	{
		int num = 0;
		RepeatedField<LeftTime2ScoreRate> leftTimeRewards = _1.m_orderInfoConfig.LeftTimeRewards;
		for (int i = 0; i < leftTimeRewards.Count; i++)
		{
			if (_1.m_leftTimeMillSeconds >= leftTimeRewards.get_Item(i).Time)
			{
				num = leftTimeRewards.get_Item(i).Score;
				break;
			}
		}
		if (_1.m_isBonusOrder)
		{
			num = num * _1.m_refineDemonGameContext.m_orderDispatchInfo.BonusOrderRate / 100;
		}
		return _1.m_orderInfoConfig.FinishScore * num / 100;
	}

	public bool _0024Fsc(int _1)
	{
		if (!_0024Asc(_1))
		{
			return false;
		}
		bool result = m_context.m_furnaces.get_Item(_1)._0024URc();
		if (_0024Xrb != null)
		{
			_0024Xrb(m_context.m_furnaces.get_Item(_1));
		}
		return result;
	}

	public void _0024gsc()
	{
		if (m_state != State.BeforeStart)
		{
			DebugUtility._0024rdb($"开始游戏错误 当前状态 {m_state}");
			return;
		}
		m_state = State.Running;
		_0024Bsc(0);
		if (m_isServerCheckInstance)
		{
			_0024ksc();
		}
	}

	public bool _0024Gsc()
	{
		if (m_state == State.Finish)
		{
			return true;
		}
		if (m_state != State.Running && m_state != State.Pause)
		{
			DebugUtility._0024rdb($"结束游戏错误 当前状态 {m_state}");
			return false;
		}
		m_state = State.Finish;
		if (_0024Zrb != null)
		{
			_0024Zrb();
		}
		return true;
	}

	public bool _0024hsc(int _1)
	{
		if (m_state != State.Running)
		{
			DebugUtility._0024rdb($"逻辑层运行一秒错误 当前状态 {m_state}");
			return false;
		}
		int usedMillSeconds = m_context.m_usedMillSeconds;
		int num = Math.Min(usedMillSeconds + _1, m_context.m_totalMillSeconds);
		if (num / 1000 == usedMillSeconds / 1000)
		{
			_0024Ksc(_1);
			m_context.m_usedMillSeconds += _1;
			return true;
		}
		while (m_context.m_usedMillSeconds / 1000 < num / 1000)
		{
			int num2 = m_context.m_usedMillSeconds / 1000 + 1;
			int num3 = num2 * 1000 - m_context.m_usedMillSeconds;
			_0024Hsc(num3, num2);
			m_context.m_usedMillSeconds = num2 * 1000;
		}
		if (num > m_context.m_usedMillSeconds)
		{
			_0024Ksc(num - m_context.m_usedMillSeconds);
			m_context.m_usedMillSeconds = num;
		}
		if (_0024csc() == 0f)
		{
			_0024Gsc();
		}
		return true;
	}

	private void _0024Hsc(int _1, int _1)
	{
		_0024Ksc(_1);
		_0024Bsc(_1);
		if (m_isServerCheckInstance)
		{
			_0024ksc();
		}
		if (_0024csc() < 0f)
		{
			DebugUtility._0024rdb("已结束 不能继续运行");
		}
	}

	private RefineDemonOrder _0024isc(int _1, bool _1)
	{
		return RefineDemonOrder._0024Qsc(_1, _1, this);
	}

	private void _0024Isc(RefineDemonOrder _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("炼妖订单为空");
			return;
		}
		int maxOrder = m_context.m_orderDispatchInfo.MaxOrder;
		if (m_context.m_receivedOrders.Count == maxOrder)
		{
			if (m_context.m_prepareOrder == null || m_context.m_prepareOrder.m_orderConfigId == 0)
			{
				m_context.m_prepareOrder = _1;
			}
		}
		else
		{
			_0024jsc(_1);
		}
	}

	private void _0024jsc(RefineDemonOrder _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("炼妖订单为空");
			return;
		}
		m_context.m_receivedOrders.Add(_1);
		if (_0024Wrb != null)
		{
			_0024Wrb(_1);
		}
	}

	private void _0024Jsc(RefineDemonOrder _1)
	{
		if (_1 == null)
		{
			DebugUtility._0024rdb("炼妖订单为空");
		}
		else if (m_context.m_receivedOrders.Count == 0)
		{
			DebugUtility._0024rdb("已领取订单为空 无法移除");
		}
		else if (!m_context.m_receivedOrders.Remove(_1))
		{
			DebugUtility._0024rdb("订单不存在 无法移除");
		}
		else if (_0024xrb != null)
		{
			_0024xrb(_1);
		}
	}

	public void _0024ksc()
	{
		m_serverAgent._0024sRc();
	}

	private void _0024Ksc(int _1)
	{
		_0024Lsc(_1);
		_0024lsc(_1);
	}

	private void _0024lsc(int _1)
	{
		for (int i = 0; i < m_context.m_furnaces.Count; i++)
		{
			m_context.m_furnaces.get_Item(i)._0024uRc(_1);
		}
	}

	private void _0024Lsc(int _1)
	{
		for (int num = m_context.m_receivedOrders.Count - 1; num >= 0; num--)
		{
			RefineDemonOrder refineDemonOrder = m_context.m_receivedOrders.get_Item(num);
			refineDemonOrder._0024rsc(_1);
			if (refineDemonOrder.m_leftTimeMillSeconds == 0)
			{
				_0024Jsc(refineDemonOrder);
			}
		}
		if (m_context.m_receivedOrders.Count != 0)
		{
			return;
		}
		if (m_context.m_prepareOrder != null && m_context.m_prepareOrder.m_orderConfigId != 0)
		{
			RefineDemonOrder prepareOrder = m_context.m_prepareOrder;
			m_context.m_prepareOrder = null;
			_0024jsc(prepareOrder);
			return;
		}
		for (int i = 0; i < m_context.m_orderDispatchInfo.BonusOrderCount; i++)
		{
			int num2 = this._0024osc(_1: true);
			_0024Isc(_0024isc(num2, _1: true));
		}
	}

	public YunShanRefineDemonSingleGameStatistic _0024msc()
	{
		return new YunShanRefineDemonSingleGameStatistic
		{
			Score = m_context.m_currentScore,
			RandomOrderCount = m_context.m_completedRandomOrderCount,
			BonusOrderCount = m_context.m_completedBonusOrderCount,
			FixOrderList = m_context.m_completedConditionalOrdersThisGame.ToList()
		};
	}
}
