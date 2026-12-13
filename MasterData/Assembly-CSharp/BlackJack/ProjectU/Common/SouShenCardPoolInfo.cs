using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenCardPoolInfo
{
	[CompilerGenerated]
	private int _0024cSA;

	[CompilerGenerated]
	private bool _0024CSA;

	[CompilerGenerated]
	private DateTime _0024dSA;

	[CompilerGenerated]
	private ConfigDataSouShenSelectCardPoolInfo _0024DSA;

	public int Id => Conf.ID;

	public int SelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024cSA;
		}
		[CompilerGenerated]
		set
		{
			_0024cSA = value;
		}
	}

	public bool IsRareSelected
	{
		[CompilerGenerated]
		get
		{
			return _0024CSA;
		}
		[CompilerGenerated]
		set
		{
			_0024CSA = value;
		}
	}

	public DateTime LastSelectTime
	{
		[CompilerGenerated]
		get
		{
			return _0024dSA;
		}
		[CompilerGenerated]
		set
		{
			_0024dSA = value;
		}
	}

	public ConfigDataSouShenSelectCardPoolInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024DSA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DSA = value;
		}
	}

	public SouShenCardPoolInfo(int _1)
	{
		Conf = ConfigDataLoader.Instance.GetConfigDataSouShenSelectCardPoolInfo(_1);
		SelectedTimes = 0;
		IsRareSelected = false;
		LastSelectTime = DateTime.MinValue;
	}
}
