using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTaiWuXiShuaiBattleSettlementResult : IMessage<ProTaiWuXiShuaiBattleSettlementResult>, IMessage, IEquatable<ProTaiWuXiShuaiBattleSettlementResult>, IDeepCloneable<ProTaiWuXiShuaiBattleSettlementResult>
{
	private static readonly MessageParser<ProTaiWuXiShuaiBattleSettlementResult> _parser = new MessageParser<ProTaiWuXiShuaiBattleSettlementResult>(() => new ProTaiWuXiShuaiBattleSettlementResult());

	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 1;

	private bool IsWin_;

	public const int SelfWinCountFieldNumber = 2;

	private int SelfWinCount_;

	public const int EnemyWinCountFieldNumber = 3;

	private int EnemyWinCount_;

	public const int CompletedMatchCountFieldNumber = 4;

	private int CompletedMatchCount_;

	public const int MatchInfosFieldNumber = 5;

	private static readonly FieldCodec<ProTaiWuXiShuaiBattleSettlementMatchInfo> _repeated_MatchInfos_codec = FieldCodec.ForMessage(42u, ProTaiWuXiShuaiBattleSettlementMatchInfo.Parser);

	private readonly RepeatedField<ProTaiWuXiShuaiBattleSettlementMatchInfo> MatchInfos_ = new RepeatedField<ProTaiWuXiShuaiBattleSettlementMatchInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProTaiWuXiShuaiBattleSettlementResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaiWuXiShuaiReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelfWinCount
	{
		get
		{
			return SelfWinCount_;
		}
		set
		{
			SelfWinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EnemyWinCount
	{
		get
		{
			return EnemyWinCount_;
		}
		set
		{
			EnemyWinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompletedMatchCount
	{
		get
		{
			return CompletedMatchCount_;
		}
		set
		{
			CompletedMatchCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProTaiWuXiShuaiBattleSettlementMatchInfo> MatchInfos => MatchInfos_;

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementResult()
	{
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementResult(ProTaiWuXiShuaiBattleSettlementResult p1)
		: this()
	{
		IsWin_ = p1.IsWin_;
		SelfWinCount_ = p1.SelfWinCount_;
		EnemyWinCount_ = p1.EnemyWinCount_;
		CompletedMatchCount_ = p1.CompletedMatchCount_;
		MatchInfos_ = p1.MatchInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementResult Clone()
	{
		return new ProTaiWuXiShuaiBattleSettlementResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTaiWuXiShuaiBattleSettlementResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiBattleSettlementResult p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (SelfWinCount != p1.SelfWinCount)
		{
			return false;
		}
		if (EnemyWinCount != p1.EnemyWinCount)
		{
			return false;
		}
		if (CompletedMatchCount != p1.CompletedMatchCount)
		{
			return false;
		}
		if (!MatchInfos_.Equals(p1.MatchInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (SelfWinCount != 0)
		{
			num ^= SelfWinCount.GetHashCode();
		}
		if (EnemyWinCount != 0)
		{
			num ^= EnemyWinCount.GetHashCode();
		}
		if (CompletedMatchCount != 0)
		{
			num ^= CompletedMatchCount.GetHashCode();
		}
		num ^= MatchInfos_.GetHashCode();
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
		if (IsWin)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsWin);
		}
		if (SelfWinCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SelfWinCount);
		}
		if (EnemyWinCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EnemyWinCount);
		}
		if (CompletedMatchCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CompletedMatchCount);
		}
		MatchInfos_.WriteTo(p1, _repeated_MatchInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IsWin)
		{
			num += 2;
		}
		if (SelfWinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelfWinCount);
		}
		if (EnemyWinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EnemyWinCount);
		}
		if (CompletedMatchCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompletedMatchCount);
		}
		num += MatchInfos_.CalculateSize(_repeated_MatchInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTaiWuXiShuaiBattleSettlementResult p1)
	{
		if (p1 != null)
		{
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			if (p1.SelfWinCount != 0)
			{
				SelfWinCount = p1.SelfWinCount;
			}
			if (p1.EnemyWinCount != 0)
			{
				EnemyWinCount = p1.EnemyWinCount;
			}
			if (p1.CompletedMatchCount != 0)
			{
				CompletedMatchCount = p1.CompletedMatchCount;
			}
			MatchInfos_.Add(p1.MatchInfos_);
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
				IsWin = p1.ReadBool();
				break;
			case 16u:
				SelfWinCount = p1.ReadInt32();
				break;
			case 24u:
				EnemyWinCount = p1.ReadInt32();
				break;
			case 32u:
				CompletedMatchCount = p1.ReadInt32();
				break;
			case 42u:
				MatchInfos_.AddEntriesFrom(p1, _repeated_MatchInfos_codec);
				break;
			}
		}
	}
}
