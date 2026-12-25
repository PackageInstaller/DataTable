using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenCardPoolInfo
{
	[CompilerGenerated]
	private int _0024vSA;

	[CompilerGenerated]
	private bool _0024VSA;

	[CompilerGenerated]
	private DateTime _0024wSA;

	[CompilerGenerated]
	private ConfigDataSouShenSelectCardPoolInfo _0024WSA;

	public int Id => Conf.ID;

	public int SelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024vSA;
		}
		[CompilerGenerated]
		set
		{
			_0024vSA = value;
		}
	}

	public bool IsRareSelected
	{
		[CompilerGenerated]
		get
		{
			return _0024VSA;
		}
		[CompilerGenerated]
		set
		{
			_0024VSA = value;
		}
	}

	public DateTime LastSelectTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wSA;
		}
		[CompilerGenerated]
		set
		{
			_0024wSA = value;
		}
	}

	public ConfigDataSouShenSelectCardPoolInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024WSA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WSA = value;
		}
	}

	public SouShenCardPoolInfo(int p1)
	{
		Conf = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(p1);
		SelectedTimes = 0;
		IsRareSelected = false;
		LastSelectTime = DateTime.MinValue;
	}
}
