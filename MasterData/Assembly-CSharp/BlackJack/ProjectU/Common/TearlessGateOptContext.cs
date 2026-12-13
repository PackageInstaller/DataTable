using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateOptContext
{
	[CompilerGenerated]
	private Grid2D _0024uSA;

	[CompilerGenerated]
	private int _0024USA;

	[CompilerGenerated]
	private int _0024vSA;

	[CompilerGenerated]
	private Grid2D _0024VSA;

	[CompilerGenerated]
	private int _0024wSA;

	[CompilerGenerated]
	private int _0024WSA;

	public List<TearlessGateBattleGridInfo> Targets = new List<TearlessGateBattleGridInfo>();

	public Grid2D SelectGrid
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

	public int UseItemId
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

	public int UseFaBaoId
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

	public Grid2D CurrDamageTarget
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

	public int CurrDamageId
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

	public int MonsterDeadCount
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
}
