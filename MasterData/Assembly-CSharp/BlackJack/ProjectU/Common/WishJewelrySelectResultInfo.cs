using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WishJewelrySelectResultInfo
{
	[CompilerGenerated]
	private int _0024UpA;

	[CompilerGenerated]
	private int _0024vpA;

	[CompilerGenerated]
	private int _0024VpA;

	[CompilerGenerated]
	private bool _0024wpA;

	[CompilerGenerated]
	private int _0024WpA;

	[CompilerGenerated]
	private int _0024xpA;

	[CompilerGenerated]
	private int _0024XpA;

	[CompilerGenerated]
	private List<int> _0024ypA;

	[CompilerGenerated]
	private List<int> _0024YpA;

	[CompilerGenerated]
	private List<int> _0024zpA;

	[CompilerGenerated]
	private List<WishJewelrySelectRecordInfo> _0024ZpA;

	[CompilerGenerated]
	private DateTime _0024aPA;

	[CompilerGenerated]
	private bool _0024APA;

	[CompilerGenerated]
	private List<BagItem> _0024bPA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024UpA;
		}
		[CompilerGenerated]
		set
		{
			_0024UpA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024vpA;
		}
		[CompilerGenerated]
		set
		{
			_0024vpA = value;
		}
	}

	public int PoolId
	{
		[CompilerGenerated]
		get
		{
			return _0024VpA;
		}
		[CompilerGenerated]
		set
		{
			_0024VpA = value;
		}
	}

	public bool IsSingle
	{
		[CompilerGenerated]
		get
		{
			return _0024wpA;
		}
		[CompilerGenerated]
		set
		{
			_0024wpA = value;
		}
	}

	public int CurGuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024WpA;
		}
		[CompilerGenerated]
		set
		{
			_0024WpA = value;
		}
	}

	public int DoneGetTrackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024xpA;
		}
		[CompilerGenerated]
		set
		{
			_0024xpA = value;
		}
	}

	public int CurTrackSSRTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024XpA;
		}
		[CompilerGenerated]
		set
		{
			_0024XpA = value;
		}
	}

	public List<int> IncSelectedCoreItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ypA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ypA = value;
		}
	}

	public List<int> IncSelectedTrackItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YpA = value;
		}
	}

	public List<int> IncSelectedFillItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zpA = value;
		}
	}

	public List<WishJewelrySelectRecordInfo> IncSelectedRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ZpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZpA = value;
		}
	}

	public DateTime LastSelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024aPA;
		}
		[CompilerGenerated]
		set
		{
			_0024aPA = value;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024APA;
		}
		[CompilerGenerated]
		set
		{
			_0024APA = value;
		}
	}

	public List<BagItem> GetItems
	{
		[CompilerGenerated]
		get
		{
			return _0024bPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bPA = value;
		}
	}

	public WishJewelrySelectResultInfo(int _1, int _1, bool _1, int _1)
	{
		ActivityId = _1;
		PoolId = _1;
		IsSingle = _1;
		ErrCode = _1;
		IncSelectedCoreItemIds = new List<int>();
		IncSelectedTrackItemIds = new List<int>();
		IncSelectedFillItemIds = new List<int>();
		IncSelectedRecordInfos = new List<WishJewelrySelectRecordInfo>();
		GetItems = new List<BagItem>();
	}
}
