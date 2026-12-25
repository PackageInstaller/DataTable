using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFuncOpenBase : GamePlayerCompBase, IGamePlayerCompFuncOpenBase, IGamePlayerComp, IGamePlayerFuncOpenBase, IGameEventPipeListener
{
	private IGamePlayerCompBasicCtxBase _0024Dlb;

	private IGamePlayerCompEventPipeBase _0024elb;

	private IGamePlayerCompConditionBase _0024Elb;

	[CompilerGenerated]
	private Action<GameFunctionType> _0024flb;

	private List<GameFunctionType> _0024Flb;

	private static readonly HashSet<GameEventIdDefine> _0024glb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.PlayerLevelUp,
		GameEventIdDefine.CompleteWayPointEvent,
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.CampDialogComplete,
		GameEventIdDefine.UnrealSeaSectionComplete,
		GameEventIdDefine.AddItem,
		GameEventIdDefine.BuyItemFromGiftStore
	};

	public event Action<GameFunctionType> EventGameFuncOpen
	{
		[CompilerGenerated]
		add
		{
			Action<GameFunctionType> action = _0024flb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024flb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameFunctionType> action = _0024flb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024flb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompFuncOpenBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "FuncOpen";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Dlb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024elb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Elb = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024elb._0024RtD(this);
		HashSet<GameFunctionType> hashSet = new HashSet<GameFunctionType>();
		bool flag = false;
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			if (!_0024dVD(value, out var p))
			{
				continue;
			}
			if (!_0024Dlb._0024TJD(value))
			{
				LogicTools._0024vhb(ref _0024Flb);
				_0024Flb.Add(value);
			}
			hashSet.Add(value);
			if (value == GameFunctionType.GameFunctionType_PeakArena)
			{
				ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = _0024GUB(value);
				if (!_0024Elb._0024cQD(configDataGameFunctionOpenInfo.OpenCondition, out p))
				{
					flag = true;
				}
			}
		}
		_0024Dlb._0024OkD(hashSet);
		if (flag)
		{
			_0024Dlb._0024pkD(new GameFunctionType[1] { GameFunctionType.GameFunctionType_PeakArena });
		}
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		if (_0024Flb != null)
		{
			foreach (GameFunctionType item in _0024Flb)
			{
				_0024FUB(item);
			}
			_0024Flb.Clear();
		}
		return true;
	}

	public bool _0024dVD(GameFunctionType p1, out int p2)
	{
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = _0024GUB(p1);
		if (configDataGameFunctionOpenInfo == null)
		{
			p2 = 0;
			return true;
		}
		if (_0024Dlb._0024TJD(p1))
		{
			p2 = 0;
			return true;
		}
		return _0024Elb._0024cQD(configDataGameFunctionOpenInfo.OpenCondition, out p2);
	}

	public bool _0024DVD(GameFunctionType p1)
	{
		int p2 = 0;
		return _0024dVD(p1, out p2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024glb.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (!_0024gUB(p1.m_eventId))
		{
			return;
		}
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			if (!_0024Dlb._0024TJD(value) && _0024dVD(value, out var _))
			{
				_0024Dlb._0024OkD(new GameFunctionType[1] { value });
				_0024FUB(value);
			}
		}
	}

	protected void _0024FUB(GameFunctionType p1)
	{
		_0024OrB("func open, funcType={0}", p1);
		if (_0024flb != null)
		{
			_0024flb(p1);
		}
	}

	private bool _0024gUB(GameEventIdDefine p1)
	{
		return _0024glb.Contains(p1);
	}

	private ConfigDataGameFunctionOpenInfo _0024GUB(GameFunctionType p1)
	{
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo())
		{
			ConfigDataGameFunctionOpenInfo value = item.Value;
			if (value != null && value.GameFunctionType == p1)
			{
				return value;
			}
		}
		return null;
	}
}
