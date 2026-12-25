using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WishJewelryPoolInfo
{
	[CompilerGenerated]
	private int _0024FPA;

	[CompilerGenerated]
	private int _0024gPA;

	[CompilerGenerated]
	private int _0024GPA;

	[CompilerGenerated]
	private int _0024hPA;

	[CompilerGenerated]
	private int _0024HPA;

	[CompilerGenerated]
	private int _0024iPA;

	[CompilerGenerated]
	private int _0024IPA;

	[CompilerGenerated]
	private List<int> _0024jPA;

	[CompilerGenerated]
	private List<int> _0024JPA;

	[CompilerGenerated]
	private List<WishJewelrySelectRecordInfo> _0024kPA;

	[CompilerGenerated]
	private DateTime _0024KPA;

	[CompilerGenerated]
	private bool _0024lPA;

	[CompilerGenerated]
	private ConfigDataWishJewelryPoolInfo _0024LPA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024FPA;
		}
		[CompilerGenerated]
		set
		{
			_0024FPA = value;
		}
	}

	public int SingleSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024gPA;
		}
		[CompilerGenerated]
		set
		{
			_0024gPA = value;
		}
	}

	public int FiveSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024GPA;
		}
		[CompilerGenerated]
		set
		{
			_0024GPA = value;
		}
	}

	public int CurGuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024hPA;
		}
		[CompilerGenerated]
		set
		{
			_0024hPA = value;
		}
	}

	public int DoneGetTrackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024HPA;
		}
		[CompilerGenerated]
		set
		{
			_0024HPA = value;
		}
	}

	public int CurTrackItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024iPA;
		}
		[CompilerGenerated]
		set
		{
			_0024iPA = value;
		}
	}

	public int CurTrackSSRTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024IPA;
		}
		[CompilerGenerated]
		set
		{
			_0024IPA = value;
		}
	}

	public List<int> SelectedCoreItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024jPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024jPA = value;
		}
	}

	public List<int> SelectedTrackItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024JPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024JPA = value;
		}
	}

	public List<WishJewelrySelectRecordInfo> SelectedRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024kPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024kPA = value;
		}
	}

	public DateTime LastSelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KPA;
		}
		[CompilerGenerated]
		set
		{
			_0024KPA = value;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024lPA;
		}
		[CompilerGenerated]
		set
		{
			_0024lPA = value;
		}
	}

	public ConfigDataWishJewelryPoolInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024LPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024LPA = value;
		}
	}

	public WishJewelryPoolInfo(int p1)
	{
		Id = p1;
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
		Config = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(p1);
	}

	public bool _0024KLb()
	{
		return CurGuaranteedTimes >= Config.GuaranteeTimes;
	}
}
