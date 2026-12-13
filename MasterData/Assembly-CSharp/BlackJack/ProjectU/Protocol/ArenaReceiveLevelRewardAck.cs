using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaReceiveLevelRewardAck : IMessage<ArenaReceiveLevelRewardAck>, IMessage, IEquatable<ArenaReceiveLevelRewardAck>, IDeepCloneable<ArenaReceiveLevelRewardAck>
{
	private static readonly MessageParser<ArenaReceiveLevelRewardAck> _parser = new MessageParser<ArenaReceiveLevelRewardAck>(() => new ArenaReceiveLevelRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int BattleIdFieldNumber = 3;

	private int BattleId_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int NextLevelRewardBattleMapIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_NextLevelRewardBattleMapIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> NextLevelRewardBattleMapIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ArenaReceiveLevelRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(28);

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
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return BattleId_;
		}
		set
		{
			BattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NextLevelRewardBattleMapIds => NextLevelRewardBattleMapIds_;

	[DebuggerNonUserCode]
	public ArenaReceiveLevelRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaReceiveLevelRewardAck(ArenaReceiveLevelRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Level_ = _1.Level_;
		BattleId_ = _1.BattleId_;
		Rewards_ = _1.Rewards_.Clone();
		NextLevelRewardBattleMapIds_ = _1.NextLevelRewardBattleMapIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaReceiveLevelRewardAck Clone()
	{
		return new ArenaReceiveLevelRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaReceiveLevelRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaReceiveLevelRewardAck _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (BattleId != _1.BattleId)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!NextLevelRewardBattleMapIds_.Equals(_1.NextLevelRewardBattleMapIds_))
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= NextLevelRewardBattleMapIds_.GetHashCode();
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
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (BattleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleId);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		NextLevelRewardBattleMapIds_.WriteTo(_1, _repeated_NextLevelRewardBattleMapIds_codec);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += NextLevelRewardBattleMapIds_.CalculateSize(_repeated_NextLevelRewardBattleMapIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaReceiveLevelRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.BattleId != 0)
			{
				BattleId = _1.BattleId;
			}
			Rewards_.Add(_1.Rewards_);
			NextLevelRewardBattleMapIds_.Add(_1.NextLevelRewardBattleMapIds_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				BattleId = _1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 40u:
			case 42u:
				NextLevelRewardBattleMapIds_.AddEntriesFrom(_1, _repeated_NextLevelRewardBattleMapIds_codec);
				break;
			}
		}
	}
}
