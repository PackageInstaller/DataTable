using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TeamSimpleInfo
{
	[CompilerGenerated]
	private int _0024qsA;

	[CompilerGenerated]
	private GameFunctionType _0024QsA;

	[CompilerGenerated]
	private int _0024rsA;

	[CompilerGenerated]
	private TeamAuthority _0024RsA;

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024qsA;
		}
		[CompilerGenerated]
		set
		{
			_0024qsA = value;
		}
	}

	public GameFunctionType GameFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024QsA;
		}
		[CompilerGenerated]
		set
		{
			_0024QsA = value;
		}
	}

	public int SectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024rsA;
		}
		[CompilerGenerated]
		set
		{
			_0024rsA = value;
		}
	}

	public TeamAuthority Authority
	{
		[CompilerGenerated]
		get
		{
			return _0024RsA;
		}
		[CompilerGenerated]
		set
		{
			_0024RsA = value;
		}
	}
}
