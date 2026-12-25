using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentArenaSharedReport : ChatInfo
{
	[CompilerGenerated]
	private string _0024lDA;

	[CompilerGenerated]
	private ulong _0024LDA;

	[CompilerGenerated]
	private BattleRecordType _0024mDA;

	public string TargetName
	{
		[CompilerGenerated]
		get
		{
			return _0024lDA;
		}
		[CompilerGenerated]
		set
		{
			_0024lDA = value;
		}
	}

	public ulong ReportInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024LDA;
		}
		[CompilerGenerated]
		set
		{
			_0024LDA = value;
		}
	}

	public BattleRecordType RecordType
	{
		[CompilerGenerated]
		get
		{
			return _0024mDA;
		}
		[CompilerGenerated]
		set
		{
			_0024mDA = value;
		}
	}
}
