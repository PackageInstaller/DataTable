using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentArenaSharedReport : ChatInfo
{
	[CompilerGenerated]
	private string _0024qdA;

	[CompilerGenerated]
	private ulong _0024QdA;

	[CompilerGenerated]
	private BattleRecordType _0024rdA;

	public string TargetName
	{
		[CompilerGenerated]
		get
		{
			return _0024qdA;
		}
		[CompilerGenerated]
		set
		{
			_0024qdA = value;
		}
	}

	public ulong ReportInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024QdA;
		}
		[CompilerGenerated]
		set
		{
			_0024QdA = value;
		}
	}

	public BattleRecordType RecordType
	{
		[CompilerGenerated]
		get
		{
			return _0024rdA;
		}
		[CompilerGenerated]
		set
		{
			_0024rdA = value;
		}
	}
}
