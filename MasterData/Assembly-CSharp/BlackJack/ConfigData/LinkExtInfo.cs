using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class LinkExtInfo : IMessage<LinkExtInfo>, IMessage, IEquatable<LinkExtInfo>, IDeepCloneable<LinkExtInfo>
{
	private static readonly MessageParser<LinkExtInfo> _parser = new MessageParser<LinkExtInfo>(() => new LinkExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int SignFieldNumber = 1;

	private ActorSign Sign_;

	public const int RatioFieldNumber = 2;

	private int Ratio_;

	[DebuggerNonUserCode]
	public static MessageParser<LinkExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(141);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ActorSign Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Ratio
	{
		get
		{
			return Ratio_;
		}
		set
		{
			Ratio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LinkExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public LinkExtInfo(LinkExtInfo _1)
		: this()
	{
		Sign_ = _1.Sign_;
		Ratio_ = _1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LinkExtInfo Clone()
	{
		return new LinkExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as LinkExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LinkExtInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (Ratio != _1.Ratio)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num ^= Sign.GetHashCode();
		}
		if (Ratio != 0)
		{
			num ^= Ratio.GetHashCode();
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
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Sign);
		}
		if (Ratio != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Ratio);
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
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Sign);
		}
		if (Ratio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Ratio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LinkExtInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Sign != ActorSign.ActorSign_Unknow)
			{
				Sign = _1.Sign;
			}
			if (_1.Ratio != 0)
			{
				Ratio = _1.Ratio;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Sign_ = (ActorSign)_1.ReadEnum();
				break;
			case 16u:
				Ratio = _1.ReadInt32();
				break;
			}
		}
	}
}
