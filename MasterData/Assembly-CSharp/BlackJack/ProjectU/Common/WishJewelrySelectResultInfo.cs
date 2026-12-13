using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WishJewelrySelectResultInfo
{
	[CompilerGenerated]
	private int _0024kOA;

	[CompilerGenerated]
	private int _0024KOA;

	[CompilerGenerated]
	private int _0024lOA;

	[CompilerGenerated]
	private bool _0024LOA;

	[CompilerGenerated]
	private int _0024mOA;

	[CompilerGenerated]
	private int _0024MOA;

	[CompilerGenerated]
	private int _0024nOA;

	[CompilerGenerated]
	private List<int> _0024NOA;

	[CompilerGenerated]
	private List<int> _0024oOA;

	[CompilerGenerated]
	private List<int> _0024OOA;

	[CompilerGenerated]
	private List<WishJewelrySelectRecordInfo> _0024pOA;

	[CompilerGenerated]
	private DateTime _0024POA;

	[CompilerGenerated]
	private bool _0024qOA;

	[CompilerGenerated]
	private List<BagItem> _0024QOA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024kOA;
		}
		[CompilerGenerated]
		set
		{
			_0024kOA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024KOA;
		}
		[CompilerGenerated]
		set
		{
			_0024KOA = value;
		}
	}

	public int PoolId
	{
		[CompilerGenerated]
		get
		{
			return _0024lOA;
		}
		[CompilerGenerated]
		set
		{
			_0024lOA = value;
		}
	}

	public bool IsSingle
	{
		[CompilerGenerated]
		get
		{
			return _0024LOA;
		}
		[CompilerGenerated]
		set
		{
			_0024LOA = value;
		}
	}

	public int CurGuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024mOA;
		}
		[CompilerGenerated]
		set
		{
			_0024mOA = value;
		}
	}

	public int DoneGetTrackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024MOA;
		}
		[CompilerGenerated]
		set
		{
			_0024MOA = value;
		}
	}

	public int CurTrackSSRTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024nOA;
		}
		[CompilerGenerated]
		set
		{
			_0024nOA = value;
		}
	}

	public List<int> IncSelectedCoreItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024NOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024NOA = value;
		}
	}

	public List<int> IncSelectedTrackItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024oOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024oOA = value;
		}
	}

	public List<int> IncSelectedFillItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024OOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OOA = value;
		}
	}

	public List<WishJewelrySelectRecordInfo> IncSelectedRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024pOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024pOA = value;
		}
	}

	public DateTime LastSelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024POA;
		}
		[CompilerGenerated]
		set
		{
			_0024POA = value;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024qOA;
		}
		[CompilerGenerated]
		set
		{
			_0024qOA = value;
		}
	}

	public List<BagItem> GetItems
	{
		[CompilerGenerated]
		get
		{
			return _0024QOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024QOA = value;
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
