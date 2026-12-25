using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SectionTeamMember : ISectionTeamMember, ITeamMember
{
	[CompilerGenerated]
	private TeamSummary _0024ATA;

	[CompilerGenerated]
	private bool _0024bTA;

	[CompilerGenerated]
	private int _0024BTA;

	public TeamSummary Summary
	{
		[CompilerGenerated]
		get
		{
			return _0024ATA;
		}
		[CompilerGenerated]
		set
		{
			_0024ATA = value;
		}
	}

	public bool IsReady
	{
		[CompilerGenerated]
		get
		{
			return _0024bTA;
		}
		[CompilerGenerated]
		set
		{
			_0024bTA = value;
		}
	}

	public string UserId => Summary.Sumamry.UserId;

	public int Position
	{
		[CompilerGenerated]
		get
		{
			return _0024BTA;
		}
		[CompilerGenerated]
		set
		{
			_0024BTA = value;
		}
	}

	public SectionTeamMember()
	{
		Position = -1;
	}
}
