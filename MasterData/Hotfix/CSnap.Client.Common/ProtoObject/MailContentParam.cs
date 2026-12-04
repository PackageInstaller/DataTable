using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class MailContentParam : IMessage<MailContentParam>, IMessage, IEquatable<MailContentParam>, IDeepCloneable<MailContentParam>
{
	private static readonly MessageParser<MailContentParam> _parser = new MessageParser<MailContentParam>(() => new MailContentParam());

	private UnknownFieldSet _unknownFields;

	public const int ContentParamTypeFieldNumber = 1;

	private int contentParamType_;

	public const int ItemListFieldNumber = 2;

	private static readonly FieldCodec<MailContentItemExpiredParam> _repeated_itemList_codec = FieldCodec.ForMessage(18u, MailContentItemExpiredParam.Parser);

	private readonly RepeatedField<MailContentItemExpiredParam> itemList_ = new RepeatedField<MailContentItemExpiredParam>();

	public const int CfgIdFieldNumber = 3;

	private int cfgId_;

	[DebuggerNonUserCode]
	public static MessageParser<MailContentParam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ContentParamType
	{
		get
		{
			return contentParamType_;
		}
		set
		{
			contentParamType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<MailContentItemExpiredParam> ItemList => itemList_;

	[DebuggerNonUserCode]
	public int CfgId
	{
		get
		{
			return cfgId_;
		}
		set
		{
			cfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailContentParam()
	{
	}

	[DebuggerNonUserCode]
	public MailContentParam(MailContentParam other)
		: this()
	{
		contentParamType_ = other.contentParamType_;
		itemList_ = other.itemList_.Clone();
		cfgId_ = other.cfgId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailContentParam Clone()
	{
		return new MailContentParam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailContentParam);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailContentParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ContentParamType != other.ContentParamType)
		{
			return false;
		}
		if (!itemList_.Equals(other.itemList_))
		{
			return false;
		}
		if (CfgId != other.CfgId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ContentParamType != 0)
		{
			num ^= ContentParamType.GetHashCode();
		}
		num ^= itemList_.GetHashCode();
		if (CfgId != 0)
		{
			num ^= CfgId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ContentParamType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ContentParamType);
		}
		itemList_.WriteTo(output, _repeated_itemList_codec);
		if (CfgId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(CfgId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ContentParamType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ContentParamType);
		}
		num += itemList_.CalculateSize(_repeated_itemList_codec);
		if (CfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CfgId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailContentParam other)
	{
		if (other != null)
		{
			if (other.ContentParamType != 0)
			{
				ContentParamType = other.ContentParamType;
			}
			itemList_.Add(other.itemList_);
			if (other.CfgId != 0)
			{
				CfgId = other.CfgId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ContentParamType = input.ReadInt32();
				break;
			case 18u:
				itemList_.AddEntriesFrom(input, _repeated_itemList_codec);
				break;
			case 24u:
				CfgId = input.ReadInt32();
				break;
			}
		}
	}
}
