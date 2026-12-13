using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BusinessCardSetDescReq : IMessage<BusinessCardSetDescReq>, IMessage, IEquatable<BusinessCardSetDescReq>, IDeepCloneable<BusinessCardSetDescReq>
{
	private static readonly MessageParser<BusinessCardSetDescReq> _parser = new MessageParser<BusinessCardSetDescReq>(() => new BusinessCardSetDescReq());

	private UnknownFieldSet _unknownFields;

	public const int DescFieldNumber = 1;

	private string Desc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<BusinessCardSetDescReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDescReq()
	{
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDescReq(BusinessCardSetDescReq _1)
		: this()
	{
		Desc_ = _1.Desc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BusinessCardSetDescReq Clone()
	{
		return new BusinessCardSetDescReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BusinessCardSetDescReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BusinessCardSetDescReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Desc != _1.Desc)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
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
		if (Desc.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(Desc);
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
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BusinessCardSetDescReq _1)
	{
		if (_1 != null)
		{
			if (_1.Desc.Length != 0)
			{
				Desc = _1.Desc;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				Desc = _1.ReadString();
			}
		}
	}
}
