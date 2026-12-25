using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PutOffHomeSceneCustomizeObjectReq : IMessage<PutOffHomeSceneCustomizeObjectReq>, IMessage, IEquatable<PutOffHomeSceneCustomizeObjectReq>, IDeepCloneable<PutOffHomeSceneCustomizeObjectReq>
{
	private static readonly MessageParser<PutOffHomeSceneCustomizeObjectReq> _parser = new MessageParser<PutOffHomeSceneCustomizeObjectReq>(() => new PutOffHomeSceneCustomizeObjectReq());

	private UnknownFieldSet _unknownFields;

	public const int PosTypeFieldNumber = 1;

	private int PosType_;

	[DebuggerNonUserCode]
	public static MessageParser<PutOffHomeSceneCustomizeObjectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(33);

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
	public PutOffHomeSceneCustomizeObjectReq()
	{
	}

	[DebuggerNonUserCode]
	public PutOffHomeSceneCustomizeObjectReq(PutOffHomeSceneCustomizeObjectReq p1)
		: this()
	{
		PosType_ = p1.PosType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PutOffHomeSceneCustomizeObjectReq Clone()
	{
		return new PutOffHomeSceneCustomizeObjectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PutOffHomeSceneCustomizeObjectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PutOffHomeSceneCustomizeObjectReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (PosType != 0)
		{
			p1.WriteRawTag(8);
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
	public void MergeFrom(PutOffHomeSceneCustomizeObjectReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				PosType = p1.ReadInt32();
			}
		}
	}
}
