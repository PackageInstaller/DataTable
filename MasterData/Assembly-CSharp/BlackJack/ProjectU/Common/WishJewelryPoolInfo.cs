using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WishJewelryPoolInfo
{
	[CompilerGenerated]
	private int _0024MpA;

	[CompilerGenerated]
	private int _0024npA;

	[CompilerGenerated]
	private int _0024NpA;

	[CompilerGenerated]
	private int _0024opA;

	[CompilerGenerated]
	private int _0024OpA;

	[CompilerGenerated]
	private int _0024ppA;

	[CompilerGenerated]
	private int _0024PpA;

	[CompilerGenerated]
	private List<int> _0024qpA;

	[CompilerGenerated]
	private List<int> _0024QpA;

	[CompilerGenerated]
	private List<WishJewelrySelectRecordInfo> _0024rpA;

	[CompilerGenerated]
	private DateTime _0024RpA;

	[CompilerGenerated]
	private bool _0024spA;

	[CompilerGenerated]
	private ConfigDataWishJewelryPoolInfo _0024SpA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024MpA;
		}
		[CompilerGenerated]
		set
		{
			_0024MpA = value;
		}
	}

	public int SingleSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024npA;
		}
		[CompilerGenerated]
		set
		{
			_0024npA = value;
		}
	}

	public int FiveSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024NpA;
		}
		[CompilerGenerated]
		set
		{
			_0024NpA = value;
		}
	}

	public int CurGuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024opA;
		}
		[CompilerGenerated]
		set
		{
			_0024opA = value;
		}
	}

	public int DoneGetTrackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024OpA;
		}
		[CompilerGenerated]
		set
		{
			_0024OpA = value;
		}
	}

	public int CurTrackItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024ppA;
		}
		[CompilerGenerated]
		set
		{
			_0024ppA = value;
		}
	}

	public int CurTrackSSRTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024PpA;
		}
		[CompilerGenerated]
		set
		{
			_0024PpA = value;
		}
	}

	public List<int> SelectedCoreItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024qpA = value;
		}
	}

	public List<int> SelectedTrackItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024QpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024QpA = value;
		}
	}

	public List<WishJewelrySelectRecordInfo> SelectedRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024rpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rpA = value;
		}
	}

	public DateTime LastSelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024RpA;
		}
		[CompilerGenerated]
		set
		{
			_0024RpA = value;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024spA;
		}
		[CompilerGenerated]
		set
		{
			_0024spA = value;
		}
	}

	public ConfigDataWishJewelryPoolInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024SpA;
		}
		[CompilerGenerated]
		private set
		{
			_0024SpA = value;
		}
	}

	public WishJewelryPoolInfo(int _1)
	{
		Id = _1;
		SingleSelectedTimes = 0;
		FiveSelectedTimes = 0;
		CurGuaranteedTimes = 0;
		DoneGetTrackTimes = 0;
		CurTrackItemId = 0;
		CurTrackSSRTimes = 0;
		SelectedCoreItemIds = new List<int>();
		SelectedTrackItemIds = new List<int>();
		SelectedRecordInfos = new List<WishJewelrySelectRecordInfo>();
		LastSelectedTime = DateTime.MinValue;
		IsClosed = false;
		Config = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(_1);
	}

	public bool _0024Elb()
	{
		return CurGuaranteedTimes >= Config.GuaranteeTimes;
	}
}
