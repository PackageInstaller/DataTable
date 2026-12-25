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
	public LinkExtInfo(LinkExtInfo p1)
		: this()
	{
		Sign_ = p1.Sign_;
		Ratio_ = p1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LinkExtInfo Clone()
	{
		return new LinkExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LinkExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(LinkExtInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Sign != p1.Sign)
		{
			return false;
		}
		if (Ratio != p1.Ratio)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Sign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)Sign);
		}
		if (Ratio != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Ratio);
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
	public void MergeFrom(LinkExtInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Sign != ActorSign.ActorSign_Unknow)
			{
				Sign = p1.Sign;
			}
			if (p1.Ratio != 0)
			{
				Ratio = p1.Ratio;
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
				Sign_ = (ActorSign)p1.ReadEnum();
				break;
			case 16u:
				Ratio = p1.ReadInt32();
				break;
			}
		}
	}
}
