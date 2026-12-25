using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShrineShowChangeReq : IMessage<ShrineShowChangeReq>, IMessage, IEquatable<ShrineShowChangeReq>, IDeepCloneable<ShrineShowChangeReq>
{
	private static readonly MessageParser<ShrineShowChangeReq> _parser = new MessageParser<ShrineShowChangeReq>(() => new ShrineShowChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int ShrineIdFieldNumber = 2;

	private int ShrineId_;

	[DebuggerNonUserCode]
	public static MessageParser<ShrineShowChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShrineReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ShrineShowChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeReq(ShrineShowChangeReq p1)
		: this()
	{
		ShrineId_ = p1.ShrineId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeReq Clone()
	{
		return new ShrineShowChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ShrineShowChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShrineShowChangeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
	public void MergeFrom(ShrineShowChangeReq p1)
	{
		if (p1 != null)
		{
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				ShrineId = p1.ReadInt32();
			}
		}
	}
}
