using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompULRBoxBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompULRBoxBase, IGamePlayerComp, IGamePlayerULRBoxBase, IGameEventPipeListener
{
	[CompilerGenerated]
	private Action<int, bool> _0024lNb;

	private IULRBoxDataContainerBase _0024LNb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerFuncOpenBase m_compGameFunBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	protected Dictionary<int, ConfigDataULRBoxInfo> m_waitUnlockOfCondition = new Dictionary<int, ConfigDataULRBoxInfo>();

	protected Dictionary<int, ConfigDataULRBoxInfo> m_waitUnlockOfItem = new Dictionary<int, ConfigDataULRBoxInfo>();

	public event Action<int, bool> EventOnULRBoxUpgrade
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = _0024lNb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = _0024lNb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "ULRBox";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024LNb = _0024kPB()._0024imd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGameFunBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compPipeBase._0024ZMD(this);
		m_compBagBase._0024dCD((BagItem bagItem) =>
		{
			if (bagItem != null && bagItem.ItemConfig.FunParams.Count == 1)
			{
				int num = bagItem.ItemConfig.FunParams.get_Item(0);
				if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(num) != null)
				{
					_0024ylc(num, bagItem.m_itemId);
				}
			}
		}, ItemType.ItemType_ULRBoxItem, 0);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compBagBase == null)
		{
			return;
		}
		m_compBagBase._0024DCD((BagItem bagItem) =>
		{
			if (bagItem != null && bagItem.ItemConfig.FunParams.Count == 1)
			{
				int num = bagItem.ItemConfig.FunParams.get_Item(0);
				if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(num) != null)
				{
					_0024ylc(num, bagItem.m_itemId);
				}
			}
		}, ItemType.ItemType_ULRBoxItem, 0);
	}

	public bool _0024Rje(int _1, int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024LNb._0024MdE(_1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		int num = uLRBoxInfo._0024PMb();
		if (num <= 0)
		{
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(num);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		return configDataUnrealSeaSetting.ActivityID == _1;
	}

	public ULRBoxInfo _0024sje(int _1)
	{
		return _0024LNb._0024MdE(_1);
	}

	protected void _0024Vlc()
	{
		m_waitUnlockOfCondition.Clear();
		m_waitUnlockOfItem.Clear();
		foreach (KeyValuePair<int, ConfigDataULRBoxInfo> item in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo())
		{
			ConfigDataULRBoxInfo value = item.Value;
			if (_0024LNb._0024MdE(value.ID) == null)
			{
				if (value.NeedListenEvent())
				{
					m_waitUnlockOfCondition.set_Item(value.ID, value);
				}
				if (value.NormalUnlockItem > 0)
				{
					m_waitUnlockOfItem.set_Item(value.NormalUnlockItem, value);
				}
				if (value.ULRUnlockItem > 0)
				{
					m_waitUnlockOfItem.set_Item(value.ULRUnlockItem, value);
				}
			}
		}
	}

	protected bool _0024wlc()
	{
		int ;
		return m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_ULRBox, out );
	}

	protected bool _0024Wlc(ConfigDataULRBoxInfo _1)
	{
		if (_1 == null || _1.NormalUnlockConds.Count == 0)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(_1.NormalUnlockConds, out _2);
	}

	private void _0024xlc(int _1)
	{
		m_waitUnlockOfCondition.Remove(_1);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataULRBoxInfo> item in m_waitUnlockOfItem)
		{
			if (item.Value.ID == _1)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			m_waitUnlockOfItem.Remove(item2);
		}
	}

	private void _0024Xlc()
	{
		if (m_waitUnlockOfCondition.Count == 0)
		{
			return;
		}
		ConfigDataULRBoxInfo[] array = new ConfigDataULRBoxInfo[m_waitUnlockOfCondition.Count];
		m_waitUnlockOfCondition.Values.CopyTo(array, 0);
		foreach (ConfigDataULRBoxInfo configDataULRBoxInfo in array)
		{
			if (!_0024Wlc(configDataULRBoxInfo))
			{
				continue;
			}
			ULRBoxInfo uLRBoxInfo = _0024LNb._0024ndE(configDataULRBoxInfo.ID, m_compBasicCtxBase._0024Jpd(), _1: false);
			if (uLRBoxInfo != null)
			{
				_0024lPB("[ULRBox] unlock box:{0} unlock time:{1} ULRVersion:{2}", uLRBoxInfo.BoxId, uLRBoxInfo.UnlockDate, uLRBoxInfo.ULRVersion);
				_0024xlc(configDataULRBoxInfo.ID);
				m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ULRBoxUpgrade, uLRBoxInfo.BoxId));
				if (_0024lNb != null)
				{
					_0024lNb(uLRBoxInfo.BoxId, arg2: false);
				}
			}
		}
	}

	private void _0024ylc(int _1, int _1)
	{
		ULRBoxInfo uLRBoxInfo = _0024LNb._0024MdE(_1);
		if (uLRBoxInfo != null)
		{
			if (!uLRBoxInfo.ULRVersion && uLRBoxInfo.BoxConf.CanUseItemUnlockULRVersion(_1))
			{
				_0024LNb._0024NdE(_1);
				if (_0024lNb != null)
				{
					_0024lNb(uLRBoxInfo.BoxId, arg2: false);
				}
				m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ULRBoxUpgrade, uLRBoxInfo.BoxId, 1));
				_0024lPB("[ULRBox] upgrage box:{0} unlock time:{1} ULRVersion:{2}", uLRBoxInfo.BoxId, uLRBoxInfo.UnlockDate, uLRBoxInfo.ULRVersion);
			}
			return;
		}
		ConfigDataULRBoxInfo value = null;
		if (!m_waitUnlockOfItem.TryGetValue(_1, out value))
		{
			return;
		}
		uLRBoxInfo = null;
		if (value.CanUseItemUnlockULRVersion(_1))
		{
			uLRBoxInfo = _0024LNb._0024ndE(_1, m_compBasicCtxBase._0024Jpd(), _1: true);
		}
		else if (value.CanUseItemUnlockNormalVersion(_1))
		{
			uLRBoxInfo = _0024LNb._0024ndE(_1, m_compBasicCtxBase._0024Jpd(), _1: false);
		}
		if (uLRBoxInfo != null)
		{
			if (_0024lNb != null)
			{
				_0024lNb(uLRBoxInfo.BoxId, arg2: false);
			}
			m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.ULRBoxUpgrade, uLRBoxInfo.BoxId));
			_0024lPB("[ULRBox] unlock box:{0} unlock time:{1} ULRVersion:{2}", uLRBoxInfo.BoxId, uLRBoxInfo.UnlockDate, uLRBoxInfo.ULRVersion);
			_0024xlc(uLRBoxInfo.BoxId);
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CharacterAdd,
			GameEventIdDefine.PlayerLevelUp
		};
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024Ylc(gameEventDefault2.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLevelUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024zlc(gameEventDefault.m_p1);
			}
			break;
		}
	}

	private void _0024Ylc(int _1)
	{
		_0024lPB("[ULRBox] OnNewCharacterNotify have a new character:{0}", _1);
		_0024Xlc();
	}

	private void _0024zlc(int _1)
	{
		_0024Xlc();
	}

	private void _0024Zlc(BagItem _1)
	{
		if (_1 != null && _1.ItemConfig.FunParams.Count == 1)
		{
			int num = _1.ItemConfig.FunParams.get_Item(0);
			if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(num) != null)
			{
				_0024ylc(num, _1.m_itemId);
			}
		}
	}
}
