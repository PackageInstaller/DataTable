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
	public PutOnHomeSceneCustomizeObjectAck(PutOnHomeSceneCustomizeObjectAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PosType_ = p1.PosType_;
		ObjectType_ = p1.ObjectType_;
		ObjectId_ = p1.ObjectId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PutOnHomeSceneCustomizeObjectAck Clone()
	{
		return new PutOnHomeSceneCustomizeObjectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PutOnHomeSceneCustomizeObjectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PutOnHomeSceneCustomizeObjectAck p1)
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
		if (PosType != p1.PosType)
		{
			return false;
		}
		if (ObjectType != p1.ObjectType)
		{
			return false;
		}
		if (ObjectId != p1.ObjectId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (PosType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PosType);
		}
		if (ObjectType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ObjectType);
		}
		if (ObjectId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(ObjectId);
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
	public void MergeFrom(PutOnHomeSceneCustomizeObjectAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.PosType != 0)
			{
				PosType = p1.PosType;
			}
			if (p1.ObjectType != 0)
			{
				ObjectType = p1.ObjectType;
			}
			if (p1.ObjectId != 0L)
			{
				ObjectId = p1.ObjectId;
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
				PosType = p1.ReadInt32();
				break;
			case 24u:
				ObjectType = p1.ReadInt32();
				break;
			case 32u:
				ObjectId = p1.ReadInt64();
				break;
			}
		}
	}
}
