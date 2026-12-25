using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TeamSimpleInfo
{
	[CompilerGenerated]
	private int _0024TtA;

	[CompilerGenerated]
	private GameFunctionType _0024utA;

	[CompilerGenerated]
	private int _0024UtA;

	[CompilerGenerated]
	private TeamAuthority _0024vtA;

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024TtA;
		}
		[CompilerGenerated]
		set
		{
			_0024TtA = value;
		}
	}

	public GameFunctionType GameFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024utA;
		}
		[CompilerGenerated]
		set
		{
			_0024utA = value;
		}
	}

	public int SectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024UtA;
		}
		[CompilerGenerated]
		set
		{
			_0024UtA = value;
		}
	}

	public TeamAuthority Authority
	{
		[CompilerGenerated]
		get
		{
			return _0024vtA;
		}
		[CompilerGenerated]
		set
		{
			_0024vtA = value;
		}
	}
}
