using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenFengYaoLuInfo
{
	[CompilerGenerated]
	private bool _0024lsA;

	[CompilerGenerated]
	private bool _0024LsA;

	[CompilerGenerated]
	private bool _0024msA;

	[CompilerGenerated]
	private bool _0024MsA;

	[CompilerGenerated]
	private bool _0024nsA;

	[CompilerGenerated]
	private ConfigDataSouShenFengYaoLuInfo _0024NsA;

	public int ID => FengYaoLuConf.ID;

	public bool UnlockInGallery
	{
		[CompilerGenerated]
		get
		{
			return _0024lsA;
		}
		[CompilerGenerated]
		set
		{
			_0024lsA = value;
		}
	}

	public bool UnlockHeadImg
	{
		[CompilerGenerated]
		get
		{
			return _0024LsA;
		}
		[CompilerGenerated]
		set
		{
			_0024LsA = value;
		}
	}

	public bool UnlockName
	{
		[CompilerGenerated]
		get
		{
			return _0024msA;
		}
		[CompilerGenerated]
		set
		{
			_0024msA = value;
		}
	}

	public bool UnlockAppearPlace
	{
		[CompilerGenerated]
		get
		{
			return _0024MsA;
		}
		[CompilerGenerated]
		set
		{
			_0024MsA = value;
		}
	}

	public bool UnlockAppearTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nsA;
		}
		[CompilerGenerated]
		set
		{
			_0024nsA = value;
		}
	}

	public bool UnlockAll
	{
		get
		{
			if (UnlockInGallery && UnlockHeadImg && UnlockName && UnlockAppearPlace)
			{
				return UnlockAppearTime;
			}
			return false;
		}
	}

	public bool UnlockNone
	{
		get
		{
			if (!UnlockHeadImg && !UnlockName && !UnlockAppearPlace)
			{
				return !UnlockAppearTime;
			}
			return false;
		}
	}

	public ConfigDataSouShenFengYaoLuInfo FengYaoLuConf
	{
		[CompilerGenerated]
		get
		{
			return _0024NsA;
		}
		[CompilerGenerated]
		set
		{
			_0024NsA = value;
		}
	}

	public SouShenFengYaoLuInfo(ConfigDataSouShenFengYaoLuInfo p1)
	{
		FengYaoLuConf = p1;
	}
}
