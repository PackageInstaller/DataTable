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

	private IGamePlayerCompBagBase _0024dkb;

	private bool _0024Dkb;

	public GamePlayerCompDiceBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024xrd();
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024dkb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_DiceTable)
			{
				int num = p1._0024eke();
				if (num != m_dcBase._0024oYe())
				{
					m_dcBase._0024OYe(num);
					int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceFreeCount);
					m_dcBase._0024kYe(configDataConfigableConstInt);
				}
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024lYe(0);
		};
		return true;
	}

	public void _0024LRD()
	{
		_0024Dkb = !_0024Dkb;
	}

	public bool _0024cRD(int p1, out int p2)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6902;
			return false;
		}
		if (!ConfigDataDiceInfoHelper.IsActivityValid(p1))
		{
			p2 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024Gke();
		if (dateTime < dateTime2)
		{
			p2 = 6915;
			return false;
		}
		DateTime dateTime3 = iLBOperationalActivityBase._0024hke();
		if (dateTime >= dateTime3)
		{
			p2 = 6916;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024CRD(int p1, out int p2)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6902;
			return false;
		}
		if (!ConfigDataDiceInfoHelper.IsActivityValid(p1))
		{
			p2 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024PUd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024Gke();
		if (dateTime < dateTime2)
		{
			p2 = 6915;
			return false;
		}
		DateTime dateTime3 = iLBOperationalActivityBase._0024Hke();
		if (dateTime >= dateTime3)
		{
			p2 = 6916;
			return false;
		}
		p2 = 0;
		return true;
	}

	public int _0024dRD()
	{
		return m_dcBase._0024GYe();
	}

	public int _0024DRD()
	{
		return m_dcBase._0024hYe();
	}

	public void _0024eRD(int p1)
	{
		m_dcBase._0024HYe(p1);
	}

	public int _0024ERD()
	{
		return m_dcBase._0024iYe();
	}

	public void _0024fRD(int p1)
	{
		m_dcBase._0024IYe(p1);
	}

	public int _0024FRD()
	{
		return m_dcBase._0024jYe();
	}

	public void _0024gRD(int p1)
	{
		m_dcBase._0024JYe(p1);
	}

	public bool _0024GRD(int p1, out int p2)
	{
		if (_0024dkb._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		if (_0024dkb._0024uiD(out p2))
		{
			return false;
		}
		return m_dcBase._0024LYe(p1, out p2);
	}

	public void _0024hRD(int p1)
	{
		m_dcBase._0024mYe(p1);
	}

	public List<int> _0024HRD()
	{
		return m_dcBase._0024MYe();
	}

	public void _0024iRD(int p1, bool p2)
	{
		int num = ((!p2) ? 1 : 10);
		int num2 = m_dcBase._0024KYe();
		m_dcBase._0024lYe(num2 + num);
		if (!p2)
		{
			int num3 = _0024dRD();
			if (num3 > 0)
			{
				m_dcBase._0024kYe(num3 - 1);
				return;
			}
		}
		IEnumerable<ItemInfo> diceConsumeItemInfos = ConfigDataDiceInfoHelper.GetDiceConsumeItemInfos(p1);
		if (diceConsumeItemInfos.Any())
		{
			foreach (ItemInfo item in diceConsumeItemInfos)
			{
				int p3 = (p2 ? (item.Count * 10) : item.Count);
				_0024dkb._0024OiD(item.ItemType, item.ItemId, p3, GameFunctionType.GameFunctionType_CatDiceTable);
			}
			return;
		}
		ConfigableConstId p4 = (p2 ? ConfigableConstId.ConfigableConstId_DiceTenDrawPrice : ConfigableConstId.ConfigableConstId_DiceDrawPrice);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt, GameFunctionType.GameFunctionType_CatDiceTable);
	}

	public List<DiceHistoryInfo> _0024IRD()
	{
		return m_dcBase._0024NYe();
	}

	public void _0024jRD(List<BagItem> p1, long p2)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceHistoryMaxCount);
		m_dcBase._0024nYe(p1, p2, configDataConfigableConstInt);
	}

	public int _0024JRD()
	{
		return m_dcBase._0024oYe();
	}

	public void _0024kRD(int p1)
	{
		m_dcBase._0024OYe(p1);
	}

	public bool _0024KRD(int p1, bool p2, out int p3)
	{
		int num = m_dcBase._0024KYe();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceDrawDailyCount);
		int num2 = ((!p2) ? 1 : 10);
		if (num + num2 > configDataConfigableConstInt)
		{
			p3 = 9304;
			return false;
		}
		if (!_0024Dkb)
		{
			if (_0024dkb._0024TiD())
			{
				p3 = 3001;
				return false;
			}
			if (_0024dkb._0024uiD(out p3))
			{
				return false;
			}
		}
		p3 = 0;
		if (!p2 && _0024dRD() > 0)
		{
			return true;
		}
		IEnumerable<ItemInfo> diceConsumeItemInfos = ConfigDataDiceInfoHelper.GetDiceConsumeItemInfos(p1);
		if (diceConsumeItemInfos.Any())
		{
			foreach (ItemInfo item in diceConsumeItemInfos)
			{
				num2 = (p2 ? (item.Count * 10) : item.Count);
				if (!_0024dkb._0024YiD(item.ItemType, item.ItemId, num2))
				{
					p3 = 3002;
					return false;
				}
			}
		}
		else
		{
			ConfigableConstId p4 = (p2 ? ConfigableConstId.ConfigableConstId_DiceTenDrawPrice : ConfigableConstId.ConfigableConstId_DiceDrawPrice);
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
			if (!m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt2))
			{
				p3 = 6153;
				return false;
			}
		}
		return true;
	}

	public int _0024lRD()
	{
		return m_dcBase._0024KYe();
	}

	private void _0024usB()
	{
		m_dcBase._0024lYe(0);
	}

	private void _0024UsB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_DiceTable)
		{
			int num = p1._0024eke();
			if (num != m_dcBase._0024oYe())
			{
				m_dcBase._0024OYe(num);
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceFreeCount);
				m_dcBase._0024kYe(configDataConfigableConstInt);
			}
		}
	}
}
