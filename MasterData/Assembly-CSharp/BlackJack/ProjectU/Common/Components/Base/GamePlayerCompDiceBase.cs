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

	private IGamePlayerCompBagBase _0024FHb;

	private bool _0024gHb;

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
		m_dcBase = _0024kPB()._0024sLd();
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		_0024FHb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_DiceTable)
			{
				int num = iLBOperationalActivityBase._0024dCe();
				if (num != m_dcBase._0024fre())
				{
					m_dcBase._0024Fre(num);
					int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceFreeCount);
					m_dcBase._0024bre(configDataConfigableConstInt);
				}
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBasicBase.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024cre(0);
		};
		return true;
	}

	public void _0024TlD()
	{
		_0024gHb = !_0024gHb;
	}

	public bool _0024klD(int _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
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
		DateTime dateTime = m_compBasicBase._0024Jpd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024FCe();
		if (dateTime < dateTime2)
		{
			_1 = 6915;
			return false;
		}
		DateTime dateTime3 = iLBOperationalActivityBase._0024gCe();
		if (dateTime >= dateTime3)
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024KlD(int _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(_1);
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
		DateTime dateTime = m_compBasicBase._0024Jpd();
		DateTime dateTime2 = iLBOperationalActivityBase._0024FCe();
		if (dateTime < dateTime2)
		{
			_1 = 6915;
			return false;
		}
		DateTime dateTime3 = iLBOperationalActivityBase._0024GCe();
		if (dateTime >= dateTime3)
		{
			_1 = 6916;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024llD()
	{
		return m_dcBase._0024XQe();
	}

	public int _0024LlD()
	{
		return m_dcBase._0024yQe();
	}

	public void _0024mlD(int _1)
	{
		m_dcBase._0024YQe(_1);
	}

	public int _0024MlD()
	{
		return m_dcBase._0024zQe();
	}

	public void _0024nlD(int _1)
	{
		m_dcBase._0024ZQe(_1);
	}

	public int _0024NlD()
	{
		return m_dcBase._0024are();
	}

	public void _0024olD(int _1)
	{
		m_dcBase._0024Are(_1);
	}

	public bool _0024OlD(int _1, out int _1)
	{
		if (_0024FHb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		if (_0024FHb._0024TcD(out _1))
		{
			return false;
		}
		return m_dcBase._0024Cre(_1, out _1);
	}

	public void _0024plD(int _1)
	{
		m_dcBase._0024dre(_1);
	}

	public List<int> _0024PlD()
	{
		return m_dcBase._0024Dre();
	}

	public void _0024qlD(int _1, bool _1)
	{
		int num = ((!_1) ? 1 : 10);
		int num2 = m_dcBase._0024Bre();
		m_dcBase._0024cre(num2 + num);
		if (!_1)
		{
			int num3 = _0024llD();
			if (num3 > 0)
			{
				m_dcBase._0024bre(num3 - 1);
				return;
			}
		}
		IEnumerable<ItemInfo> diceConsumeItemInfos = ConfigDataDiceInfoHelper.GetDiceConsumeItemInfos(_1);
		if (diceConsumeItemInfos.Any())
		{
			foreach (ItemInfo item in diceConsumeItemInfos)
			{
				int num4 = (_1 ? (item.Count * 10) : item.Count);
				_0024FHb._0024ocD(item.ItemType, item.ItemId, num4, GameFunctionType.GameFunctionType_CatDiceTable);
			}
			return;
		}
		ConfigableConstId configableConstId = (_1 ? ConfigableConstId.ConfigableConstId_DiceTenDrawPrice : ConfigableConstId.ConfigableConstId_DiceDrawPrice);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_Crystal, -configDataConfigableConstInt, GameFunctionType.GameFunctionType_CatDiceTable);
	}

	public List<DiceHistoryInfo> _0024QlD()
	{
		return m_dcBase._0024Ere();
	}

	public void _0024rlD(List<BagItem> _1, long _1)
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceHistoryMaxCount);
		m_dcBase._0024ere(_1, _1, configDataConfigableConstInt);
	}

	public int _0024RlD()
	{
		return m_dcBase._0024fre();
	}

	public void _0024slD(int _1)
	{
		m_dcBase._0024Fre(_1);
	}

	public bool _0024SlD(int _1, bool _1, out int _1)
	{
		int num = m_dcBase._0024Bre();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceDrawDailyCount);
		int num2 = ((!_1) ? 1 : 10);
		if (num + num2 > configDataConfigableConstInt)
		{
			_1 = 9304;
			return false;
		}
		if (!_0024gHb)
		{
			if (_0024FHb._0024tcD())
			{
				_1 = 3001;
				return false;
			}
			if (_0024FHb._0024TcD(out _1))
			{
				return false;
			}
		}
		_1 = 0;
		if (!_1 && _0024llD() > 0)
		{
			return true;
		}
		IEnumerable<ItemInfo> diceConsumeItemInfos = ConfigDataDiceInfoHelper.GetDiceConsumeItemInfos(_1);
		if (diceConsumeItemInfos.Any())
		{
			foreach (ItemInfo item in diceConsumeItemInfos)
			{
				num2 = (_1 ? (item.Count * 10) : item.Count);
				if (!_0024FHb._0024ycD(item.ItemType, item.ItemId, num2))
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
			if (!m_compBasicBase._0024reD(CurrencyType.CurrencyType_Crystal, configDataConfigableConstInt2))
			{
				_1 = 6153;
				return false;
			}
		}
		return true;
	}

	public int _0024tlD()
	{
		return m_dcBase._0024Bre();
	}

	private void _0024QQB()
	{
		m_dcBase._0024cre(0);
	}

	private void _0024rQB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_DiceTable)
		{
			int num = _1._0024dCe();
			if (num != m_dcBase._0024fre())
			{
				m_dcBase._0024Fre(num);
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceFreeCount);
				m_dcBase._0024bre(configDataConfigableConstInt);
			}
		}
	}
}
