using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AddCurrencyRule
{
	[CompilerGenerated]
	private CurrencyType _0024aEA;

	[CompilerGenerated]
	private bool _0024AEA;

	public CurrencyType Currency
	{
		[CompilerGenerated]
		get
		{
			return _0024aEA;
		}
		[CompilerGenerated]
		set
		{
			_0024aEA = value;
		}
	}

	public bool CanExceedDailyLimit
	{
		[CompilerGenerated]
		get
		{
			return _0024AEA;
		}
		[CompilerGenerated]
		set
		{
			_0024AEA = value;
		}
	}
}
