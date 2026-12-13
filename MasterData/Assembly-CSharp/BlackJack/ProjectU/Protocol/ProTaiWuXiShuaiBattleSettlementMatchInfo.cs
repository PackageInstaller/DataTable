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
	public ProTaiWuXiShuaiBattleSettlementMatchInfo(ProTaiWuXiShuaiBattleSettlementMatchInfo _1)
		: this()
	{
		MatchIndex_ = _1.MatchIndex_;
		SelfCricketUid_ = _1.SelfCricketUid_;
		EnemyCricketIndex_ = _1.EnemyCricketIndex_;
		IsSelfWin_ = _1.IsSelfWin_;
		EndReason_ = _1.EndReason_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementMatchInfo Clone()
	{
		return new ProTaiWuXiShuaiBattleSettlementMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiBattleSettlementMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiBattleSettlementMatchInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MatchIndex != _1.MatchIndex)
		{
			return false;
		}
		if (SelfCricketUid != _1.SelfCricketUid)
		{
			return false;
		}
		if (EnemyCricketIndex != _1.EnemyCricketIndex)
		{
			return false;
		}
		if (IsSelfWin != _1.IsSelfWin)
		{
			return false;
		}
		if (EndReason != _1.EndReason)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MatchIndex != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MatchIndex);
		}
		if (SelfCricketUid != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SelfCricketUid);
		}
		if (EnemyCricketIndex != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EnemyCricketIndex);
		}
		if (IsSelfWin)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsSelfWin);
		}
		if (EndReason != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(EndReason);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTaiWuXiShuaiBattleSettlementMatchInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MatchIndex != 0)
			{
				MatchIndex = _1.MatchIndex;
			}
			if (_1.SelfCricketUid != 0L)
			{
				SelfCricketUid = _1.SelfCricketUid;
			}
			if (_1.EnemyCricketIndex != 0)
			{
				EnemyCricketIndex = _1.EnemyCricketIndex;
			}
			if (_1.IsSelfWin)
			{
				IsSelfWin = _1.IsSelfWin;
			}
			if (_1.EndReason != 0)
			{
				EndReason = _1.EndReason;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				MatchIndex = _1.ReadInt32();
				break;
			case 16u:
				SelfCricketUid = _1.ReadInt64();
				break;
			case 24u:
				EnemyCricketIndex = _1.ReadInt32();
				break;
			case 32u:
				IsSelfWin = _1.ReadBool();
				break;
			case 40u:
				EndReason = _1.ReadInt32();
				break;
			}
		}
	}
}
