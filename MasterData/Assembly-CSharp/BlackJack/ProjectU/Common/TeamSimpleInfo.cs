using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class TeamSimpleInfo
{
	[CompilerGenerated]
	private int _0024AtA;

	[CompilerGenerated]
	private GameFunctionType _0024btA;

	[CompilerGenerated]
	private int _0024BtA;

	[CompilerGenerated]
	private TeamAuthority _0024ctA;

	public int TeamId
	{
		[CompilerGenerated]
		get
		{
			return _0024AtA;
		}
		[CompilerGenerated]
		set
		{
			_0024AtA = value;
		}
	}

	public GameFunctionType GameFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024btA;
		}
		[CompilerGenerated]
		set
		{
			_0024btA = value;
		}
	}

	public int SectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024BtA;
		}
		[CompilerGenerated]
		set
		{
			_0024BtA = value;
		}
	}

	public TeamAuthority Authority
	{
		[CompilerGenerated]
		get
		{
			return _0024ctA;
		}
		[CompilerGenerated]
		set
		{
			_0024ctA = value;
		}
	}
}
