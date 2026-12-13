using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WishJewelrySelectRecordInfo
{
	[CompilerGenerated]
	private int _0024IOA;

	[CompilerGenerated]
	private int _0024jOA;

	[CompilerGenerated]
	private DateTime _0024JOA;

	public int WishJewelryItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024IOA;
		}
		[CompilerGenerated]
		set
		{
			_0024IOA = value;
		}
	}

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024jOA;
		}
		[CompilerGenerated]
		set
		{
			_0024jOA = value;
		}
	}

	public DateTime SelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JOA;
		}
		[CompilerGenerated]
		set
		{
			_0024JOA = value;
		}
	}
}
