using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenCardPoolInfo
{
	[CompilerGenerated]
	private int _0024RRA;

	[CompilerGenerated]
	private bool _0024sRA;

	[CompilerGenerated]
	private DateTime _0024SRA;

	[CompilerGenerated]
	private ConfigDataSouShenSelectCardPoolInfo _0024tRA;

	public int Id => Conf.ID;

	public int SelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024RRA;
		}
		[CompilerGenerated]
		set
		{
			_0024RRA = value;
		}
	}

	public bool IsRareSelected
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

	public DateTime LastSelectTime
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

	public ConfigDataSouShenSelectCardPoolInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024tRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tRA = value;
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
