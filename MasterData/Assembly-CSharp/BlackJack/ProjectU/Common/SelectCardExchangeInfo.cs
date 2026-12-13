using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SelectCardExchangeInfo
{
	[CompilerGenerated]
	private int _0024aOA;

	[CompilerGenerated]
	private int _0024AOA;

	[CompilerGenerated]
	private int _0024bOA;

	[CompilerGenerated]
	private int _0024BOA;

	public int ExchangeId
	{
		[CompilerGenerated]
		get
		{
			return _0024aOA;
		}
		[CompilerGenerated]
		set
		{
			_0024aOA = value;
		}
	}

	public int FromId
	{
		[CompilerGenerated]
		get
		{
			return _0024AOA;
		}
		[CompilerGenerated]
		set
		{
			_0024AOA = value;
		}
	}

	public int ToId
	{
		[CompilerGenerated]
		get
		{
			return _0024bOA;
		}
		[CompilerGenerated]
		set
		{
			_0024bOA = value;
		}
	}

	public int Times
	{
		[CompilerGenerated]
		get
		{
			return _0024BOA;
		}
		[CompilerGenerated]
		set
		{
			_0024BOA = value;
		}
	}
}
