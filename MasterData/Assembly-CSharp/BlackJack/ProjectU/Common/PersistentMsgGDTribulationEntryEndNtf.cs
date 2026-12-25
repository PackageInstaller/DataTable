using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgGDTribulationEntryEndNtf : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024aoA;

	[CompilerGenerated]
	private int _0024AoA;

	[CompilerGenerated]
	private int _0024boA;

	[CompilerGenerated]
	private DateTime _0024BoA;

	[CompilerGenerated]
	private DateTime _0024coA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024aoA;
		}
		[CompilerGenerated]
		set
		{
			_0024aoA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024AoA;
		}
		[CompilerGenerated]
		set
		{
			_0024AoA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024boA;
		}
		[CompilerGenerated]
		set
		{
			_0024boA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024BoA;
		}
		[CompilerGenerated]
		set
		{
			_0024BoA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024coA;
		}
		[CompilerGenerated]
		set
		{
			_0024coA = value;
		}
	}

	public PersistentMsgGDTribulationEntryEndNtf()
	{
		m_type = PersistentMsgType.GDTribulationEntryEnd;
	}
}
