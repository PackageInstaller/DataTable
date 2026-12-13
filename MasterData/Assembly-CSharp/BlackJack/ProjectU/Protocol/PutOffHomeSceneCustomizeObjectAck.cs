using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PutOffHomeSceneCustomizeObjectAck : IMessage<PutOffHomeSceneCustomizeObjectAck>, IMessage, IEquatable<PutOffHomeSceneCustomizeObjectAck>, IDeepCloneable<PutOffHomeSceneCustomizeObjectAck>
{
	private static readonly MessageParser<PutOffHomeSceneCustomizeObjectAck> _parser = new MessageParser<PutOffHomeSceneCustomizeObjectAck>(() => new PutOffHomeSceneCustomizeObjectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PosTypeFieldNumber = 2;

	private int PosType_;

	[DebuggerNonUserCode]
	public static MessageParser<PutOffHomeSceneCustomizeObjectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(34);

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
	public int PosType
	{
		get
		{
			return PosType_;
		}
		set
		{
			PosType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PutOffHomeSceneCustomizeObjectAck()
	{
	}

	[DebuggerNonUserCode]
	public PutOffHomeSceneCustomizeObjectAck(PutOffHomeSceneCustomizeObjectAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PosType_ = _1.PosType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PutOffHomeSceneCustomizeObjectAck Clone()
	{
		return new PutOffHomeSceneCustomizeObjectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PutOffHomeSceneCustomizeObjectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PutOffHomeSceneCustomizeObjectAck _1)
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
		if (PosType != _1.PosType)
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
		if (PosType != 0)
		{
			num ^= PosType.GetHashCode();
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
		if (PosType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PosType);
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
		if (PosType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PosType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PutOffHomeSceneCustomizeObjectAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.PosType != 0)
			{
				PosType = _1.PosType;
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
				PosType = _1.ReadInt32();
				break;
			}
		}
	}
}
