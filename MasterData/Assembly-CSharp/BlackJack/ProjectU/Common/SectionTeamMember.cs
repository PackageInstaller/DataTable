using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SectionTeamMember : ISectionTeamMember, ITeamMember
{
	[CompilerGenerated]
	private TeamSummary _0024xsA;

	[CompilerGenerated]
	private bool _0024XsA;

	[CompilerGenerated]
	private int _0024ysA;

	public TeamSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024xsA;
		}
		[CompilerGenerated]
		set
		{
			_0024xsA = value;
		}
	}

	public bool IsReady
	{
		[CompilerGenerated]
		get
		{
			return _0024XsA;
		}
		[CompilerGenerated]
		set
		{
			_0024XsA = value;
		}
	}

	public string UserId => Summary.Sumamry.UserId;

	public int Position
	{
		[CompilerGenerated]
		get
		{
			return _0024ysA;
		}
		[CompilerGenerated]
		set
		{
			_0024ysA = value;
		}
	}

	public SectionTeamMember()
	{
		Position = -1;
	}
}
