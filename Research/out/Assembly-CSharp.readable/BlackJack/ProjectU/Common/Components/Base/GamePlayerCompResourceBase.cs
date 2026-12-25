using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompResourceBase : GamePlayerCompBase, IGamePlayerCompResourceBase, IGamePlayerComp, IGamePlayerResourceBase
{
	private IGamePlayerCompBasicCtxBase _0024EOb;

	private IResourceDataContainerBase _0024fOb;

	[CompilerGenerated]
	private Action<int, bool> _0024FOb;

	public event Action<int, bool> MonthCardValidEvent
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = _0024FOb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024FOb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = _0024FOb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024FOb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompResourceBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Resource";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024fOb = _0024NrB()._0024Prd();
		_0024EOb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024CAe(int p1)
	{
		MonthCard monthCard = _0024cAe(p1);
		if (monthCard == null)
		{
			return false;
		}
		return monthCard.ExpiredTime > _0024EOb._0024PUd();
	}

	public void _0024Ame(int p1, DateTime p2)
	{
		_0024cAe(p1);
		bool p3 = _0024CAe(p1);
		_0024fOb._0024QgE(p1, p2);
		if (_0024CAe(p1))
		{
			_0024zfc(p1, p3);
		}
	}

	public void _0024bme(int p1)
	{
		_0024fOb._0024rgE(p1);
	}

	public int _0024dAe(MonthCardEffectType p1)
	{
		int num = 0;
		DateTime p2 = _0024EOb._0024PUd();
		foreach (MonthCard item in _0024fOb._0024SgE(p2))
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(item.CardId);
			if (configDataMonthCardInfo == null)
			{
				continue;
			}
			foreach (MonthCardEffectInfo effectInfo in configDataMonthCardInfo.EffectInfoList)
			{
				if (effectInfo.Type == p1)
				{
					num += effectInfo.P1;
				}
			}
		}
		return num;
	}

	public int _0024Bme(MonthCardEffectType p1, int p2)
	{
		int num = 0;
		DateTime dateTime = _0024EOb._0024PUd();
		MonthCard monthCard = _0024cAe(p2);
		if (monthCard == null || dateTime >= monthCard.ExpiredTime)
		{
			return 0;
		}
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(p2);
		if (configDataMonthCardInfo == null)
		{
			return 0;
		}
		foreach (MonthCardEffectInfo effectInfo in configDataMonthCardInfo.EffectInfoList)
		{
			if (effectInfo.Type == p1)
			{
				num += effectInfo.P1;
			}
		}
		return num;
	}

	public MonthCard _0024cAe(int p1)
	{
		return _0024fOb._0024RgE(p1);
	}

	public int _0024cme(int p1)
	{
		MonthCard monthCard = _0024cAe(p1);
		if (monthCard == null || monthCard.ExpiredTime == DateTime.MinValue)
		{
			return -1;
		}
		DateTime dateTime = _0024EOb._0024PUd();
		if (monthCard.ExpiredTime < dateTime)
		{
			return -1;
		}
		return (int)Math.Ceiling((monthCard.ExpiredTime - dateTime).TotalDays);
	}

	private void _0024zfc(int p1, bool p2)
	{
		if (_0024FOb != null)
		{
			_0024FOb(p1, p2);
		}
	}
}
