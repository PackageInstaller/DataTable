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
	public ArenaReceiveLevelRewardReq(ArenaReceiveLevelRewardReq p1)
		: this()
	{
		Level_ = p1.Level_;
		BattleId_ = p1.BattleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaReceiveLevelRewardReq Clone()
	{
		return new ArenaReceiveLevelRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaReceiveLevelRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaReceiveLevelRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (BattleId != p1.BattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Level != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Level);
		}
		if (BattleId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleId);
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
	public void MergeFrom(ArenaReceiveLevelRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.BattleId != 0)
			{
				BattleId = p1.BattleId;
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
				Level = p1.ReadInt32();
				break;
			case 16u:
				BattleId = p1.ReadInt32();
				break;
			}
		}
	}
}
