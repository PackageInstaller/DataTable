using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class Survey
{
	[CompilerGenerated]
	private int _0024jsA;

	[CompilerGenerated]
	private SurveyStatus _0024JsA;

	[CompilerGenerated]
	private DateTime _0024ksA;

	[CompilerGenerated]
	private DateTime _0024KsA;

	[CompilerGenerated]
	private int _0024lsA;

	[CompilerGenerated]
	private int _0024LsA;

	[CompilerGenerated]
	private bool _0024msA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024jsA;
		}
		[CompilerGenerated]
		set
		{
			_0024jsA = value;
		}
	}

	public SurveyStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024JsA;
		}
		[CompilerGenerated]
		set
		{
			_0024JsA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ksA;
		}
		[CompilerGenerated]
		set
		{
			_0024ksA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KsA;
		}
		[CompilerGenerated]
		set
		{
			_0024KsA = value;
		}
	}

	public int StartLevel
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

	public int EndLevel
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

	public bool IsHide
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

	public Survey()
	{
		Status = SurveyStatus.Locked;
	}

	public override string ToString()
	{
		return $"Id:{Id} Status:{Status} StartTime:{StartTime} EndTime:{EndTime} StartLevel:{StartLevel} EndLevel:{EndLevel} IsHide:{IsHide}";
	}
}
