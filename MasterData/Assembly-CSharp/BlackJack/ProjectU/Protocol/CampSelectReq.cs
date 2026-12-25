using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CampSelectReq : IMessage<CampSelectReq>, IMessage, IEquatable<CampSelectReq>, IDeepCloneable<CampSelectReq>
{
	private static readonly MessageParser<CampSelectReq> _parser = new MessageParser<CampSelectReq>(() => new CampSelectReq());

	private UnknownFieldSet _unknownFields;

	public const int CampIdFieldNumber = 1;

	private int CampId_;

	[DebuggerNonUserCode]
	public static MessageParser<CampSelectReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CampsiteReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CampId
	{
		get
		{
			return CampId_;
		}
		set
		{
			CampId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CampSelectReq()
	{
	}

	[DebuggerNonUserCode]
	public CampSelectReq(CampSelectReq p1)
		: this()
	{
		CampId_ = p1.CampId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CampSelectReq Clone()
	{
		return new CampSelectReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CampSelectReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CampSelectReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CampId != p1.CampId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CampId != 0)
		{
			num ^= CampId.GetHashCode();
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
		if (CampId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CampId);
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
		if (CampId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CampId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CampSelectReq p1)
	{
		if (p1 != null)
		{
			if (p1.CampId != 0)
			{
				CampId = p1.CampId;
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
				CampId = p1.ReadInt32();
			}
		}
	}
}
