using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SectionTeamMember : ISectionTeamMember, ITeamMember
{
	[CompilerGenerated]
	private TeamSummary _0024HtA;

	[CompilerGenerated]
	private bool _0024itA;

	[CompilerGenerated]
	private int _0024ItA;

	public TeamSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024HtA;
		}
		[CompilerGenerated]
		set
		{
			_0024HtA = value;
		}
	}

	public bool IsReady
	{
		[CompilerGenerated]
		get
		{
			return _0024itA;
		}
		[CompilerGenerated]
		set
		{
			_0024itA = value;
		}
	}

	public string UserId => Summary.Sumamry.UserId;

	public int Position
	{
		[CompilerGenerated]
		get
		{
			return _0024ItA;
		}
		[CompilerGenerated]
		set
		{
			_0024ItA = value;
		}
	}

	public SectionTeamMember()
	{
		Position = -1;
	}
}
