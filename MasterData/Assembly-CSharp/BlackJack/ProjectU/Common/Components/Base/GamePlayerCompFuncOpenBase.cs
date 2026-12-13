using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFuncOpenBase : GamePlayerCompBase, IGamePlayerCompFuncOpenBase, IGamePlayerComp, IGamePlayerFuncOpenBase, IGameEventPipeListener
{
	private IGamePlayerCompBasicCtxBase _0024gKb;

	private IGamePlayerCompEventPipeBase _0024GKb;

	private IGamePlayerCompConditionBase _0024hKb;

	[CompilerGenerated]
	private Action<GameFunctionType> _0024HKb;

	private List<GameFunctionType> _0024iKb;

	private static readonly HashSet<GameEventIdDefine> _0024IKb = new HashSet<GameEventIdDefine>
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
			Action<GameFunctionType> action = _0024HKb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024HKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GameFunctionType> action = _0024HKb;
			Action<GameFunctionType> action2;
			do
			{
				action2 = action;
				Action<GameFunctionType> value2 = (Action<GameFunctionType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024HKb, value2, action2);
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
		_0024gKb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024GKb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024hKb = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024GKb._0024PsD(this);
		HashSet<GameFunctionType> hashSet = new HashSet<GameFunctionType>();
		bool flag = false;
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			if (!_0024bUD(value, out var ))
			{
				continue;
			}
			if (!_0024gKb._0024RID(value))
			{
				LogicTools._0024pGb(ref _0024iKb);
				_0024iKb.Add(value);
			}
			hashSet.Add(value);
			if (value == GameFunctionType.GameFunctionType_PeakArena)
			{
				ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = _0024yTB(value);
				if (!_0024hKb._0024aPD(configDataGameFunctionOpenInfo.OpenCondition, out ))
				{
					flag = true;
				}
			}
		}
		_0024gKb._0024MjD(hashSet);
		if (flag)
		{
			_0024gKb._0024njD(new GameFunctionType[1] { GameFunctionType.GameFunctionType_PeakArena });
		}
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		if (_0024iKb != null)
		{
			foreach (GameFunctionType item in _0024iKb)
			{
				_0024xTB(item);
			}
			_0024iKb.Clear();
		}
		return true;
	}

	public bool _0024bUD(GameFunctionType _1, out int _1)
	{
		ConfigDataGameFunctionOpenInfo configDataGameFunctionOpenInfo = _0024yTB(_1);
		if (configDataGameFunctionOpenInfo == null)
		{
			_1 = 0;
			return true;
		}
		if (_0024gKb._0024RID(_1))
		{
			_1 = 0;
			return true;
		}
		return _0024hKb._0024aPD(configDataGameFunctionOpenInfo.OpenCondition, out _1);
	}

	public bool _0024BUD(GameFunctionType _1)
	{
		int _2 = 0;
		return _0024bUD(_1, out _2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024IKb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024XTB(_1.m_eventId))
		{
			return;
		}
		foreach (GameFunctionType value in Enum.GetValues(typeof(GameFunctionType)))
		{
			if (!_0024gKb._0024RID(value) && _0024bUD(value, out var _))
			{
				_0024gKb._0024MjD(new GameFunctionType[1] { value });
				_0024xTB(value);
			}
		}
	}

	protected void _0024xTB(GameFunctionType _1)
	{
		_0024gQB("func open, funcType={0}", _1);
		if (_0024HKb != null)
		{
			_0024HKb(_1);
		}
	}

	private bool _0024XTB(GameEventIdDefine _1)
	{
		return _0024IKb.Contains(_1);
	}

	private ConfigDataGameFunctionOpenInfo _0024yTB(GameFunctionType _1)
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
