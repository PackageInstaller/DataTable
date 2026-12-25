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
	private Action<DistrictType, PrestigeLevel> _0024Uob;

	[CompilerGenerated]
	private Action<DistrictType> _0024vob;

	[CompilerGenerated]
	private Action<DistrictType> _0024Vob;

	private IGamePlayerCompEventPipeBase _0024wob;

	private IOperateLog _0024Wob;

	private static readonly HashSet<GameEventIdDefine> _0024xob = new HashSet<GameEventIdDefine>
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
			Action<DistrictType, PrestigeLevel> action = _0024Uob;
			Action<DistrictType, PrestigeLevel> action2;
			do
			{
				action2 = action;
				Action<DistrictType, PrestigeLevel> value2 = (Action<DistrictType, PrestigeLevel>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Uob, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType, PrestigeLevel> action = _0024Uob;
			Action<DistrictType, PrestigeLevel> action2;
			do
			{
				action2 = action;
				Action<DistrictType, PrestigeLevel> value2 = (Action<DistrictType, PrestigeLevel>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Uob, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DistrictType> EventOnDistrictOpen
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType> action = _0024vob;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024vob, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType> action = _0024vob;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024vob, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<DistrictType> EventOnDistrictClosed
	{
		[CompilerGenerated]
		add
		{
			Action<DistrictType> action = _0024Vob;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Vob, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DistrictType> action = _0024Vob;
			Action<DistrictType> action2;
			do
			{
				action2 = action;
				Action<DistrictType> value2 = (Action<DistrictType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Vob, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public GamePlayerCompPrestigeBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024crd();
		m_compWorldMapBase = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024wob = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Wob = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024wob._0024RtD(this);
		return true;
	}

	public override string GetName()
	{
		return "Prestige";
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024xob.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (_0024xob.Contains(p1.m_eventId))
		{
			switch (p1.m_eventId)
			{
			case GameEventIdDefine.ChasmBegin:
				_0024Gfc(p1);
				break;
			case GameEventIdDefine.ChasmEnd:
				_0024hfc(p1);
				break;
			case GameEventIdDefine.CompleteWayPointEvent:
				_0024Hfc(p1);
				break;
			}
		}
	}

	public int _0024kyD(DistrictType p1)
	{
		return m_dcBase._0024RFE(p1);
	}

	public PrestigeLevel _0024KyD(DistrictType p1)
	{
		if (!_0024lyD(p1))
		{
			return PrestigeLevel.PrestigeLevel_None;
		}
		int num = _0024kyD(p1);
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

	public bool _0024lyD(DistrictType p1)
	{
		ConfigDataDistrictInfo configDataDistrictInfo = ConfigDataLoader.Instance.GetConfigDataDistrictInfo((int)p1);
		if (configDataDistrictInfo == null)
		{
			return false;
		}
		if (configDataDistrictInfo.OpenID != 0 && !m_compWorldMapBase._0024fXD(configDataDistrictInfo.OpenID))
		{
			return false;
		}
		return m_dcBase._0024qFE(p1);
	}

	public IEnumerable<DistrictPrestigeInfo> _0024LyD()
	{
		return m_dcBase._0024SFE();
	}

	public bool _0024KLe(DistrictType p1, int p2, GameFunctionType p3, string p4 = null)
	{
		if (!_0024lyD(p1))
		{
			return false;
		}
		PrestigeLevel prestigeLevel = _0024KyD(p1);
		m_dcBase._0024sFE(p1, p2);
		_0024Wob.OutputDistrictPrestigeExpOperateLog(p1, p2, m_dcBase._0024RFE(p1), p3, p4);
		PrestigeLevel prestigeLevel2 = _0024KyD(p1);
		if (prestigeLevel2 > prestigeLevel)
		{
			for (int i = (int)(prestigeLevel + 1); i <= (int)prestigeLevel2; i++)
			{
				_0024ifc(p1, (PrestigeLevel)i);
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.DistrictPrestigeLevelUp, (int)p1, i));
			}
		}
		return true;
	}

	private void _0024Gfc(GameEvent p1)
	{
		if (!(p1 is GameEventDefault { m_p1: var p2 }) || p2 <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			DistrictType key = (DistrictType)item.Key;
			if (!m_dcBase._0024qFE(key) && item.Value.ChasmId == p2)
			{
				m_dcBase._0024QFE(key);
				_0024Ifc(key);
				_0024OrB("OnChasmBegin::AddDistrict, type={0}", key);
			}
		}
	}

	private void _0024hfc(GameEvent p1)
	{
		if (!(p1 is GameEventDefault { m_p1: var p2 }) || p2 <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			ConfigDataDistrictInfo value = item.Value;
			DistrictType key = (DistrictType)item.Key;
			if (value.ChasmId == p2 && m_dcBase._0024qFE(key))
			{
				m_dcBase._0024rFE(key);
				_0024jfc(key);
			}
		}
	}

	private void _0024Hfc(GameEvent p1)
	{
		if (!(p1 is EnumableGameEvent { m_p1: var p2 }) || p2 <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataDistrictInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
		{
			DistrictType key = (DistrictType)item.Key;
			if (item.Value.OpenID == p2)
			{
				m_dcBase._0024QFE(key);
				_0024Ifc(key);
				_0024OrB("OnCompleteWayPointEvent::AddDistrict, type={0}", key);
			}
		}
	}

	protected void _0024ifc(DistrictType p1, PrestigeLevel p2)
	{
		if (_0024Uob != null)
		{
			_0024Uob(p1, p2);
		}
	}

	protected void _0024Ifc(DistrictType p1)
	{
		if (_0024vob != null)
		{
			_0024vob(p1);
		}
	}

	protected void _0024jfc(DistrictType p1)
	{
		if (_0024Vob != null)
		{
			_0024Vob(p1);
		}
	}
}
