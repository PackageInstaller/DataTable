using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompResourceBase : GamePlayerCompBase, IGamePlayerCompResourceBase, IGamePlayerComp, IGamePlayerResourceBase
{
	private IGamePlayerCompBasicCtxBase _0024GLb;

	private IResourceDataContainerBase _0024hLb;

	[CompilerGenerated]
	private Action<int, bool> _0024HLb;

	public event Action<int, bool> MonthCardValidEvent
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = _0024HLb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024HLb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = _0024HLb;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024HLb, value2, action2);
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
		_0024hLb = _0024kPB()._0024KLd();
		_0024GLb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public bool _0024juD(int _1)
	{
		MonthCard monthCard = _0024IuD(_1);
		if (monthCard == null)
		{
			return false;
		}
		return monthCard.ExpiredTime > _0024GLb._0024Jpd();
	}

	public void _0024Zee(int _1, DateTime _1)
	{
		_0024IuD(_1);
		bool flag = _0024juD(_1);
		_0024hLb._0024Rye(_1, _1);
		if (_0024juD(_1))
		{
			_0024Lcc(_1, flag);
		}
	}

	public void _0024aEe(int _1)
	{
		_0024hLb._0024sye(_1);
	}

	public int _0024JuD(MonthCardEffectType _1)
	{
		int num = 0;
		DateTime dateTime = _0024GLb._0024Jpd();
		foreach (MonthCard item in _0024hLb._0024Tye(dateTime))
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

	public int _0024AEe(MonthCardEffectType _1, int _1)
	{
		int num = 0;
		DateTime dateTime = _0024GLb._0024Jpd();
		MonthCard monthCard = _0024IuD(_1);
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

	public MonthCard _0024IuD(int _1)
	{
		return _0024hLb._0024Sye(_1);
	}

	public int _0024bEe(int _1)
	{
		MonthCard monthCard = _0024IuD(_1);
		if (monthCard == null || monthCard.ExpiredTime == DateTime.MinValue)
		{
			return -1;
		}
		DateTime dateTime = _0024GLb._0024Jpd();
		if (monthCard.ExpiredTime < dateTime)
		{
			return -1;
		}
		return (int)Math.Ceiling((monthCard.ExpiredTime - dateTime).TotalDays);
	}

	private void _0024Lcc(int _1, bool _1)
	{
		if (_0024HLb != null)
		{
			_0024HLb(_1, _1);
		}
	}
}
