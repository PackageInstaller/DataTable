using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PutOnHomeSceneCustomizeObjectAck : IMessage<PutOnHomeSceneCustomizeObjectAck>, IMessage, IEquatable<PutOnHomeSceneCustomizeObjectAck>, IDeepCloneable<PutOnHomeSceneCustomizeObjectAck>
{
	private static readonly MessageParser<PutOnHomeSceneCustomizeObjectAck> _parser = new MessageParser<PutOnHomeSceneCustomizeObjectAck>(() => new PutOnHomeSceneCustomizeObjectAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PosTypeFieldNumber = 2;

	private int PosType_;

	public const int ObjectTypeFieldNumber = 3;

	private int ObjectType_;

	public const int ObjectIdFieldNumber = 4;

	private long ObjectId_;

	[DebuggerNonUserCode]
	public static MessageParser<PutOnHomeSceneCustomizeObjectAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(32);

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
	public int ObjectType
	{
		get
		{
			return ObjectType_;
		}
		set
		{
			ObjectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ObjectId
	{
		get
		{
			return ObjectId_;
		}
		set
		{
			ObjectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PutOnHomeSceneCustomizeObjectAck()
	{
	}

	[DebuggerNonUserCode]
	public PutOnHomeSceneCustomizeObjectAck(PutOnHomeSceneCustomizeObjectAck _1)
		: this()
	{
		Result_ = _1.Result_;
		PosType_ = _1.PosType_;
		ObjectType_ = _1.ObjectType_;
		ObjectId_ = _1.ObjectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PutOnHomeSceneCustomizeObjectAck Clone()
	{
		return new PutOnHomeSceneCustomizeObjectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PutOnHomeSceneCustomizeObjectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PutOnHomeSceneCustomizeObjectAck _1)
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
		if (ObjectType != _1.ObjectType)
		{
			return false;
		}
		if (ObjectId != _1.ObjectId)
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
		if (ObjectType != 0)
		{
			num ^= ObjectType.GetHashCode();
		}
		if (ObjectId != 0L)
		{
			num ^= ObjectId.GetHashCode();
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
		if (ObjectType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ObjectType);
		}
		if (ObjectId != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteInt64(ObjectId);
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
		if (ObjectType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ObjectType);
		}
		if (ObjectId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ObjectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PutOnHomeSceneCustomizeObjectAck _1)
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
			if (_1.ObjectType != 0)
			{
				ObjectType = _1.ObjectType;
			}
			if (_1.ObjectId != 0L)
			{
				ObjectId = _1.ObjectId;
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
			case 24u:
				ObjectType = _1.ReadInt32();
				break;
			case 32u:
				ObjectId = _1.ReadInt64();
				break;
			}
		}
	}
}
