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
	public PutOffHomeSceneCustomizeObjectAck(PutOffHomeSceneCustomizeObjectAck p1)
		: this()
	{
		Result_ = p1.Result_;
		PosType_ = p1.PosType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PutOffHomeSceneCustomizeObjectAck Clone()
	{
		return new PutOffHomeSceneCustomizeObjectAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PutOffHomeSceneCustomizeObjectAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PutOffHomeSceneCustomizeObjectAck p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PutOffHomeSceneCustomizeObjectAck p1)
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
			}
		}
	}
}
