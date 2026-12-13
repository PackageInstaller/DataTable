using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFuncOpenBase : GamePlayerCompBase, IGamePlayerCompFuncOpenBase, IGamePlayerComp, IGamePlayerFuncOpenBase, IGameEventPipeListener
{
	private IGamePlayerCompBasicCtxBase _0024gIb;

	private IGamePlayerCompEventPipeBase _0024GIb;

	private IGamePlayerCompConditionBase _0024hIb;

	[CompilerGenerated]
	private Action<GameFunctionType> _0024HIb;

	private List<GameFunctionType> _0024iIb;

	private static readonly HashSet<GameEventIdDefine> _0024IIb = new HashSet<GameEventIdDefine>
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
			Action<GameFunctionType> action = _0024HIb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024HIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameFunctionType> action = _0024HIb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024HIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompFuncOpenBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024gIb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024GIb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024hIb = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024GIb._0024ZMD(this);
		HashSet<GameFunctionType> hashSet = new HashSet<GameFunctionType>();
		bool flag = false;
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			if (!_0024lpD(value, out var ))
			{
				continue;
			}
			if (!_0024gIb._0024tDD(value))
			{
				LogicTools._0024MGb(ref _0024iIb);
				_0024iIb.Add(value);
			}
			hashSet.Add(value);
			if (value == GameFunctionType.GameFunctionType_PeakArena)
			{
				ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = _0024dtB(value);
				if (!_0024hIb._0024kkD(configDataGameFunctionOpenInfo.OpenCondition, out ))
				{
					flag = true;
				}
			}
		}
		_0024gIb._0024oeD(hashSet);
		if (flag)
		{
			_0024gIb._0024OeD(new GameFunctionType[1] { GameFunctionType.GameFunctionType_PeakArena });
		}
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		if (_0024iIb != null)
		{
			foreach (GameFunctionType item in _0024iIb)
			{
				_0024ctB(item);
			}
			_0024iIb.Clear();
		}
		return true;
	}

	public bool _0024lpD(GameFunctionType _1, out int _1)
	{
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = _0024dtB(_1);
		if (configDataGameFunctionOpenInfo == null)
		{
			_1 = 0;
			return true;
		}
		if (_0024gIb._0024tDD(_1))
		{
			_1 = 0;
			return true;
		}
		return _0024hIb._0024kkD(configDataGameFunctionOpenInfo.OpenCondition, out _1);
	}

	public bool _0024LpD(GameFunctionType _1)
	{
		int _2 = 0;
		return _0024lpD(_1, out _2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024IIb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024CtB(_1.m_eventId))
		{
			return;
		}
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			if (!_0024gIb._0024tDD(value) && _0024lpD(value, out var _))
			{
				_0024gIb._0024oeD(new GameFunctionType[1] { value });
				_0024ctB(value);
			}
		}
	}

	protected void _0024ctB(GameFunctionType _1)
	{
		_0024lPB("func open, funcType={0}", _1);
		if (_0024HIb != null)
		{
			_0024HIb(_1);
		}
	}

	private bool _0024CtB(GameEventIdDefine _1)
	{
		return _0024IIb.Contains(_1);
	}

	private ConfigDataGameFunctionOpenInfo _0024dtB(GameFunctionType _1)
	{
		foreach (KeyValuePair<int, ConfigDataGameFunctionOpenInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGameFunctionOpenInfo())
		{
			ConfigDataGameFunctionOpenInfo value = item.Value;
			if (value != null && value.GameFunctionType == _1)
			{
				return value;
			}
		}
		return null;
	}
}
