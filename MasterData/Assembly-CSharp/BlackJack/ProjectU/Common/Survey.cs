using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class Survey
{
	[CompilerGenerated]
	private int _0024TSA;

	[CompilerGenerated]
	private SurveyStatus _0024uSA;

	[CompilerGenerated]
	private DateTime _0024USA;

	[CompilerGenerated]
	private DateTime _0024vSA;

	[CompilerGenerated]
	private int _0024VSA;

	[CompilerGenerated]
	private int _0024wSA;

	[CompilerGenerated]
	private bool _0024WSA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024TSA;
		}
		[CompilerGenerated]
		set
		{
			_0024TSA = value;
		}
	}

	public SurveyStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024uSA;
		}
		[CompilerGenerated]
		set
		{
			_0024uSA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024USA;
		}
		[CompilerGenerated]
		set
		{
			_0024USA = value;
		}
	}

	public DateTime EndTime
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

	public int StartLevel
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

	public int EndLevel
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

	public bool IsHide
	{
		[CompilerGenerated]
		get
		{
			return _0024WSA;
		}
		[CompilerGenerated]
		set
		{
			_0024WSA = value;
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
