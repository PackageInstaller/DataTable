using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WishJewelrySelectResultInfo
{
	[CompilerGenerated]
	private int _0024NPA;

	[CompilerGenerated]
	private int _0024oPA;

	[CompilerGenerated]
	private int _0024OPA;

	[CompilerGenerated]
	private bool _0024pPA;

	[CompilerGenerated]
	private int _0024PPA;

	[CompilerGenerated]
	private int _0024qPA;

	[CompilerGenerated]
	private int _0024QPA;

	[CompilerGenerated]
	private List<int> _0024rPA;

	[CompilerGenerated]
	private List<int> _0024RPA;

	[CompilerGenerated]
	private List<int> _0024sPA;

	[CompilerGenerated]
	private List<WishJewelrySelectRecordInfo> _0024SPA;

	[CompilerGenerated]
	private DateTime _0024tPA;

	[CompilerGenerated]
	private bool _0024TPA;

	[CompilerGenerated]
	private List<BagItem> _0024uPA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024NPA;
		}
		[CompilerGenerated]
		set
		{
			_0024NPA = value;
		}
	}

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024oPA;
		}
		[CompilerGenerated]
		set
		{
			_0024oPA = value;
		}
	}

	public int PoolId
	{
		[CompilerGenerated]
		get
		{
			return _0024OPA;
		}
		[CompilerGenerated]
		set
		{
			_0024OPA = value;
		}
	}

	public bool IsSingle
	{
		[CompilerGenerated]
		get
		{
			return _0024pPA;
		}
		[CompilerGenerated]
		set
		{
			_0024pPA = value;
		}
	}

	public int CurGuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024PPA;
		}
		[CompilerGenerated]
		set
		{
			_0024PPA = value;
		}
	}

	public int DoneGetTrackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024qPA;
		}
		[CompilerGenerated]
		set
		{
			_0024qPA = value;
		}
	}

	public int CurTrackSSRTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024QPA;
		}
		[CompilerGenerated]
		set
		{
			_0024QPA = value;
		}
	}

	public List<int> IncSelectedCoreItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024rPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rPA = value;
		}
	}

	public List<int> IncSelectedTrackItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024RPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RPA = value;
		}
	}

	public List<int> IncSelectedFillItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024sPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024sPA = value;
		}
	}

	public List<WishJewelrySelectRecordInfo> IncSelectedRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024SPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024SPA = value;
		}
	}

	public DateTime LastSelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tPA;
		}
		[CompilerGenerated]
		set
		{
			_0024tPA = value;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024TPA;
		}
		[CompilerGenerated]
		set
		{
			_0024TPA = value;
		}
	}

	public List<BagItem> GetItems
	{
		[CompilerGenerated]
		get
		{
			return _0024uPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uPA = value;
		}
	}

	public WishJewelrySelectResultInfo(int p1, int p2, bool p3, int p4)
	{
		ActivityId = p1;
		PoolId = p2;
		IsSingle = p3;
		ErrCode = p4;
		IncSelectedCoreItemIds = new List<int>();
		IncSelectedTrackItemIds = new List<int>();
		IncSelectedFillItemIds = new List<int>();
		IncSelectedRecordInfos = new List<WishJewelrySelectRecordInfo>();
		GetItems = new List<BagItem>();
	}
}
