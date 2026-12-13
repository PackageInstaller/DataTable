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
	public SoulRedefineAck(SoulRedefineAck _1)
		: this()
	{
		Result_ = _1.Result_;
		IsRedefineSuccess_ = _1.IsRedefineSuccess_;
		SoulStoneInsId_ = _1.SoulStoneInsId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineAck Clone()
	{
		return new SoulRedefineAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRedefineAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineAck _1)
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
		if (IsRedefineSuccess != _1.IsRedefineSuccess)
		{
			return false;
		}
		if (SoulStoneInsId != _1.SoulStoneInsId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (IsRedefineSuccess)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsRedefineSuccess);
		}
		if (SoulStoneInsId != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(SoulStoneInsId);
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
	public void MergeFrom(SoulRedefineAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.IsRedefineSuccess)
			{
				IsRedefineSuccess = _1.IsRedefineSuccess;
			}
			if (_1.SoulStoneInsId != 0L)
			{
				SoulStoneInsId = _1.SoulStoneInsId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				IsRedefineSuccess = _1.ReadBool();
				break;
			case 32u:
				SoulStoneInsId = _1.ReadInt64();
				break;
			}
		}
	}
}
