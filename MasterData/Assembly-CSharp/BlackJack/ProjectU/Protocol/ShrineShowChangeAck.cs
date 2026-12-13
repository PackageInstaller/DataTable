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
	public ShrineShowChangeAck(ShrineShowChangeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ShrineId_ = _1.ShrineId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeAck Clone()
	{
		return new ShrineShowChangeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShrineShowChangeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShrineShowChangeAck _1)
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
		if (ShrineId != _1.ShrineId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ShrineId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ShrineId);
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
	public void MergeFrom(ShrineShowChangeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ShrineId != 0)
			{
				ShrineId = _1.ShrineId;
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
				ShrineId = _1.ReadInt32();
				break;
			}
		}
	}
}
