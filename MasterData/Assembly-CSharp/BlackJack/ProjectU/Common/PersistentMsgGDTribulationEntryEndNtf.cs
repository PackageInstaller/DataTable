using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgGDTribulationEntryEndNtf : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024WMA;

	[CompilerGenerated]
	private int _0024xMA;

	[CompilerGenerated]
	private int _0024XMA;

	[CompilerGenerated]
	private DateTime _0024yMA;

	[CompilerGenerated]
	private DateTime _0024YMA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024WMA;
		}
		[CompilerGenerated]
		set
		{
			_0024WMA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024xMA;
		}
		[CompilerGenerated]
		set
		{
			_0024xMA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024XMA;
		}
		[CompilerGenerated]
		set
		{
			_0024XMA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024yMA;
		}
		[CompilerGenerated]
		set
		{
			_0024yMA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024YMA;
		}
		[CompilerGenerated]
		set
		{
			_0024YMA = value;
		}
	}

	public PersistentMsgGDTribulationEntryEndNtf()
	{
		m_type = PersistentMsgType.GDTribulationEntryEnd;
	}
}
