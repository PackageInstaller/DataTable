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
	public ProTaiWuXiShuaiBattleSettlementResult(ProTaiWuXiShuaiBattleSettlementResult _1)
		: this()
	{
		IsWin_ = _1.IsWin_;
		SelfWinCount_ = _1.SelfWinCount_;
		EnemyWinCount_ = _1.EnemyWinCount_;
		CompletedMatchCount_ = _1.CompletedMatchCount_;
		MatchInfos_ = _1.MatchInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTaiWuXiShuaiBattleSettlementResult Clone()
	{
		return new ProTaiWuXiShuaiBattleSettlementResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTaiWuXiShuaiBattleSettlementResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTaiWuXiShuaiBattleSettlementResult _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (SelfWinCount != _1.SelfWinCount)
		{
			return false;
		}
		if (EnemyWinCount != _1.EnemyWinCount)
		{
			return false;
		}
		if (CompletedMatchCount != _1.CompletedMatchCount)
		{
			return false;
		}
		if (!MatchInfos_.Equals(_1.MatchInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (IsWin)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsWin);
		}
		if (SelfWinCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SelfWinCount);
		}
		if (EnemyWinCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EnemyWinCount);
		}
		if (CompletedMatchCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CompletedMatchCount);
		}
		MatchInfos_.WriteTo(_1, _repeated_MatchInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProTaiWuXiShuaiBattleSettlementResult _1)
	{
		if (_1 != null)
		{
			if (_1.IsWin)
			{
				IsWin = _1.IsWin;
			}
			if (_1.SelfWinCount != 0)
			{
				SelfWinCount = _1.SelfWinCount;
			}
			if (_1.EnemyWinCount != 0)
			{
				EnemyWinCount = _1.EnemyWinCount;
			}
			if (_1.CompletedMatchCount != 0)
			{
				CompletedMatchCount = _1.CompletedMatchCount;
			}
			MatchInfos_.Add(_1.MatchInfos_);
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
				IsWin = _1.ReadBool();
				break;
			case 16u:
				SelfWinCount = _1.ReadInt32();
				break;
			case 24u:
				EnemyWinCount = _1.ReadInt32();
				break;
			case 32u:
				CompletedMatchCount = _1.ReadInt32();
				break;
			case 42u:
				MatchInfos_.AddEntriesFrom(_1, _repeated_MatchInfos_codec);
				break;
			}
		}
	}
}
