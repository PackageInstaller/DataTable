using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenFengYaoLuInfo
{
	[CompilerGenerated]
	private bool _0024HrA;

	[CompilerGenerated]
	private bool _0024irA;

	[CompilerGenerated]
	private bool _0024IrA;

	[CompilerGenerated]
	private bool _0024jrA;

	[CompilerGenerated]
	private bool _0024JrA;

	[CompilerGenerated]
	private ConfigDataSouShenFengYaoLuInfo _0024krA;

	public int ID => FengYaoLuConf.ID;

	public bool UnlockInGallery
	{
		[CompilerGenerated]
		get
		{
			return _0024HrA;
		}
		[CompilerGenerated]
		set
		{
			_0024HrA = value;
		}
	}

	public bool UnlockHeadImg
	{
		[CompilerGenerated]
		get
		{
			return _0024irA;
		}
		[CompilerGenerated]
		set
		{
			_0024irA = value;
		}
	}

	public bool UnlockName
	{
		[CompilerGenerated]
		get
		{
			return _0024IrA;
		}
		[CompilerGenerated]
		set
		{
			_0024IrA = value;
		}
	}

	public bool UnlockAppearPlace
	{
		[CompilerGenerated]
		get
		{
			return _0024jrA;
		}
		[CompilerGenerated]
		set
		{
			_0024jrA = value;
		}
	}

	public bool UnlockAppearTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JrA;
		}
		[CompilerGenerated]
		set
		{
			_0024JrA = value;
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
			return _0024krA;
		}
		[CompilerGenerated]
		set
		{
			_0024krA = value;
		}
	}

	public SouShenFengYaoLuInfo(ConfigDataSouShenFengYaoLuInfo _1)
	{
		FengYaoLuConf = _1;
	}
}
