using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompResourceBase : GamePlayerCompBase, IGamePlayerCompResourceBase, IGamePlayerComp, IGamePlayerResourceBase
{
	private IGamePlayerCompBasicCtxBase _0024hob;

	private IResourceDataContainerBase _0024Hob;

	[CompilerGenerated]
	private Action<int, bool> _0024iob;

	public event Action<int, bool> MonthCardValidEvent
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = _0024iob;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024iob, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = _0024iob;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024iob, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GamePlayerCompResourceBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024Hob = _0024fQB()._0024Nqd();
		_0024hob = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024AZD(int _1)
	{
		MonthCard monthCard = _0024aZD(_1);
		if (monthCard == null)
		{
			return false;
		}
		return monthCard.ExpiredTime > _0024hob._0024NTd();
	}

	public void _0024LKe(int _1, DateTime _1)
	{
		_0024aZD(_1);
		bool flag = _0024AZD(_1);
		_0024Hob._0024afE(_1, _1);
		if (_0024AZD(_1))
		{
			_0024lEc(_1, flag);
		}
	}

	public void _0024mKe(int _1)
	{
		_0024Hob._0024AfE(_1);
	}

	public int _0024bZD(MonthCardEffectType _1)
	{
		int num = 0;
		DateTime dateTime = _0024hob._0024NTd();
		foreach (MonthCard item in _0024Hob._0024cfE(dateTime))
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(item.CardId);
			if (configDataMonthCardInfo == null)
			{
				continue;
			}
			foreach (MonthCardEffectInfo effectInfo in configDataMonthCardInfo.EffectInfoList)
			{
				if (effectInfo.Type == _1)
				{
					num += effectInfo.P1;
				}
			}
		}
		return num;
	}

	public int _0024MKe(MonthCardEffectType _1, int _1)
	{
		int num = 0;
		DateTime dateTime = _0024hob._0024NTd();
		MonthCard monthCard = _0024aZD(_1);
		if (monthCard == null || dateTime >= monthCard.ExpiredTime)
		{
			return 0;
		}
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1);
		if (configDataMonthCardInfo == null)
		{
			return 0;
		}
		foreach (MonthCardEffectInfo effectInfo in configDataMonthCardInfo.EffectInfoList)
		{
			if (effectInfo.Type == _1)
			{
				num += effectInfo.P1;
			}
		}
		return num;
	}

	public MonthCard _0024aZD(int _1)
	{
		return _0024Hob._0024bfE(_1);
	}

	public int _0024nKe(int _1)
	{
		MonthCard monthCard = _0024aZD(_1);
		if (monthCard == null || monthCard.ExpiredTime == DateTime.MinValue)
		{
			return -1;
		}
		DateTime dateTime = _0024hob._0024NTd();
		if (monthCard.ExpiredTime < dateTime)
		{
			return -1;
		}
		return (int)Math.Ceiling((monthCard.ExpiredTime - dateTime).TotalDays);
	}

	private void _0024lEc(int _1, bool _1)
	{
		if (_0024iob != null)
		{
			_0024iob(_1, _1);
		}
	}
}
