using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompULRBoxBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompULRBoxBase, IGamePlayerComp, IGamePlayerULRBoxBase, IGameEventPipeListener
{
	[CompilerGenerated]
	private Action<int, bool> _0024erb;

	private IULRBoxDataContainerBase _0024Erb;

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
			Action<int, bool> action = _0024erb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024erb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = _0024erb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024erb, value2, action2);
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
		_0024Erb = _0024NrB()._0024nRd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compGameFunBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compPipeBase._0024RtD(this);
		m_compBagBase._0024DID((BagItem p1) =>
		{
			if (p1 != null && p1.ItemConfig.FunParams.Count == 1)
			{
				int p2 = p1.ItemConfig.FunParams.get_Item(0);
				if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p2) != null)
				{
					_0024Iqc(p2, p1.m_itemId);
				}
			}
		}, ItemType.ItemType_ULRBoxItem, 0);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compBagBase == null)
		{
			return;
		}
		m_compBagBase._0024eID((BagItem p1) =>
		{
			if (p1 != null && p1.ItemConfig.FunParams.Count == 1)
			{
				int p2 = p1.ItemConfig.FunParams.get_Item(0);
				if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p2) != null)
				{
					_0024Iqc(p2, p1.m_itemId);
				}
			}
		}, ItemType.ItemType_ULRBoxItem, 0);
	}

	public bool _0024Are(int p1, int p2)
	{
		ULRBoxInfo uLRBoxInfo = _0024Erb._0024ULE(p1);
		if (uLRBoxInfo == null)
		{
			return false;
		}
		int num = uLRBoxInfo._0024znb();
		if (num <= 0)
		{
			return false;
		}
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(num);
		if (configDataUnrealSeaSetting == null)
		{
			return false;
		}
		return configDataUnrealSeaSetting.ActivityID == p2;
	}

	public ULRBoxInfo _0024bre(int p1)
	{
		return _0024Erb._0024ULE(p1);
	}

	protected void _0024gqc()
	{
		m_waitUnlockOfCondition.Clear();
		m_waitUnlockOfItem.Clear();
		foreach (KeyValuePair<int, ConfigDataULRBoxInfo> item in ConfigDataLoader.Instance.GetAllConfigDataULRBoxInfo())
		{
			ConfigDataULRBoxInfo value = item.Value;
			if (_0024Erb._0024ULE(value.ID) == null)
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

	protected bool _0024Gqc()
	{
		int p;
		return m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_ULRBox, out p);
	}

	protected bool _0024hqc(ConfigDataULRBoxInfo p1)
	{
		if (p1 == null || p1.NormalUnlockConds.Count == 0)
		{
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(p1.NormalUnlockConds, out p2);
	}

	private void _0024Hqc(int p1)
	{
		m_waitUnlockOfCondition.Remove(p1);
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataULRBoxInfo> item in m_waitUnlockOfItem)
		{
			if (item.Value.ID == p1)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			m_waitUnlockOfItem.Remove(item2);
		}
	}

	private void _0024iqc()
	{
		if (m_waitUnlockOfCondition.Count == 0)
		{
			return;
		}
		ConfigDataULRBoxInfo[] array = new ConfigDataULRBoxInfo[m_waitUnlockOfCondition.Count];
		m_waitUnlockOfCondition.Values.CopyTo(array, 0);
		foreach (ConfigDataULRBoxInfo configDataULRBoxInfo in array)
		{
			if (!_0024hqc(configDataULRBoxInfo))
			{
				continue;
			}
			ULRBoxInfo uLRBoxInfo = _0024Erb._0024vLE(configDataULRBoxInfo.ID, m_compBasicCtxBase._0024PUd(), p3: false);
			if (uLRBoxInfo != null)
			{
				_0024OrB("[ULRBox] unlock box:{0} unlock time:{1} ULRVersion:{2}", uLRBoxInfo.BoxId, uLRBoxInfo.UnlockDate, uLRBoxInfo.ULRVersion);
				_0024Hqc(configDataULRBoxInfo.ID);
				m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ULRBoxUpgrade, uLRBoxInfo.BoxId));
				if (_0024erb != null)
				{
					_0024erb(uLRBoxInfo.BoxId, arg2: false);
				}
			}
		}
	}

	private void _0024Iqc(int p1, int p2)
	{
		ULRBoxInfo uLRBoxInfo = _0024Erb._0024ULE(p1);
		if (uLRBoxInfo != null)
		{
			if (!uLRBoxInfo.ULRVersion && uLRBoxInfo.BoxConf.CanUseItemUnlockULRVersion(p2))
			{
				_0024Erb._0024VLE(p1);
				if (_0024erb != null)
				{
					_0024erb(uLRBoxInfo.BoxId, arg2: false);
				}
				m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ULRBoxUpgrade, uLRBoxInfo.BoxId, 1));
				_0024OrB("[ULRBox] upgrage box:{0} unlock time:{1} ULRVersion:{2}", uLRBoxInfo.BoxId, uLRBoxInfo.UnlockDate, uLRBoxInfo.ULRVersion);
			}
			return;
		}
		ConfigDataULRBoxInfo value = null;
		if (!m_waitUnlockOfItem.TryGetValue(p2, out value))
		{
			return;
		}
		uLRBoxInfo = null;
		if (value.CanUseItemUnlockULRVersion(p2))
		{
			uLRBoxInfo = _0024Erb._0024vLE(p1, m_compBasicCtxBase._0024PUd(), p3: true);
		}
		else if (value.CanUseItemUnlockNormalVersion(p2))
		{
			uLRBoxInfo = _0024Erb._0024vLE(p1, m_compBasicCtxBase._0024PUd(), p3: false);
		}
		if (uLRBoxInfo != null)
		{
			if (_0024erb != null)
			{
				_0024erb(uLRBoxInfo.BoxId, arg2: false);
			}
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ULRBoxUpgrade, uLRBoxInfo.BoxId));
			_0024OrB("[ULRBox] unlock box:{0} unlock time:{1} ULRVersion:{2}", uLRBoxInfo.BoxId, uLRBoxInfo.UnlockDate, uLRBoxInfo.ULRVersion);
			_0024Hqc(uLRBoxInfo.BoxId);
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CharacterAdd,
			GameEventIdDefine.PlayerLevelUp
		};
	}

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024jqc(gameEventDefault2.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLevelUp:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024Jqc(gameEventDefault.m_p1);
			}
			break;
		}
	}

	private void _0024jqc(int p1)
	{
		_0024OrB("[ULRBox] OnNewCharacterNotify have a new character:{0}", p1);
		_0024iqc();
	}

	private void _0024Jqc(int p1)
	{
		_0024iqc();
	}

	private void _0024kqc(BagItem p1)
	{
		if (p1 != null && p1.ItemConfig.FunParams.Count == 1)
		{
			int p2 = p1.ItemConfig.FunParams.get_Item(0);
			if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p2) != null)
			{
				_0024Iqc(p2, p1.m_itemId);
			}
		}
	}
}
