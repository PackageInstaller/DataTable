using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaOpponentRevengeAck : IMessage<ArenaOpponentRevengeAck>, IMessage, IEquatable<ArenaOpponentRevengeAck>, IDeepCloneable<ArenaOpponentRevengeAck>
{
	private static readonly MessageParser<ArenaOpponentRevengeAck> _parser = new MessageParser<ArenaOpponentRevengeAck>(() => new ArenaOpponentRevengeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleReportInstanceIdFieldNumber = 2;

	private ulong BattleReportInstanceId_;

	public const int AutoBattleFieldNumber = 3;

	private bool AutoBattle_;

	public const int OpponentDefensiveBattleInfoFieldNumber = 4;

	private ProArenaBattleInfo OpponentDefensiveBattleInfo_;

	public const int BattleBeginInfoFieldNumber = 5;

	private ProBattleBeginInfo BattleBeginInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaOpponentRevengeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong BattleReportInstanceId
	{
		get
		{
			return BattleReportInstanceId_;
		}
		set
		{
			BattleReportInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AutoBattle
	{
		get
		{
			return AutoBattle_;
		}
		set
		{
			AutoBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaBattleInfo OpponentDefensiveBattleInfo
	{
		get
		{
			return OpponentDefensiveBattleInfo_;
		}
		set
		{
			OpponentDefensiveBattleInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleBeginInfo BattleBeginInfo
	{
		get
		{
			return BattleBeginInfo_;
		}
		set
		{
			BattleBeginInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeAck(ArenaOpponentRevengeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BattleReportInstanceId_ = _1.BattleReportInstanceId_;
		AutoBattle_ = _1.AutoBattle_;
		OpponentDefensiveBattleInfo_ = ((_1.OpponentDefensiveBattleInfo_ != null) ? _1.OpponentDefensiveBattleInfo_.Clone() : null);
		BattleBeginInfo_ = ((_1.BattleBeginInfo_ != null) ? _1.BattleBeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeAck Clone()
	{
		return new ArenaOpponentRevengeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaOpponentRevengeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentRevengeAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (BattleReportInstanceId != _1.BattleReportInstanceId)
		{
			return false;
		}
		if (AutoBattle != _1.AutoBattle)
		{
			return false;
		}
		if (!object.Equals(OpponentDefensiveBattleInfo, _1.OpponentDefensiveBattleInfo))
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, _1.BattleBeginInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BattleReportInstanceId != 0L)
		{
			num ^= BattleReportInstanceId.GetHashCode();
		}
		if (AutoBattle)
		{
			num ^= AutoBattle.GetHashCode();
		}
		if (OpponentDefensiveBattleInfo_ != null)
		{
			num ^= OpponentDefensiveBattleInfo.GetHashCode();
		}
		if (BattleBeginInfo_ != null)
		{
			num ^= BattleBeginInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (BattleReportInstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(BattleReportInstanceId);
		}
		if (AutoBattle)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(AutoBattle);
		}
		if (OpponentDefensiveBattleInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(OpponentDefensiveBattleInfo);
		}
		if (BattleBeginInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(BattleBeginInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BattleReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BattleReportInstanceId);
		}
		if (AutoBattle)
		{
			num += 2;
		}
		if (OpponentDefensiveBattleInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OpponentDefensiveBattleInfo);
		}
		if (BattleBeginInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleBeginInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaOpponentRevengeAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.BattleReportInstanceId != 0L)
		{
			BattleReportInstanceId = _1.BattleReportInstanceId;
		}
		if (_1.AutoBattle)
		{
			AutoBattle = _1.AutoBattle;
		}
		if (_1.OpponentDefensiveBattleInfo_ != null)
		{
			if (OpponentDefensiveBattleInfo_ == null)
			{
				OpponentDefensiveBattleInfo_ = new ProArenaBattleInfo();
			}
			OpponentDefensiveBattleInfo.MergeFrom(_1.OpponentDefensiveBattleInfo);
		}
		if (_1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(_1.BattleBeginInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				BattleReportInstanceId = _1.ReadUInt64();
				break;
			case 24u:
				AutoBattle = _1.ReadBool();
				break;
			case 34u:
				if (OpponentDefensiveBattleInfo_ == null)
				{
					OpponentDefensiveBattleInfo_ = new ProArenaBattleInfo();
				}
				_1.ReadMessage(OpponentDefensiveBattleInfo_);
				break;
			case 42u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				_1.ReadMessage(BattleBeginInfo_);
				break;
			}
		}
	}
}
