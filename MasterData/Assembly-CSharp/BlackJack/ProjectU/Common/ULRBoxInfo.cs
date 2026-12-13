using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ULRBoxInfo
{
	[CompilerGenerated]
	private DateTime _0024WTA;

	[CompilerGenerated]
	private bool _0024xTA;

	[CompilerGenerated]
	private ConfigDataULRBoxInfo _0024XTA;

	public int BoxId => BoxConf.ID;

	public DateTime UnlockDate
	{
		[CompilerGenerated]
		get
		{
			return _0024WTA;
		}
		[CompilerGenerated]
		set
		{
			_0024WTA = value;
		}
	}

	public bool ULRVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024xTA;
		}
		[CompilerGenerated]
		set
		{
			_0024xTA = value;
		}
	}

	public ConfigDataULRBoxInfo BoxConf
	{
		[CompilerGenerated]
		get
		{
			return _0024XTA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XTA = value;
		}
	}

	public ULRBoxInfo(int _1, DateTime _1, bool _1 = false)
	{
		BoxConf = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(_1);
		UnlockDate = _1;
		ULRVersion = _1;
	}

	public int _0024PMb()
	{
		return BoxConf.GetRelatedUnrealSeaSetting();
	}

	public int _0024qMb()
	{
		int num = _0024PMb();
		if (num <= 0)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(num)?.ActivityID ?? 0;
	}

	public ConfigDataULRBoxOtherInfo _0024QMb()
	{
		if (BoxConf.OtherIds.Count != 2)
		{
			return null;
		}
		int num = BoxConf.OtherIds.get_Item(ULRVersion ? 1 : 0);
		return ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(num);
	}
}
