using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiBattleSettlementMatchInfo : IMessage<ProTaiWuXiShuaiBattleSettlementMatchInfo>, IMessage, IEquatable<ProTaiWuXiShuaiBattleSettlementMatchInfo>, IDeepCloneable<ProTaiWuXiShuaiBattleSettlementMatchInfo>
{
	private static readonly MessageParser<ProTaiWuXiShuaiBattleSettlementMatchInfo> _parser = new MessageParser<ProTaiWuXiShuaiBattleSettlementMatchInfo>(() => new ProTaiWuXiShuaiBattleSettlementMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int MatchIndexFieldNumber = 1;

	private int MatchIndex_;

	public const int SelfCricketUidFieldNumber = 2;

	private long SelfCricketUid_;

	public const int EnemyCricketIndexFieldNumber = 3;

	private int EnemyCricketIndex_;

	public const int IsSelfWinFieldNumber = 4;

	private bool IsSelfWin_;

	public const int EndReasonFieldNumber = 5;

	private int EndReason_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiBattleSettlementMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MatchIndex
	{
		get
		{
			return MatchIndex_;
		}
		set
		{
			MatchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SelfCricketUid
	{
		get
		{
			return SelfCricketUid_;
		}
		set
		{
			SelfCricketUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnemyCricketIndex
	{
		get
		{
			return EnemyCricketIndex_;
		}
		set
		{
			EnemyCricketIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsSelfWin
	{
		get
		{
			return IsSelfWin_;
		}
		set
		{
			IsSelfWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndReason
	{
		get
		{
			return EndReason_;
		}
		set
		{
			EndReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementMatchInfo(ProTaiWuXiShuaiBattleSettlementMatchInfo p1)
		: this()
	{
		MatchIndex_ = p1.MatchIndex_;
		SelfCricketUid_ = p1.SelfCricketUid_;
		EnemyCricketIndex_ = p1.EnemyCricketIndex_;
		IsSelfWin_ = p1.IsSelfWin_;
		EndReason_ = p1.EndReason_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementMatchInfo Clone()
	{
		return new ProTaiWuXiShuaiBattleSettlementMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiBattleSettlementMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiBattleSettlementMatchInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MatchIndex != p1.MatchIndex)
		{
			return false;
		}
		if (SelfCricketUid != p1.SelfCricketUid)
		{
			return false;
		}
		if (EnemyCricketIndex != p1.EnemyCricketIndex)
		{
			return false;
		}
		if (IsSelfWin != p1.IsSelfWin)
		{
			return false;
		}
		if (EndReason != p1.EndReason)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MatchIndex != 0)
		{
			num ^= MatchIndex.GetHashCode();
		}
		if (SelfCricketUid != 0L)
		{
			num ^= SelfCricketUid.GetHashCode();
		}
		if (EnemyCricketIndex != 0)
		{
			num ^= EnemyCricketIndex.GetHashCode();
		}
		if (IsSelfWin)
		{
			num ^= IsSelfWin.GetHashCode();
		}
		if (EndReason != 0)
		{
			num ^= EndReason.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (MatchIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MatchIndex);
		}
		if (SelfCricketUid != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(SelfCricketUid);
		}
		if (EnemyCricketIndex != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EnemyCricketIndex);
		}
		if (IsSelfWin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsSelfWin);
		}
		if (EndReason != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(EndReason);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchIndex);
		}
		if (SelfCricketUid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SelfCricketUid);
		}
		if (EnemyCricketIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnemyCricketIndex);
		}
		if (IsSelfWin)
		{
			num += 2;
		}
		if (EndReason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndReason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiBattleSettlementMatchInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MatchIndex != 0)
			{
				MatchIndex = p1.MatchIndex;
			}
			if (p1.SelfCricketUid != 0L)
			{
				SelfCricketUid = p1.SelfCricketUid;
			}
			if (p1.EnemyCricketIndex != 0)
			{
				EnemyCricketIndex = p1.EnemyCricketIndex;
			}
			if (p1.IsSelfWin)
			{
				IsSelfWin = p1.IsSelfWin;
			}
			if (p1.EndReason != 0)
			{
				EndReason = p1.EndReason;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				MatchIndex = p1.ReadInt32();
				break;
			case 16u:
				SelfCricketUid = p1.ReadInt64();
				break;
			case 24u:
				EnemyCricketIndex = p1.ReadInt32();
				break;
			case 32u:
				IsSelfWin = p1.ReadBool();
				break;
			case 40u:
				EndReason = p1.ReadInt32();
				break;
			}
		}
	}
}
