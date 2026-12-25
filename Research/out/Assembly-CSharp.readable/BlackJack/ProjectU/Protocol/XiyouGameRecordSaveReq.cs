using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouGameRecordSaveReq : IMessage<XiyouGameRecordSaveReq>, IMessage, IEquatable<XiyouGameRecordSaveReq>, IDeepCloneable<XiyouGameRecordSaveReq>
{
	private static readonly MessageParser<XiyouGameRecordSaveReq> _parser = new MessageParser<XiyouGameRecordSaveReq>(() => new XiyouGameRecordSaveReq());

	private UnknownFieldSet _unknownFields;

	public const int ReplaceGameRecordIdFieldNumber = 1;

	private int ReplaceGameRecordId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouGameRecordSaveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ReplaceGameRecordId
	{
		get
		{
			return ReplaceGameRecordId_;
		}
		set
		{
			ReplaceGameRecordId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveReq(XiyouGameRecordSaveReq p1)
		: this()
	{
		ReplaceGameRecordId_ = p1.ReplaceGameRecordId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveReq Clone()
	{
		return new XiyouGameRecordSaveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouGameRecordSaveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordSaveReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ReplaceGameRecordId != p1.ReplaceGameRecordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReplaceGameRecordId != 0)
		{
			num ^= ReplaceGameRecordId.GetHashCode();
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
		if (ReplaceGameRecordId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ReplaceGameRecordId);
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
		if (ReplaceGameRecordId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReplaceGameRecordId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouGameRecordSaveReq p1)
	{
		if (p1 != null)
		{
			if (p1.ReplaceGameRecordId != 0)
			{
				ReplaceGameRecordId = p1.ReplaceGameRecordId;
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
				ReplaceGameRecordId = p1.ReadInt32();
			}
		}
	}
}
