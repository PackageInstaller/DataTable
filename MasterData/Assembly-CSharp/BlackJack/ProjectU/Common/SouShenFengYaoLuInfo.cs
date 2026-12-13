using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenFengYaoLuInfo
{
	[CompilerGenerated]
	private bool _0024sRA;

	[CompilerGenerated]
	private bool _0024SRA;

	[CompilerGenerated]
	private bool _0024tRA;

	[CompilerGenerated]
	private bool _0024TRA;

	[CompilerGenerated]
	private bool _0024uRA;

	[CompilerGenerated]
	private ConfigDataSouShenFengYaoLuInfo _0024URA;

	public int ID => FengYaoLuConf.ID;

	public bool UnlockInGallery
	{
		[CompilerGenerated]
		get
		{
			return _0024sRA;
		}
		[CompilerGenerated]
		set
		{
			_0024sRA = value;
		}
	}

	public bool UnlockHeadImg
	{
		[CompilerGenerated]
		get
		{
			return _0024SRA;
		}
		[CompilerGenerated]
		set
		{
			_0024SRA = value;
		}
	}

	public bool UnlockName
	{
		[CompilerGenerated]
		get
		{
			return _0024tRA;
		}
		[CompilerGenerated]
		set
		{
			_0024tRA = value;
		}
	}

	public bool UnlockAppearPlace
	{
		[CompilerGenerated]
		get
		{
			return _0024TRA;
		}
		[CompilerGenerated]
		set
		{
			_0024TRA = value;
		}
	}

	public bool UnlockAppearTime
	{
		[CompilerGenerated]
		get
		{
			return _0024uRA;
		}
		[CompilerGenerated]
		set
		{
			_0024uRA = value;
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
			return _0024URA;
		}
		[CompilerGenerated]
		set
		{
			_0024URA = value;
		}
	}

	public SouShenFengYaoLuInfo(ConfigDataSouShenFengYaoLuInfo _1)
	{
		FengYaoLuConf = _1;
	}
}
