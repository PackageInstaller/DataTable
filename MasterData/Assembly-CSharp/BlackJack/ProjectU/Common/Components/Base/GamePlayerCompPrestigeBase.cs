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
	private Action<DistrictType, PrestigeLevel> _0024Wlb;

	[CompilerGenerated]
	private Action<DistrictType> _0024xlb;

	[CompilerGenerated]
	private Action<DistrictType> _0024Xlb;

	private IGamePlayerCompEventPipeBase _0024ylb;

	private IOperateLog _0024Ylb;

	private static readonly HashSet<GameEventIdDefine> _0024zlb = new HashSet<GameEventIdDefine>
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
			Action<DistrictType, PrestigeLevel> action = _0024Wlb;
			Action<DistrictType, PrestigeLevel> action2;
			do
			{
				action2 = action;
				Action<DistrictType, PrestigeLevel> value2 = (Action<DistrictType, PrestigeLevel>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Wlb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType, PrestigeLevel> action = _0024Wlb;
			Action<DistrictType, PrestigeLevel> action2;
			do
			{
				action2 = action;
				Action<DistrictType, PrestigeLevel> value2 = (Action<DistrictType, PrestigeLevel>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Wlb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DistrictType> EventOnDistrictOpen
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType> action = _0024xlb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024xlb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType> action = _0024xlb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024xlb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DistrictType> EventOnDistrictClosed
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType> action = _0024Xlb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xlb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType> action = _0024Xlb;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Xlb, value2, action2);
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
		m_dcBase = _0024kPB()._0024xld();
		m_compWorldMapBase = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024ylb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Ylb = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024ylb._0024ZMD(this);
		return true;
	}

	public override string GetName()
	{
		return "Prestige";
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024zlb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024zlb.Contains(_1.m_eventId))
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.ChasmBegin:
				_0024tBc(_1);
				break;
			case GameEventIdDefine.ChasmEnd:
				_0024TBc(_1);
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				_0024uBc(_1);
				break;
			}
		}
	}

	public int _0024QRD(DistrictType _1)
	{
		return m_dcBase._0024SXe(_1);
	}

	public PrestigeLevel _0024rRD(DistrictType _1)
	{
		if (!_0024RRD(_1))
		{
			return PrestigeLevel.PrestigeLevel_None;
		}
		int num = _0024QRD(_1);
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

	public bool _0024RRD(DistrictType _1)
	{
		ConfigDataDistrictInfo configDataDistrictInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)_1);
		if (configDataDistrictInfo == null)
		{
			return false;
		}
		if (configDataDistrictInfo.OpenID != 0 && !m_compWorldMapBase._0024LrD(configDataDistrictInfo.OpenID))
		{
			return false;
		}
		return m_dcBase._0024rXe(_1);
	}

	public IEnumerable<DistrictPrestigeInfo> _0024sRD()
	{
		return m_dcBase._0024TXe();
	}

	public bool _0024Jee(DistrictType _1, int _1, GameFunctionType _1, string _1 = null)
	{
		if (!_0024RRD(_1))
		{
			return false;
		}
		PrestigeLevel prestigeLevel = _0024rRD(_1);
		m_dcBase._0024tXe(_1, _1);
		_0024Ylb.OutputDistrictPrestigeExpOperateLog(_1, _1, m_dcBase._0024SXe(_1), _1, _1);
		PrestigeLevel prestigeLevel2 = _0024rRD(_1);
		if (prestigeLevel2 > prestigeLevel)
		{
			for (int i = (int)(prestigeLevel + 1); i <= (int)prestigeLevel2; i++)
			{
				_0024UBc(_1, (PrestigeLevel)i);
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.DistrictPrestigeLevelUp, (int)_1, i));
			}
		}
		return true;
	}

	private void _0024tBc(GameEvent _1)
	{
		if (!(_1 is GameEventDefault { m_p1: var p }) || p <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			DistrictType key = (DistrictType)item.Key;
			if (!m_dcBase._0024rXe(key) && item.Value.ChasmId == p)
			{
				m_dcBase._0024RXe(key);
				_0024vBc(key);
				_0024lPB("OnChasmBegin::AddDistrict, type={0}", key);
			}
		}
	}

	private void _0024TBc(GameEvent _1)
	{
		if (!(_1 is GameEventDefault { m_p1: var p }) || p <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			ConfigDataDistrictInfo value = item.Value;
			DistrictType key = (DistrictType)item.Key;
			if (value.ChasmId == p && m_dcBase._0024rXe(key))
			{
				m_dcBase._0024sXe(key);
				_0024VBc(key);
			}
		}
	}

	private void _0024uBc(GameEvent _1)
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
				m_dcBase._0024RXe(key);
				_0024vBc(key);
				_0024lPB("OnCompleteWayPointEvent::AddDistrict, type={0}", key);
			}
		}
	}

	protected void _0024UBc(DistrictType _1, PrestigeLevel _1)
	{
		if (_0024Wlb != null)
		{
			_0024Wlb(_1, _1);
		}
	}

	protected void _0024vBc(DistrictType _1)
	{
		if (_0024xlb != null)
		{
			_0024xlb(_1);
		}
	}

	protected void _0024VBc(DistrictType _1)
	{
		if (_0024Xlb != null)
		{
			_0024Xlb(_1);
		}
	}
}
