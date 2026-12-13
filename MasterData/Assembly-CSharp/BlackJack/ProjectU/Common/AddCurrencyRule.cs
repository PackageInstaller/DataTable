using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class AddCurrencyRule
{
	[CompilerGenerated]
	private CurrencyType _0024feA;

	[CompilerGenerated]
	private bool _0024FeA;

	public CurrencyType Currency
	{
		[CompilerGenerated]
		get
		{
			return _0024feA;
		}
		[CompilerGenerated]
		set
		{
			_0024feA = value;
		}
	}

	public bool CanExceedDailyLimit
	{
		[CompilerGenerated]
		get
		{
			return _0024FeA;
		}
		[CompilerGenerated]
		set
		{
			_0024FeA = value;
		}
	}
}
