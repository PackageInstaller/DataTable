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
	public ArenaOpponentRevengeAck(ArenaOpponentRevengeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BattleReportInstanceId_ = p1.BattleReportInstanceId_;
		AutoBattle_ = p1.AutoBattle_;
		OpponentDefensiveBattleInfo_ = ((p1.OpponentDefensiveBattleInfo_ != null) ? p1.OpponentDefensiveBattleInfo_.Clone() : null);
		BattleBeginInfo_ = ((p1.BattleBeginInfo_ != null) ? p1.BattleBeginInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentRevengeAck Clone()
	{
		return new ArenaOpponentRevengeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaOpponentRevengeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentRevengeAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (BattleReportInstanceId != p1.BattleReportInstanceId)
		{
			return false;
		}
		if (AutoBattle != p1.AutoBattle)
		{
			return false;
		}
		if (!object.Equals(OpponentDefensiveBattleInfo, p1.OpponentDefensiveBattleInfo))
		{
			return false;
		}
		if (!object.Equals(BattleBeginInfo, p1.BattleBeginInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (BattleReportInstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(BattleReportInstanceId);
		}
		if (AutoBattle)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(AutoBattle);
		}
		if (OpponentDefensiveBattleInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(OpponentDefensiveBattleInfo);
		}
		if (BattleBeginInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(BattleBeginInfo);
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
	public void MergeFrom(ArenaOpponentRevengeAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.BattleReportInstanceId != 0L)
		{
			BattleReportInstanceId = p1.BattleReportInstanceId;
		}
		if (p1.AutoBattle)
		{
			AutoBattle = p1.AutoBattle;
		}
		if (p1.OpponentDefensiveBattleInfo_ != null)
		{
			if (OpponentDefensiveBattleInfo_ == null)
			{
				OpponentDefensiveBattleInfo_ = new ProArenaBattleInfo();
			}
			OpponentDefensiveBattleInfo.MergeFrom(p1.OpponentDefensiveBattleInfo);
		}
		if (p1.BattleBeginInfo_ != null)
		{
			if (BattleBeginInfo_ == null)
			{
				BattleBeginInfo_ = new ProBattleBeginInfo();
			}
			BattleBeginInfo.MergeFrom(p1.BattleBeginInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				BattleReportInstanceId = p1.ReadUInt64();
				break;
			case 24u:
				AutoBattle = p1.ReadBool();
				break;
			case 34u:
				if (OpponentDefensiveBattleInfo_ == null)
				{
					OpponentDefensiveBattleInfo_ = new ProArenaBattleInfo();
				}
				p1.ReadMessage(OpponentDefensiveBattleInfo_);
				break;
			case 42u:
				if (BattleBeginInfo_ == null)
				{
					BattleBeginInfo_ = new ProBattleBeginInfo();
				}
				p1.ReadMessage(BattleBeginInfo_);
				break;
			}
		}
	}
}
