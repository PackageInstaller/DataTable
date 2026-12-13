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
	public XiyouGameRecordSaveReq(XiyouGameRecordSaveReq _1)
		: this()
	{
		ReplaceGameRecordId_ = _1.ReplaceGameRecordId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouGameRecordSaveReq Clone()
	{
		return new XiyouGameRecordSaveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as XiyouGameRecordSaveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouGameRecordSaveReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ReplaceGameRecordId != _1.ReplaceGameRecordId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ReplaceGameRecordId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ReplaceGameRecordId);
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
	public void MergeFrom(XiyouGameRecordSaveReq _1)
	{
		if (_1 != null)
		{
			if (_1.ReplaceGameRecordId != 0)
			{
				ReplaceGameRecordId = _1.ReplaceGameRecordId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ReplaceGameRecordId = _1.ReadInt32();
			}
		}
	}
}
