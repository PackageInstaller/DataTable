using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MirrorSkillCastContext
{
	[CompilerGenerated]
	private int _0024mI;

	[CompilerGenerated]
	private bool _0024MI;

	[CompilerGenerated]
	private bool _0024nI;

	[CompilerGenerated]
	private Grid2D _0024NI;

	[CompilerGenerated]
	private Grid2D _0024oI;

	[CompilerGenerated]
	private List<int> _0024OI;

	[CompilerGenerated]
	private List<int> _0024pI;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024mI;
		}
		[CompilerGenerated]
		set
		{
			_0024mI = value;
		}
	}

	public bool HasSelectGrid1
	{
		[CompilerGenerated]
		get
		{
			return _0024MI;
		}
		[CompilerGenerated]
		set
		{
			_0024MI = value;
		}
	}

	public bool HasSelectGrid2
	{
		[CompilerGenerated]
		get
		{
			return _0024nI;
		}
		[CompilerGenerated]
		set
		{
			_0024nI = value;
		}
	}

	public Grid2D SelectGridOffset1
	{
		[CompilerGenerated]
		get
		{
			return _0024NI;
		}
		[CompilerGenerated]
		set
		{
			_0024NI = value;
		}
	}

	public Grid2D SelectGridOffset2
	{
		[CompilerGenerated]
		get
		{
			return _0024oI;
		}
		[CompilerGenerated]
		set
		{
			_0024oI = value;
		}
	}

	public List<int> RelationActorIds
	{
		[CompilerGenerated]
		get
		{
			return _0024OI;
		}
		[CompilerGenerated]
		private set
		{
			_0024OI = value;
		}
	}

	public List<int> SkillParamList
	{
		[CompilerGenerated]
		get
		{
			return _0024pI;
		}
		[CompilerGenerated]
		set
		{
			_0024pI = value;
		}
	}

	public MirrorSkillCastContext()
	{
		RelationActorIds = new List<int>();
	}
}
