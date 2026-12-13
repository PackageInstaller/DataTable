using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompPrestigeBase : GamePlayerCompBase, IGamePlayerCompPrestigeBase, IGamePlayerComp, IGamePlayerPrestigeBase, IGameEventPipeListener
{
	protected IPrestigeDataContainerBase m_dcBase;

	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	[CompilerGenerated]
	private Action<DistrictType, PrestigeLevel> _0024xNb;

	[CompilerGenerated]
	private Action<DistrictType> _0024XNb;

	[CompilerGenerated]
	private Action<DistrictType> _0024yNb;

	private IGamePlayerCompEventPipeBase _0024YNb;

	private IOperateLog _0024zNb;

	private static readonly HashSet<GameEventIdDefine> _0024ZNb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.ChasmBegin,
		GameEventIdDefine.ChasmEnd,
		GameEventIdDefine.CompleteWayPointEvent
	};

	public event Action<DistrictType, PrestigeLevel> EventOnPrestigeLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType, PrestigeLevel> action = _0024xNb;
			Action<DistrictType, PrestigeLevel> action2;
			do
			{
				action2 = action;
				Action<DistrictType, PrestigeLevel> value2 = (Action<DistrictType, PrestigeLevel>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024xNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType, PrestigeLevel> action = _0024xNb;
			Action<DistrictType, PrestigeLevel> action2;
			do
			{
				action2 = action;
				Action<DistrictType, PrestigeLevel> value2 = (Action<DistrictType, PrestigeLevel>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024xNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DistrictType> EventOnDistrictOpen
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType> action = _0024XNb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024XNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType> action = _0024XNb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024XNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DistrictType> EventOnDistrictClosed
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType> action = _0024yNb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType> action = _0024yNb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public GamePlayerCompPrestigeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024aqd();
		m_compWorldMapBase = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024YNb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024zNb = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024YNb._0024PsD(this);
		return true;
	}

	public override string GetName()
	{
		return "Prestige";
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024ZNb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024ZNb.Contains(_1.m_eventId))
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.ChasmBegin:
				_0024Sec(_1);
				break;
			case GameEventIdDefine.ChasmEnd:
				_0024tec(_1);
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				_0024Tec(_1);
				break;
			}
		}
	}

	public int _0024ixD(DistrictType _1)
	{
		return m_dcBase._0024bEE(_1);
	}

	public PrestigeLevel _0024IxD(DistrictType _1)
	{
		if (!_0024jxD(_1))
		{
			return PrestigeLevel.PrestigeLevel_None;
		}
		int num = _0024ixD(_1);
		KeyValuePair<int, PrestigeLevel>[] prestigeLimitedExp = ConfigDataLoader.Instance.GetPrestigeLimitedExp();
		if (num <= prestigeLimitedExp[0].Key)
		{
			return prestigeLimitedExp[0].Value;
		}
		if (num >= prestigeLimitedExp[1].Key)
		{
			return prestigeLimitedExp[1].Value;
		}
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			ConfigDataPrestigeLevelInfo value = item.Value;
			if (num >= value.MinValue && num < value.MaxValue)
			{
				return value.PrestigeLevel;
			}
		}
		return prestigeLimitedExp[1].Value;
	}

	public bool _0024jxD(DistrictType _1)
	{
		ConfigDataDistrictInfo configDataDistrictInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)_1);
		if (configDataDistrictInfo == null)
		{
			return false;
		}
		if (configDataDistrictInfo.OpenID != 0 && !m_compWorldMapBase._0024dWD(configDataDistrictInfo.OpenID))
		{
			return false;
		}
		return m_dcBase._0024ZeE(_1);
	}

	public IEnumerable<DistrictPrestigeInfo> _0024JxD()
	{
		return m_dcBase._0024cEE();
	}

	public bool _0024Vke(DistrictType _1, int _1, GameFunctionType _1, string _1 = null)
	{
		if (!_0024jxD(_1))
		{
			return false;
		}
		PrestigeLevel prestigeLevel = _0024IxD(_1);
		m_dcBase._0024BEE(_1, _1);
		_0024zNb.OutputDistrictPrestigeExpOperateLog(_1, _1, m_dcBase._0024bEE(_1), _1, _1);
		PrestigeLevel prestigeLevel2 = _0024IxD(_1);
		if (prestigeLevel2 > prestigeLevel)
		{
			for (int i = (int)(prestigeLevel + 1); i <= (int)prestigeLevel2; i++)
			{
				_0024uec(_1, (PrestigeLevel)i);
				_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.DistrictPrestigeLevelUp, (int)_1, i));
			}
		}
		return true;
	}

	private void _0024Sec(GameEvent _1)
	{
		if (!(_1 is GameEventDefault { m_p1: var p }) || p <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			DistrictType key = (DistrictType)item.Key;
			if (!m_dcBase._0024ZeE(key) && item.Value.ChasmId == p)
			{
				m_dcBase._0024aEE(key);
				_0024Uec(key);
				_0024gQB("OnChasmBegin::AddDistrict, type={0}", key);
			}
		}
	}

	private void _0024tec(GameEvent _1)
	{
		if (!(_1 is GameEventDefault { m_p1: var p }) || p <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			ConfigDataDistrictInfo value = item.Value;
			DistrictType key = (DistrictType)item.Key;
			if (value.ChasmId == p && m_dcBase._0024ZeE(key))
			{
				m_dcBase._0024AEE(key);
				_0024vec(key);
			}
		}
	}

	private void _0024Tec(GameEvent _1)
	{
		if (!(_1 is EnumableGameEvent { m_p1: var p }) || p <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			DistrictType key = (DistrictType)item.Key;
			if (item.Value.OpenID == p)
			{
				m_dcBase._0024aEE(key);
				_0024Uec(key);
				_0024gQB("OnCompleteWayPointEvent::AddDistrict, type={0}", key);
			}
		}
	}

	protected void _0024uec(DistrictType _1, PrestigeLevel _1)
	{
		if (_0024xNb != null)
		{
			_0024xNb(_1, _1);
		}
	}

	protected void _0024Uec(DistrictType _1)
	{
		if (_0024XNb != null)
		{
			_0024XNb(_1);
		}
	}

	protected void _0024vec(DistrictType _1)
	{
		if (_0024yNb != null)
		{
			_0024yNb(_1);
		}
	}
}
