using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataZhongQiuUIComplement : IMessage<ConfigDataZhongQiuUIComplement>, IMessage, IEquatable<ConfigDataZhongQiuUIComplement>, IDeepCloneable<ConfigDataZhongQiuUIComplement>
{
	private static readonly MessageParser<ConfigDataZhongQiuUIComplement> _parser = new MessageParser<ConfigDataZhongQiuUIComplement>(() => new ConfigDataZhongQiuUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StampIconFieldNumber = 3;

	private string StampIcon_ = "";

	public const int BookTitle1StrKeyFieldNumber = 4;

	private string BookTitle1StrKey_ = "";

	public const int BookTitle2StrKeyFieldNumber = 5;

	private string BookTitle2StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataZhongQiuUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataZhongQiuUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string StampIcon
	{
		get
		{
			return StampIcon_;
		}
		set
		{
			StampIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BookTitle1StrKey
	{
		get
		{
			return BookTitle1StrKey_;
		}
		set
		{
			BookTitle1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BookTitle1 => ConfigDataUtils._0024kGb(BookTitle1StrKey);

	[DebuggerNonUserCode]
	public string BookTitle2StrKey
	{
		get
		{
			return BookTitle2StrKey_;
		}
		set
		{
			BookTitle2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BookTitle2 => ConfigDataUtils._0024kGb(BookTitle2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataZhongQiuUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataZhongQiuUIComplement(ConfigDataZhongQiuUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		StampIcon_ = _1.StampIcon_;
		BookTitle1StrKey_ = _1.BookTitle1StrKey_;
		BookTitle2StrKey_ = _1.BookTitle2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataZhongQiuUIComplement Clone()
	{
		return new ConfigDataZhongQiuUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataZhongQiuUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataZhongQiuUIComplement _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (StampIcon != _1.StampIcon)
		{
			return false;
		}
		if (BookTitle1StrKey != _1.BookTitle1StrKey)
		{
			return false;
		}
		if (BookTitle2StrKey != _1.BookTitle2StrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (StampIcon.Length != 0)
		{
			num ^= StampIcon.GetHashCode();
		}
		if (BookTitle1StrKey.Length != 0)
		{
			num ^= BookTitle1StrKey.GetHashCode();
		}
		if (BookTitle2StrKey.Length != 0)
		{
			num ^= BookTitle2StrKey.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StampIcon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(StampIcon);
		}
		if (BookTitle1StrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(BookTitle1StrKey);
		}
		if (BookTitle2StrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(BookTitle2StrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (StampIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StampIcon);
		}
		if (BookTitle1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BookTitle1StrKey);
		}
		if (BookTitle2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BookTitle2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataZhongQiuUIComplement _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StampIcon.Length != 0)
			{
				StampIcon = _1.StampIcon;
			}
			if (_1.BookTitle1StrKey.Length != 0)
			{
				BookTitle1StrKey = _1.BookTitle1StrKey;
			}
			if (_1.BookTitle2StrKey.Length != 0)
			{
				BookTitle2StrKey = _1.BookTitle2StrKey;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				StampIcon = string.Intern(_1.ReadString());
				break;
			case 34u:
				BookTitle1StrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				BookTitle2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
