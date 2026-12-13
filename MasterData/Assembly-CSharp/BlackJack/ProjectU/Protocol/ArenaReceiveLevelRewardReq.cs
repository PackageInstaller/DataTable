using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaReceiveLevelRewardReq : IMessage<ArenaReceiveLevelRewardReq>, IMessage, IEquatable<ArenaReceiveLevelRewardReq>, IDeepCloneable<ArenaReceiveLevelRewardReq>
{
	private static readonly MessageParser<ArenaReceiveLevelRewardReq> _parser = new MessageParser<ArenaReceiveLevelRewardReq>(() => new ArenaReceiveLevelRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelFieldNumber = 1;

	private int Level_;

	public const int BattleIdFieldNumber = 2;

	private int BattleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaReceiveLevelRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ArenaReceiveLevelRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaReceiveLevelRewardReq(ArenaReceiveLevelRewardReq _1)
		: this()
	{
		Level_ = _1.Level_;
		BattleId_ = _1.BattleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaReceiveLevelRewardReq Clone()
	{
		return new ArenaReceiveLevelRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaReceiveLevelRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaReceiveLevelRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (BattleId != _1.BattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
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
		if (Level != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Level);
		}
		if (BattleId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleId);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaReceiveLevelRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.BattleId != 0)
			{
				BattleId = _1.BattleId;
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
				Level = _1.ReadInt32();
				break;
			case 16u:
				BattleId = _1.ReadInt32();
				break;
			}
		}
	}
}
