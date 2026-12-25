using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class Survey
{
	[CompilerGenerated]
	private int _0024MtA;

	[CompilerGenerated]
	private SurveyStatus _0024ntA;

	[CompilerGenerated]
	private DateTime _0024NtA;

	[CompilerGenerated]
	private DateTime _0024otA;

	[CompilerGenerated]
	private int _0024OtA;

	[CompilerGenerated]
	private int _0024ptA;

	[CompilerGenerated]
	private bool _0024PtA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024MtA;
		}
		[CompilerGenerated]
		set
		{
			_0024MtA = value;
		}
	}

	public SurveyStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024ntA;
		}
		[CompilerGenerated]
		set
		{
			_0024ntA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NtA;
		}
		[CompilerGenerated]
		set
		{
			_0024NtA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024otA;
		}
		[CompilerGenerated]
		set
		{
			_0024otA = value;
		}
	}

	public int StartLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024OtA;
		}
		[CompilerGenerated]
		set
		{
			_0024OtA = value;
		}
	}

	public int EndLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ptA;
		}
		[CompilerGenerated]
		set
		{
			_0024ptA = value;
		}
	}

	public bool IsHide
	{
		[CompilerGenerated]
		get
		{
			return _0024PtA;
		}
		[CompilerGenerated]
		set
		{
			_0024PtA = value;
		}
	}

	public Survey()
	{
		Status = SurveyStatus.Locked;
	}

	public override string ToString()
	{
		return $"Id:{Id} Status:{Status} StartTime:{StartTime} EndTime:{EndTime} StartLevel:{StartLevel} EndLevel:{EndLevel} IsHide:{IsHide}";
	}
}
