using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PersistentMsgGDTribulationEntryEndNtf : PersistentMsgBase
{
	[CompilerGenerated]
	private int _0024hNA;

	[CompilerGenerated]
	private int _0024HNA;

	[CompilerGenerated]
	private int _0024iNA;

	[CompilerGenerated]
	private DateTime _0024INA;

	[CompilerGenerated]
	private DateTime _0024jNA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024hNA;
		}
		[CompilerGenerated]
		set
		{
			_0024hNA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024HNA;
		}
		[CompilerGenerated]
		set
		{
			_0024HNA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024iNA;
		}
		[CompilerGenerated]
		set
		{
			_0024iNA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024INA;
		}
		[CompilerGenerated]
		set
		{
			_0024INA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jNA;
		}
		[CompilerGenerated]
		set
		{
			_0024jNA = value;
		}
	}

	public PersistentMsgGDTribulationEntryEndNtf()
	{
		m_type = PersistentMsgType.GDTribulationEntryEnd;
	}
}
