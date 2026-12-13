using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WishJewelryPoolInfo
{
	[CompilerGenerated]
	private int _0024cOA;

	[CompilerGenerated]
	private int _0024COA;

	[CompilerGenerated]
	private int _0024dOA;

	[CompilerGenerated]
	private int _0024DOA;

	[CompilerGenerated]
	private int _0024eOA;

	[CompilerGenerated]
	private int _0024EOA;

	[CompilerGenerated]
	private int _0024fOA;

	[CompilerGenerated]
	private List<int> _0024FOA;

	[CompilerGenerated]
	private List<int> _0024gOA;

	[CompilerGenerated]
	private List<WishJewelrySelectRecordInfo> _0024GOA;

	[CompilerGenerated]
	private DateTime _0024hOA;

	[CompilerGenerated]
	private bool _0024HOA;

	[CompilerGenerated]
	private ConfigDataWishJewelryPoolInfo _0024iOA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024cOA;
		}
		[CompilerGenerated]
		set
		{
			_0024cOA = value;
		}
	}

	public int SingleSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024COA;
		}
		[CompilerGenerated]
		set
		{
			_0024COA = value;
		}
	}

	public int FiveSelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024dOA;
		}
		[CompilerGenerated]
		set
		{
			_0024dOA = value;
		}
	}

	public int CurGuaranteedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024DOA;
		}
		[CompilerGenerated]
		set
		{
			_0024DOA = value;
		}
	}

	public int DoneGetTrackTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024eOA;
		}
		[CompilerGenerated]
		set
		{
			_0024eOA = value;
		}
	}

	public int CurTrackItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024EOA;
		}
		[CompilerGenerated]
		set
		{
			_0024EOA = value;
		}
	}

	public int CurTrackSSRTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024fOA;
		}
		[CompilerGenerated]
		set
		{
			_0024fOA = value;
		}
	}

	public List<int> SelectedCoreItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024FOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024FOA = value;
		}
	}

	public List<int> SelectedTrackItemIds
	{
		[CompilerGenerated]
		get
		{
			return _0024gOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024gOA = value;
		}
	}

	public List<WishJewelrySelectRecordInfo> SelectedRecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024GOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024GOA = value;
		}
	}

	public DateTime LastSelectedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024hOA;
		}
		[CompilerGenerated]
		set
		{
			_0024hOA = value;
		}
	}

	public bool IsClosed
	{
		[CompilerGenerated]
		get
		{
			return _0024HOA;
		}
		[CompilerGenerated]
		set
		{
			_0024HOA = value;
		}
	}

	public ConfigDataWishJewelryPoolInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024iOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024iOA = value;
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

	public bool _0024blb()
	{
		return CurGuaranteedTimes >= Config.GuaranteeTimes;
	}
}
