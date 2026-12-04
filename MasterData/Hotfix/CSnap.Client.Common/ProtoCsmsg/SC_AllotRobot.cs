using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_AllotRobot : IMessage<SC_AllotRobot>, IMessage, IEquatable<SC_AllotRobot>, IDeepCloneable<SC_AllotRobot>
{
	private static readonly MessageParser<SC_AllotRobot> _parser = new MessageParser<SC_AllotRobot>(() => new SC_AllotRobot());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int AiConfIdFieldNumber = 2;

	private int aiConfId_;

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_AllotRobot> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(33);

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
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_AllotRobot()
	{
	}

	[DebuggerNonUserCode]
	public SC_AllotRobot(SC_AllotRobot other)
		: this()
	{
		index_ = other.index_;
		aiConfId_ = other.aiConfId_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_AllotRobot Clone()
	{
		return new SC_AllotRobot(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_AllotRobot);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_AllotRobot other)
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
		if (ErrorCode != other.ErrorCode)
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_AllotRobot other)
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
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
