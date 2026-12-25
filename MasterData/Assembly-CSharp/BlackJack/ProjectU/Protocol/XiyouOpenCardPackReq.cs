using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class XiyouOpenCardPackReq : IMessage<XiyouOpenCardPackReq>, IMessage, IEquatable<XiyouOpenCardPackReq>, IDeepCloneable<XiyouOpenCardPackReq>
{
	private static readonly MessageParser<XiyouOpenCardPackReq> _parser = new MessageParser<XiyouOpenCardPackReq>(() => new XiyouOpenCardPackReq());

	private UnknownFieldSet _unknownFields;

	public const int PackIdFieldNumber = 1;

	private int PackId_;

	[DebuggerNonUserCode]
	public static MessageParser<XiyouOpenCardPackReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => XiyouReflection.Descriptor.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PackId
	{
		get
		{
			return PackId_;
		}
		set
		{
			PackId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackReq()
	{
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackReq(XiyouOpenCardPackReq p1)
		: this()
	{
		PackId_ = p1.PackId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public XiyouOpenCardPackReq Clone()
	{
		return new XiyouOpenCardPackReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as XiyouOpenCardPackReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(XiyouOpenCardPackReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PackId != p1.PackId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PackId != 0)
		{
			num ^= PackId.GetHashCode();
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
		if (PackId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PackId);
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
		if (PackId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(XiyouOpenCardPackReq p1)
	{
		if (p1 != null)
		{
			if (p1.PackId != 0)
			{
				PackId = p1.PackId;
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
				PackId = p1.ReadInt32();
			}
		}
	}
}
