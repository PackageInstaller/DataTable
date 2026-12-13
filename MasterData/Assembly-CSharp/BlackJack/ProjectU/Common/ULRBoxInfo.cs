using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ULRBoxInfo
{
	[CompilerGenerated]
	private DateTime _0024NVA;

	[CompilerGenerated]
	private bool _0024oVA;

	[CompilerGenerated]
	private ConfigDataULRBoxInfo _0024OVA;

	public int BoxId => BoxConf.ID;

	public DateTime UnlockDate
	{
		[CompilerGenerated]
		get
		{
			return _0024NVA;
		}
		[CompilerGenerated]
		set
		{
			_0024NVA = value;
		}
	}

	public bool ULRVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024oVA;
		}
		[CompilerGenerated]
		set
		{
			_0024oVA = value;
		}
	}

	public ConfigDataULRBoxInfo BoxConf
	{
		[CompilerGenerated]
		get
		{
			return _0024OVA;
		}
		[CompilerGenerated]
		private set
		{
			_0024OVA = value;
		}
	}

	public ULRBoxInfo(int _1, DateTime _1, bool _1 = false)
	{
		BoxConf = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(_1);
		UnlockDate = _1;
		ULRVersion = _1;
	}

	public int _0024tMb()
	{
		return BoxConf.GetRelatedUnrealSeaSetting();
	}

	public int _0024TMb()
	{
		int num = _0024tMb();
		if (num <= 0)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(num)?.ActivityID ?? 0;
	}

	public ConfigDataULRBoxOtherInfo _0024uMb()
	{
		if (BoxConf.OtherIds.Count != 2)
		{
			return null;
		}
		int num = BoxConf.OtherIds.get_Item(ULRVersion ? 1 : 0);
		return ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(num);
	}
}
