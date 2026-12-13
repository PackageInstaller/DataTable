using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompDiceBase : GamePlayerCompBase, IGamePlayerCompDiceBase, IGamePlayerDiceBase, IGamePlayerComp
{
	protected IDiceDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected GamePlayerCompBasicCtxBase m_compBasicBase;

	private IGamePlayerCompBagBase _0024FJb;

	private bool _0024gJb;

	public GamePlayerCompDiceBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Dice";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024vqd();
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024FJb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_DiceTable)
			{
				int num = iLBOperationalActivityBase._0024pIe();
				if (num != m_dcBase._0024zxe())
				{
					m_dcBase._0024Zxe(num);
					int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceFreeCount);
					m_dcBase._0024vxe(configDataConfigableConstInt);
				}
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024wxe(0);
		};
		return true;
	}

	public void _0024JQD()
	{
		_0024gJb = !_0024gJb;
	}

	public bool _0024aQD(int _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6902;
			return false;
		}
		if (!ConfigDataDiceInfoHelper.IsActivityValid(_1))
		{
			_1 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024RIe();
		if (dateTime < dateTime2)
		{
			_1 = 6915;
			return false;
		}
		DateTime dateTime3 = iLBOperationalActivityBase._0024sIe();
		if (dateTime >= dateTime3)
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024AQD(int _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6902;
			return false;
		}
		if (!ConfigDataDiceInfoHelper.IsActivityValid(_1))
		{
			_1 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024NTd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024RIe();
		if (dateTime < dateTime2)
		{
			_1 = 6915;
			return false;
		}
		DateTime dateTime3 = iLBOperationalActivityBase._0024SIe();
		if (dateTime >= dateTime3)
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024bQD()
	{
		return m_dcBase._0024Rxe();
	}

	public int _0024BQD()
	{
		return m_dcBase._0024sxe();
	}

	public void _0024cQD(int _1)
	{
		m_dcBase._0024Sxe(_1);
	}

	public int _0024CQD()
	{
		return m_dcBase._0024txe();
	}

	public void _0024dQD(int _1)
	{
		m_dcBase._0024Txe(_1);
	}

	public int _0024DQD()
	{
		return m_dcBase._0024uxe();
	}

	public void _0024eQD(int _1)
	{
		m_dcBase._0024Uxe(_1);
	}

	public bool _0024EQD(int _1, out int _1)
	{
		if (_0024FJb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (_0024FJb._0024shD(out _1))
		{
			return false;
		}
		return m_dcBase._0024Wxe(_1, out _1);
	}

	public void _0024fQD(int _1)
	{
		m_dcBase._0024xxe(_1);
	}

	public List<int> _0024FQD()
	{
		return m_dcBase._0024Xxe();
	}

	public void _0024gQD(int _1, bool _1)
	{
		int num = ((!_1) ? 1 : 10);
		int num2 = m_dcBase._0024Vxe();
		m_dcBase._0024wxe(num2 + num);
		if (!_1)
		{
			int num3 = _0024bQD();
			if (num3 > 0)
			{
				m_dcBase._0024vxe(num3 - 1);
				return;
			}
		}
		IEnumerable<ItemInfo> diceConsumeItemInfos = ConfigDataDiceInfoHelper.GetDiceConsumeItemInfos(_1);
		if (diceConsumeItemInfos.Any())
		{
			foreach (ItemInfo item in diceConsumeItemInfos)
			{
				int num4 = (_1 ? (item.Count * 10) : item.Count);
				_0024FJb._0024MhD(item.ItemType, item.ItemId, num4, GameFunctionType.GameFunctionType_CatDiceTable);
			}
			return;
		}
		ConfigableConstId configableConstId = (_1 ? ConfigableConstId.ConfigableConstId_DiceTenDrawPrice : ConfigableConstId.ConfigableConstId_DiceDrawPrice);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt, GameFunctionType.GameFunctionType_CatDiceTable);
	}

	public List<DiceHistoryInfo> _0024GQD()
	{
		return m_dcBase._0024Yxe();
	}

	public void _0024hQD(List<BagItem> _1, long _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceHistoryMaxCount);
		m_dcBase._0024yxe(_1, _1, configDataConfigableConstInt);
	}

	public int _0024HQD()
	{
		return m_dcBase._0024zxe();
	}

	public void _0024iQD(int _1)
	{
		m_dcBase._0024Zxe(_1);
	}

	public bool _0024IQD(int _1, bool _1, out int _1)
	{
		int num = m_dcBase._0024Vxe();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceDrawDailyCount);
		int num2 = ((!_1) ? 1 : 10);
		if (num + num2 > configDataConfigableConstInt)
		{
			_1 = 9304;
			return false;
		}
		if (!_0024gJb)
		{
			if (_0024FJb._0024RhD())
			{
				_1 = 3001;
				return false;
			}
			if (_0024FJb._0024shD(out _1))
			{
				return false;
			}
		}
		_1 = 0;
		if (!_1 && _0024bQD() > 0)
		{
			return true;
		}
		IEnumerable<ItemInfo> diceConsumeItemInfos = ConfigDataDiceInfoHelper.GetDiceConsumeItemInfos(_1);
		if (diceConsumeItemInfos.Any())
		{
			foreach (ItemInfo item in diceConsumeItemInfos)
			{
				num2 = (_1 ? (item.Count * 10) : item.Count);
				if (!_0024FJb._0024WhD(item.ItemType, item.ItemId, num2))
				{
					_1 = 3002;
					return false;
				}
			}
		}
		else
		{
			ConfigableConstId configableConstId = (_1 ? ConfigableConstId.ConfigableConstId_DiceTenDrawPrice : ConfigableConstId.ConfigableConstId_DiceDrawPrice);
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			if (!m_compBasicBase._0024PjD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt2))
			{
				_1 = 6153;
				return false;
			}
		}
		return true;
	}

	public int _0024jQD()
	{
		return m_dcBase._0024Vxe();
	}

	private void _0024LRB()
	{
		m_dcBase._0024wxe(0);
	}

	private void _0024mRB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_DiceTable)
		{
			int num = _1._0024pIe();
			if (num != m_dcBase._0024zxe())
			{
				m_dcBase._0024Zxe(num);
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceFreeCount);
				m_dcBase._0024vxe(configDataConfigableConstInt);
			}
		}
	}
}
