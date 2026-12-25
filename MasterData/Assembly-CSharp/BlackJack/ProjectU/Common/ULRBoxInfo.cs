using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ULRBoxInfo
{
	[CompilerGenerated]
	private DateTime _0024jwA;

	[CompilerGenerated]
	private bool _0024JwA;

	[CompilerGenerated]
	private ConfigDataULRBoxInfo _0024kwA;

	public int BoxId => BoxConf.ID;

	public DateTime UnlockDate
	{
		[CompilerGenerated]
		get
		{
			return _0024jwA;
		}
		[CompilerGenerated]
		set
		{
			_0024jwA = value;
		}
	}

	public bool ULRVersion
	{
		[CompilerGenerated]
		get
		{
			return _0024JwA;
		}
		[CompilerGenerated]
		set
		{
			_0024JwA = value;
		}
	}

	public ConfigDataULRBoxInfo BoxConf
	{
		[CompilerGenerated]
		get
		{
			return _0024kwA;
		}
		[CompilerGenerated]
		private set
		{
			_0024kwA = value;
		}
	}

	public ULRBoxInfo(int p1, DateTime p2, bool p3 = false)
	{
		BoxConf = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p1);
		UnlockDate = p2;
		ULRVersion = p3;
	}

	public int _0024znb()
	{
		return BoxConf.GetRelatedUnrealSeaSetting();
	}

	public int _0024Znb()
	{
		int num = _0024znb();
		if (num <= 0)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(num)?.ActivityID ?? 0;
	}

	public ConfigDataULRBoxOtherInfo _0024aNb()
	{
		if (BoxConf.OtherIds.Count != 2)
		{
			return null;
		}
		int p = BoxConf.OtherIds.get_Item(ULRVersion ? 1 : 0);
		return ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(p);
	}
}
