using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GiftCDKeyExchangeReq : IMessage<GiftCDKeyExchangeReq>, IMessage, IEquatable<GiftCDKeyExchangeReq>, IDeepCloneable<GiftCDKeyExchangeReq>
{
	private static readonly MessageParser<GiftCDKeyExchangeReq> _parser = new MessageParser<GiftCDKeyExchangeReq>(() => new GiftCDKeyExchangeReq());

	private UnknownFieldSet _unknownFields;

	public const int GiftCDkeyFieldNumber = 1;

	private string GiftCDkey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GiftCDKeyExchangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GiftCDKeyExchangeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string GiftCDkey
	{
		get
		{
			return GiftCDkey_;
		}
		set
		{
			GiftCDkey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeReq()
	{
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeReq(GiftCDKeyExchangeReq _1)
		: this()
	{
		GiftCDkey_ = _1.GiftCDkey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GiftCDKeyExchangeReq Clone()
	{
		return new GiftCDKeyExchangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GiftCDKeyExchangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GiftCDKeyExchangeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GiftCDkey != _1.GiftCDkey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GiftCDkey.Length != 0)
		{
			num ^= GiftCDkey.GetHashCode();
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
		if (GiftCDkey.Length != 0)
		{
			_1.WriteRawTag(10);
			_1.WriteString(GiftCDkey);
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
		if (GiftCDkey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GiftCDkey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GiftCDKeyExchangeReq _1)
	{
		if (_1 != null)
		{
			if (_1.GiftCDkey.Length != 0)
			{
				GiftCDkey = _1.GiftCDkey;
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
				GiftCDkey = _1.ReadString();
			}
		}
	}
}
