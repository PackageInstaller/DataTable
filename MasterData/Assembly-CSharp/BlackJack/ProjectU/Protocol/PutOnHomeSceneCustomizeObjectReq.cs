using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PutOnHomeSceneCustomizeObjectReq : IMessage<PutOnHomeSceneCustomizeObjectReq>, IMessage, IEquatable<PutOnHomeSceneCustomizeObjectReq>, IDeepCloneable<PutOnHomeSceneCustomizeObjectReq>
{
	private static readonly MessageParser<PutOnHomeSceneCustomizeObjectReq> _parser = new MessageParser<PutOnHomeSceneCustomizeObjectReq>(() => new PutOnHomeSceneCustomizeObjectReq());

	private UnknownFieldSet _unknownFields;

	public const int PosTypeFieldNumber = 1;

	private int PosType_;

	public const int ObjectTypeFieldNumber = 2;

	private int ObjectType_;

	public const int ObjectIdFieldNumber = 3;

	private long ObjectId_;

	[DebuggerNonUserCode]
	public static MessageParser<PutOnHomeSceneCustomizeObjectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public PutOnHomeSceneCustomizeObjectReq()
	{
	}

	[DebuggerNonUserCode]
	public PutOnHomeSceneCustomizeObjectReq(PutOnHomeSceneCustomizeObjectReq _1)
		: this()
	{
		PosType_ = _1.PosType_;
		ObjectType_ = _1.ObjectType_;
		ObjectId_ = _1.ObjectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PutOnHomeSceneCustomizeObjectReq Clone()
	{
		return new PutOnHomeSceneCustomizeObjectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PutOnHomeSceneCustomizeObjectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PutOnHomeSceneCustomizeObjectReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (PosType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PosType);
		}
		if (ObjectType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ObjectType);
		}
		if (ObjectId != 0L)
		{
			_1.WriteRawTag(24);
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
	public void MergeFrom(PutOnHomeSceneCustomizeObjectReq _1)
	{
		if (_1 != null)
		{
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
				PosType = _1.ReadInt32();
				break;
			case 16u:
				ObjectType = _1.ReadInt32();
				break;
			case 24u:
				ObjectId = _1.ReadInt64();
				break;
			}
		}
	}
}
