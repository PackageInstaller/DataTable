using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_AllotRobot : IMessage<CS_AllotRobot>, IMessage, IEquatable<CS_AllotRobot>, IDeepCloneable<CS_AllotRobot>
{
	private static readonly MessageParser<CS_AllotRobot> _parser = new MessageParser<CS_AllotRobot>(() => new CS_AllotRobot());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int AiConfIdFieldNumber = 2;

	private int aiConfId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_AllotRobot> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AiConfId
	{
		get
		{
			return aiConfId_;
		}
		set
		{
			aiConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_AllotRobot()
	{
	}

	[DebuggerNonUserCode]
	public CS_AllotRobot(CS_AllotRobot other)
		: this()
	{
		index_ = other.index_;
		aiConfId_ = other.aiConfId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_AllotRobot Clone()
	{
		return new CS_AllotRobot(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_AllotRobot);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_AllotRobot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (AiConfId != other.AiConfId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (AiConfId != 0)
		{
			num ^= AiConfId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Index != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Index);
		}
		if (AiConfId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(AiConfId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (AiConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AiConfId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_AllotRobot other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.AiConfId != 0)
			{
				AiConfId = other.AiConfId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				Index = input.ReadInt32();
				break;
			case 16u:
				AiConfId = input.ReadInt32();
				break;
			}
		}
	}
}
