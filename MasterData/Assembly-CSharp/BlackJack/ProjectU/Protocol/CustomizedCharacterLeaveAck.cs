using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CustomizedCharacterLeaveAck : IMessage<CustomizedCharacterLeaveAck>, IMessage, IEquatable<CustomizedCharacterLeaveAck>, IDeepCloneable<CustomizedCharacterLeaveAck>
{
	private static readonly MessageParser<CustomizedCharacterLeaveAck> _parser = new MessageParser<CustomizedCharacterLeaveAck>(() => new CustomizedCharacterLeaveAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	[DebuggerNonUserCode]
	public static MessageParser<CustomizedCharacterLeaveAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(7);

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
	public CustomizedCharacterLeaveAck()
	{
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterLeaveAck(CustomizedCharacterLeaveAck p1)
		: this()
	{
		Result_ = p1.Result_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CustomizedCharacterLeaveAck Clone()
	{
		return new CustomizedCharacterLeaveAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CustomizedCharacterLeaveAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CustomizedCharacterLeaveAck p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CustomizedCharacterLeaveAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				Result = p1.ReadInt32();
			}
		}
	}
}
