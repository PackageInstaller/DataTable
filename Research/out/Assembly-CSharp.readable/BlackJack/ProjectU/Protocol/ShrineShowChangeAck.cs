using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShrineShowChangeAck : IMessage<ShrineShowChangeAck>, IMessage, IEquatable<ShrineShowChangeAck>, IDeepCloneable<ShrineShowChangeAck>
{
	private static readonly MessageParser<ShrineShowChangeAck> _parser = new MessageParser<ShrineShowChangeAck>(() => new ShrineShowChangeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ShrineIdFieldNumber = 2;

	private int ShrineId_;

	[DebuggerNonUserCode]
	public static MessageParser<ShrineShowChangeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShrineReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int ShrineId
	{
		get
		{
			return ShrineId_;
		}
		set
		{
			ShrineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeAck()
	{
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeAck(ShrineShowChangeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ShrineId_ = p1.ShrineId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeAck Clone()
	{
		return new ShrineShowChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ShrineShowChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShrineShowChangeAck p1)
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
		if (ShrineId != p1.ShrineId)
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
		if (ShrineId != 0)
		{
			num ^= ShrineId.GetHashCode();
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
		if (ShrineId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ShrineId);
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
		if (ShrineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShrineId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShrineShowChangeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ShrineId != 0)
			{
				ShrineId = p1.ShrineId;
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
				ShrineId = p1.ReadInt32();
				break;
			}
		}
	}
}
