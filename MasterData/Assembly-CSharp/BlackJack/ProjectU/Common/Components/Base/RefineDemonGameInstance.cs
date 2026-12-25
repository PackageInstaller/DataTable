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
	private Action<RefineDemonOrder> _0024tRb;

	[CompilerGenerated]
	private Action<RefineDemonOrder> _0024TRb;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace> _0024uRb;

	[CompilerGenerated]
	private Action<DemonRefiningFurnace> _0024URb;

	[CompilerGenerated]
	private Action<int> _0024vRb;

	[CompilerGenerated]
	private Action<int, int, RefineDemonOrder> _0024VRb;

	[CompilerGenerated]
	private Action _0024wRb;

	public DemonRefineServerAgent m_serverAgent;

	private List<int> _0024WRb;

	public static int MaxFurnaceCount = 3;

	public event Action<RefineDemonOrder> EventOnAddOrder
	{
		[CompilerGenerated]
		add
		{
			Action<RefineDemonOrder> action = _0024tRb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RefineDemonOrder> action = _0024tRb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<RefineDemonOrder> EventOnRemoveOrder
	{
		[CompilerGenerated]
		add
		{
			Action<RefineDemonOrder> action = _0024TRb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024TRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RefineDemonOrder> action = _0024TRb;
			Action<RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<RefineDemonOrder> value2 = (Action<RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024TRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DemonRefiningFurnace> EventOnUpdateFurnaceMat
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace> action = _0024uRb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024uRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace> action = _0024uRb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024uRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DemonRefiningFurnace> EventOnChangeFireLevel
	{
		[CompilerGenerated]
		add
		{
			Action<DemonRefiningFurnace> action = _0024URb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024URb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DemonRefiningFurnace> action = _0024URb;
			Action<DemonRefiningFurnace> action2;
			do
			{
				action2 = action;
				Action<DemonRefiningFurnace> value2 = (Action<DemonRefiningFurnace>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024URb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnUpdateScore
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024vRb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024vRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024vRb;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024vRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int, RefineDemonOrder> EventOnFurnaceAddScore
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, RefineDemonOrder> action = _0024VRb;
			Action<int, int, RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<int, int, RefineDemonOrder> value2 = (Action<int, int, RefineDemonOrder>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024VRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, RefineDemonOrder> action = _0024VRb;
			Action<int, int, RefineDemonOrder> action2;
			do
			{
				action2 = action;
				Action<int, int, RefineDemonOrder> value2 = (Action<int, int, RefineDemonOrder>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024VRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnEndGame
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024wRb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024wRb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024wRb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024wRb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public static RefineDemonGameInstance _0024uSc(IGamePlayerYunShanBase p1, int p2, RandomFix64 p3, bool p4)
	{
		RefineDemonGameInstance refineDemonGameInstance = new RefineDemonGameInstance();
		refineDemonGameInstance.m_context = RefineDemonGameContext._0024TSc(p1, p2, p3);
		refineDemonGameInstance.m_state = State.BeforeStart;
		refineDemonGameInstance.m_isServerCheckInstance = p4;
		if (refineDemonGameInstance.m_isServerCheckInstance)
		{
			refineDemonGameInstance.m_serverAgent = DemonRefineServerAgent._0024LSc(refineDemonGameInstance);
		}
		refineDemonGameInstance._0024WRb = new List<int>();
		return refineDemonGameInstance;
	}

	private bool _0024USc(int p1)
	{
		if (p1 < 0 || p1 >= m_context.m_furnaces.Count)
		{
			DebugUtility._0024WDb("炉子序号错误");
			return false;
		}
		return true;
	}

	public bool _0024vSc(int p1, RefineDemonFireLevel p2)
	{
		if (!_0024USc(p1))
		{
			return false;
		}
		DemonRefiningFurnace demonRefiningFurnace = m_context.m_furnaces.get_Item(p1);
		if (demonRefiningFurnace.m_state != DemonRefiningFurnace.State.Idle)
		{
			DebugUtility._0024WDb("只能在炉子idle状态改变火力");
			return false;
		}
		if (demonRefiningFurnace.m_fireLevel == p2)
		{
			return false;
		}
		if (p2 == RefineDemonFireLevel.RefineDemonFireLevel_HighFire && !m_context.m_canUseHighFireLevel)
		{
			return false;
		}
		demonRefiningFurnace.m_fireLevel = p2;
		if (_0024URb != null)
		{
			_0024URb(demonRefiningFurnace);
		}
		return true;
	}

	public void _0024VSc(int p1)
	{
		if (!this._0024Gtc(p1, _0024WRb))
		{
			DebugUtility._0024VDb($"TryGetNewRecipes currentSeconds:{p1} 无新派单 ");
			return;
		}
		DebugUtility._0024VDb($"TryGetNewRecipes currentSeconds:{p1} 拉取新派单数:{_0024WRb.Count}");
		foreach (int item in _0024WRb)
		{
			_0024Ctc(_0024ctc(item, p2: false));
		}
		_0024WRb.Clear();
	}

	public float _0024wSc()
	{
		return m_context.m_totalMillSeconds - m_context.m_usedMillSeconds;
	}

	public int _0024WSc()
	{
		return m_context.m_currentScore;
	}

	public int _0024xSc(int p1, int p2)
	{
		if (!_0024USc(p1))
		{
			return -1;
		}
		ConfigDataRefineDemonMaterialInfo configDataRefineDemonMaterialInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonMaterialInfo(p2);
		DemonRefiningFurnace demonRefiningFurnace = m_context.m_furnaces.get_Item(p1);
		switch (configDataRefineDemonMaterialInfo.Type)
		{
		case RefineDemonMaterialType.RefineDemonMaterialType_Armor:
			demonRefiningFurnace.m_weaponId = ((demonRefiningFurnace.m_weaponId != p2) ? p2 : 0);
			break;
		case RefineDemonMaterialType.RefineDemonMaterialType_Color:
			if (demonRefiningFurnace.m_gemIds.Contains(p2))
			{
				demonRefiningFurnace.m_gemIds.Remove(p2);
				break;
			}
			if (demonRefiningFurnace.m_gemIds.Count < 3)
			{
				demonRefiningFurnace.m_gemIds.Add(p2);
				break;
			}
			return 6;
		case RefineDemonMaterialType.RefineDemonMaterialType_Demon:
			demonRefiningFurnace.m_demonId = ((demonRefiningFurnace.m_demonId != p2) ? p2 : 0);
			break;
		}
		if (_0024uRb != null)
		{
			_0024uRb(demonRefiningFurnace);
		}
		return 0;
	}

	public int _0024XSc(int p1)
	{
		if (!_0024USc(p1))
		{
			return -1;
		}
		return m_context.m_furnaces.get_Item(p1)._0024pSc();
	}

	public int _0024ySc(int p1)
	{
		if (!_0024USc(p1))
		{
			return -1;
		}
		RefineDemonOrder refineDemonOrder = m_context.m_furnaces.get_Item(p1)._0024PSc();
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
		_0024YSc(refineDemonOrder, p1);
		_0024ZSc(p1);
		_0024Dtc(refineDemonOrder);
		return 0;
	}

	private void _0024YSc(RefineDemonOrder p1, int p2)
	{
		int num = _0024zSc(p1);
		m_context.m_currentScore += num;
		if (_0024vRb != null)
		{
			_0024vRb(m_context.m_currentScore);
		}
		if (_0024VRb != null)
		{
			_0024VRb(p2, num, p1);
		}
	}

	private int _0024zSc(RefineDemonOrder p1)
	{
		int num = 0;
		RepeatedField<LeftTime2ScoreRate> leftTimeRewards = p1.m_orderInfoConfig.LeftTimeRewards;
		for (int i = 0; i < leftTimeRewards.Count; i++)
		{
			if (p1.m_leftTimeMillSeconds >= leftTimeRewards.get_Item(i).Time)
			{
				num = leftTimeRewards.get_Item(i).Score;
				break;
			}
		}
		if (p1.m_isBonusOrder)
		{
			num = num * p1.m_refineDemonGameContext.m_orderDispatchInfo.BonusOrderRate / 100;
		}
		return p1.m_orderInfoConfig.FinishScore * num / 100;
	}

	public bool _0024ZSc(int p1)
	{
		if (!_0024USc(p1))
		{
			return false;
		}
		bool result = m_context.m_furnaces.get_Item(p1)._0024OSc();
		if (_0024uRb != null)
		{
			_0024uRb(m_context.m_furnaces.get_Item(p1));
		}
		return result;
	}

	public void _0024atc()
	{
		if (m_state != State.BeforeStart)
		{
			DebugUtility._0024WDb($"开始游戏错误 当前状态 {m_state}");
			return;
		}
		m_state = State.Running;
		_0024VSc(0);
		if (m_isServerCheckInstance)
		{
			_0024etc();
		}
	}

	public bool _0024Atc()
	{
		if (m_state == State.Finish)
		{
			return true;
		}
		if (m_state != State.Running && m_state != State.Pause)
		{
			DebugUtility._0024WDb($"结束游戏错误 当前状态 {m_state}");
			return false;
		}
		m_state = State.Finish;
		if (_0024wRb != null)
		{
			_0024wRb();
		}
		return true;
	}

	public bool _0024btc(int p1)
	{
		if (m_state != State.Running)
		{
			DebugUtility._0024WDb($"逻辑层运行一秒错误 当前状态 {m_state}");
			return false;
		}
		int usedMillSeconds = m_context.m_usedMillSeconds;
		int num = Math.Min(usedMillSeconds + p1, m_context.m_totalMillSeconds);
		if (num / 1000 == usedMillSeconds / 1000)
		{
			_0024Etc(p1);
			m_context.m_usedMillSeconds += p1;
			return true;
		}
		while (m_context.m_usedMillSeconds / 1000 < num / 1000)
		{
			int num2 = m_context.m_usedMillSeconds / 1000 + 1;
			int p2 = num2 * 1000 - m_context.m_usedMillSeconds;
			_0024Btc(p2, num2);
			m_context.m_usedMillSeconds = num2 * 1000;
		}
		if (num > m_context.m_usedMillSeconds)
		{
			_0024Etc(num - m_context.m_usedMillSeconds);
			m_context.m_usedMillSeconds = num;
		}
		if (_0024wSc() == 0f)
		{
			_0024Atc();
		}
		return true;
	}

	private void _0024Btc(int p1, int p2)
	{
		_0024Etc(p1);
		_0024VSc(p2);
		if (m_isServerCheckInstance)
		{
			_0024etc();
		}
		if (_0024wSc() < 0f)
		{
			DebugUtility._0024WDb("已结束 不能继续运行");
		}
	}

	private RefineDemonOrder _0024ctc(int p1, bool p2)
	{
		return RefineDemonOrder._0024Ktc(p1, p2, this);
	}

	private void _0024Ctc(RefineDemonOrder p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("炼妖订单为空");
			return;
		}
		int maxOrder = m_context.m_orderDispatchInfo.MaxOrder;
		if (m_context.m_receivedOrders.Count == maxOrder)
		{
			if (m_context.m_prepareOrder == null || m_context.m_prepareOrder.m_orderConfigId == 0)
			{
				m_context.m_prepareOrder = p1;
			}
		}
		else
		{
			_0024dtc(p1);
		}
	}

	private void _0024dtc(RefineDemonOrder p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("炼妖订单为空");
			return;
		}
		m_context.m_receivedOrders.Add(p1);
		if (_0024tRb != null)
		{
			_0024tRb(p1);
		}
	}

	private void _0024Dtc(RefineDemonOrder p1)
	{
		if (p1 == null)
		{
			DebugUtility._0024WDb("炼妖订单为空");
		}
		else if (m_context.m_receivedOrders.Count == 0)
		{
			DebugUtility._0024WDb("已领取订单为空 无法移除");
		}
		else if (!m_context.m_receivedOrders.Remove(p1))
		{
			DebugUtility._0024WDb("订单不存在 无法移除");
		}
		else if (_0024TRb != null)
		{
			_0024TRb(p1);
		}
	}

	public void _0024etc()
	{
		m_serverAgent._0024mSc();
	}

	private void _0024Etc(int p1)
	{
		_0024Ftc(p1);
		_0024ftc(p1);
	}

	private void _0024ftc(int p1)
	{
		for (int i = 0; i < m_context.m_furnaces.Count; i++)
		{
			m_context.m_furnaces.get_Item(i)._0024oSc(p1);
		}
	}

	private void _0024Ftc(int p1)
	{
		for (int num = m_context.m_receivedOrders.Count - 1; num >= 0; num--)
		{
			RefineDemonOrder refineDemonOrder = m_context.m_receivedOrders.get_Item(num);
			refineDemonOrder._0024ltc(p1);
			if (refineDemonOrder.m_leftTimeMillSeconds == 0)
			{
				_0024Dtc(refineDemonOrder);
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
			_0024dtc(prepareOrder);
			return;
		}
		for (int i = 0; i < m_context.m_orderDispatchInfo.BonusOrderCount; i++)
		{
			int p2 = this._0024itc(p2: true);
			_0024Ctc(_0024ctc(p2, p2: true));
		}
	}

	public YunShanRefineDemonSingleGameStatistic _0024gtc()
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
