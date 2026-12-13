using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AddCurrencyRule
{
	[CompilerGenerated]
	private CurrencyType _0024ieA;

	[CompilerGenerated]
	private bool _0024IeA;

	public CurrencyType Currency
	{
		[CompilerGenerated]
		get
		{
			return _0024ieA;
		}
		[CompilerGenerated]
		set
		{
			_0024ieA = value;
		}
	}

	public bool CanExceedDailyLimit
	{
		[CompilerGenerated]
		get
		{
			return _0024IeA;
		}
		[CompilerGenerated]
		set
		{
			_0024IeA = value;
		}
	}
}
