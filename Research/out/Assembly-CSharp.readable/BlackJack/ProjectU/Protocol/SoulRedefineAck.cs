using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRedefineAck : IMessage<SoulRedefineAck>, IMessage, IEquatable<SoulRedefineAck>, IDeepCloneable<SoulRedefineAck>
{
	private static readonly MessageParser<SoulRedefineAck> _parser = new MessageParser<SoulRedefineAck>(() => new SoulRedefineAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int IsRedefineSuccessFieldNumber = 2;

	private bool IsRedefineSuccess_;

	public const int SoulStoneInsIdFieldNumber = 4;

	private long SoulStoneInsId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulRedefineAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(11);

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
	public bool IsRedefineSuccess
	{
		get
		{
			return IsRedefineSuccess_;
		}
		set
		{
			IsRedefineSuccess_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SoulStoneInsId
	{
		get
		{
			return SoulStoneInsId_;
		}
		set
		{
			SoulStoneInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulRedefineAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulRedefineAck(SoulRedefineAck p1)
		: this()
	{
		Result_ = p1.Result_;
		IsRedefineSuccess_ = p1.IsRedefineSuccess_;
		SoulStoneInsId_ = p1.SoulStoneInsId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineAck Clone()
	{
		return new SoulRedefineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulRedefineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineAck p1)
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
		if (IsRedefineSuccess != p1.IsRedefineSuccess)
		{
			return false;
		}
		if (SoulStoneInsId != p1.SoulStoneInsId)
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
		if (IsRedefineSuccess)
		{
			num ^= IsRedefineSuccess.GetHashCode();
		}
		if (SoulStoneInsId != 0L)
		{
			num ^= SoulStoneInsId.GetHashCode();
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
		if (IsRedefineSuccess)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsRedefineSuccess);
		}
		if (SoulStoneInsId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(SoulStoneInsId);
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
		if (IsRedefineSuccess)
		{
			num += 2;
		}
		if (SoulStoneInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SoulStoneInsId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRedefineAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.IsRedefineSuccess)
			{
				IsRedefineSuccess = p1.IsRedefineSuccess;
			}
			if (p1.SoulStoneInsId != 0L)
			{
				SoulStoneInsId = p1.SoulStoneInsId;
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
				IsRedefineSuccess = p1.ReadBool();
				break;
			case 32u:
				SoulStoneInsId = p1.ReadInt64();
				break;
			}
		}
	}
}
