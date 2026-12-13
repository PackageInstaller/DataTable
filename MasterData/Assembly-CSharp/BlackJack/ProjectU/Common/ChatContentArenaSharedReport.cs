using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentArenaSharedReport : ChatInfo
{
	[CompilerGenerated]
	private string _0024tdA;

	[CompilerGenerated]
	private ulong _0024TdA;

	[CompilerGenerated]
	private BattleRecordType _0024udA;

	public string TargetName
	{
		[CompilerGenerated]
		get
		{
			return _0024tdA;
		}
		[CompilerGenerated]
		set
		{
			_0024tdA = value;
		}
	}

	public ulong ReportInstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024TdA;
		}
		[CompilerGenerated]
		set
		{
			_0024TdA = value;
		}
	}

	public BattleRecordType RecordType
	{
		[CompilerGenerated]
		get
		{
			return _0024udA;
		}
		[CompilerGenerated]
		set
		{
			_0024udA = value;
		}
	}
}
