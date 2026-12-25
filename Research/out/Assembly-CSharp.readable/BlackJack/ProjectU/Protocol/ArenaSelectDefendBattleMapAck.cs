using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaSelectDefendBattleMapAck : IMessage<ArenaSelectDefendBattleMapAck>, IMessage, IEquatable<ArenaSelectDefendBattleMapAck>, IDeepCloneable<ArenaSelectDefendBattleMapAck>
{
	private static readonly MessageParser<ArenaSelectDefendBattleMapAck> _parser = new MessageParser<ArenaSelectDefendBattleMapAck>(() => new ArenaSelectDefendBattleMapAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleMapIdFieldNumber = 2;

	private int BattleMapId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaSelectDefendBattleMapAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(36);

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
	public int BattleMapId
	{
		get
		{
			return BattleMapId_;
		}
		set
		{
			BattleMapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaSelectDefendBattleMapAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaSelectDefendBattleMapAck(ArenaSelectDefendBattleMapAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BattleMapId_ = p1.BattleMapId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaSelectDefendBattleMapAck Clone()
	{
		return new ArenaSelectDefendBattleMapAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaSelectDefendBattleMapAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaSelectDefendBattleMapAck p1)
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
		if (BattleMapId != p1.BattleMapId)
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
		if (BattleMapId != 0)
		{
			num ^= BattleMapId.GetHashCode();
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
		if (BattleMapId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleMapId);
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
		if (BattleMapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleMapId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaSelectDefendBattleMapAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.BattleMapId != 0)
			{
				BattleMapId = p1.BattleMapId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				BattleMapId = p1.ReadInt32();
				break;
			}
		}
	}
}
