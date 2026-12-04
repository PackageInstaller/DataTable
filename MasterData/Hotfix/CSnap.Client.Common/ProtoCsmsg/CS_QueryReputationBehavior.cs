using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_QueryReputationBehavior : IMessage<CS_QueryReputationBehavior>, IMessage, IEquatable<CS_QueryReputationBehavior>, IDeepCloneable<CS_QueryReputationBehavior>
{
	private static readonly MessageParser<CS_QueryReputationBehavior> _parser = new MessageParser<CS_QueryReputationBehavior>(() => new CS_QueryReputationBehavior());

	private UnknownFieldSet _unknownFields;

	public const int StartIndexFieldNumber = 1;

	private int startIndex_;

	public const int EndIndexFieldNumber = 2;

	private int endIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_QueryReputationBehavior> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndIndex
	{
		get
		{
			return endIndex_;
		}
		set
		{
			endIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_QueryReputationBehavior()
	{
	}

	[DebuggerNonUserCode]
	public CS_QueryReputationBehavior(CS_QueryReputationBehavior other)
		: this()
	{
		startIndex_ = other.startIndex_;
		endIndex_ = other.endIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_QueryReputationBehavior Clone()
	{
		return new CS_QueryReputationBehavior(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_QueryReputationBehavior);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_QueryReputationBehavior other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (EndIndex != other.EndIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (EndIndex != 0)
		{
			num ^= EndIndex.GetHashCode();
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
		if (StartIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(StartIndex);
		}
		if (EndIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(EndIndex);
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
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (EndIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_QueryReputationBehavior other)
	{
		if (other != null)
		{
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.EndIndex != 0)
			{
				EndIndex = other.EndIndex;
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
				StartIndex = input.ReadInt32();
				break;
			case 16u:
				EndIndex = input.ReadInt32();
				break;
			}
		}
	}
}
