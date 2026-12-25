using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaInfoUIComplement : IMessage<ConfigDataUnrealSeaInfoUIComplement>, IMessage, IEquatable<ConfigDataUnrealSeaInfoUIComplement>, IDeepCloneable<ConfigDataUnrealSeaInfoUIComplement>
{
	private static readonly MessageParser<ConfigDataUnrealSeaInfoUIComplement> _parser = new MessageParser<ConfigDataUnrealSeaInfoUIComplement>(() => new ConfigDataUnrealSeaInfoUIComplement());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CoverIconFieldNumber = 3;

	private string CoverIcon_ = "";

	public const int CoverTitle1StrKeyFieldNumber = 4;

	private string CoverTitle1StrKey_ = "";

	public const int CoverTitle2StrKeyFieldNumber = 5;

	private string CoverTitle2StrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaInfoUIComplement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaInfoUIComplementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CoverIcon
	{
		get
		{
			return CoverIcon_;
		}
		set
		{
			CoverIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CoverTitle1StrKey
	{
		get
		{
			return CoverTitle1StrKey_;
		}
		set
		{
			CoverTitle1StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CoverTitle1 => ConfigDataUtils._0024Shb(CoverTitle1StrKey);

	[DebuggerNonUserCode]
	public string CoverTitle2StrKey
	{
		get
		{
			return CoverTitle2StrKey_;
		}
		set
		{
			CoverTitle2StrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string CoverTitle2 => ConfigDataUtils._0024Shb(CoverTitle2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfoUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfoUIComplement(ConfigDataUnrealSeaInfoUIComplement p1)
		: this()
	{
		ID_ = p1.ID_;
		CoverIcon_ = p1.CoverIcon_;
		CoverTitle1StrKey_ = p1.CoverTitle1StrKey_;
		CoverTitle2StrKey_ = p1.CoverTitle2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfoUIComplement Clone()
	{
		return new ConfigDataUnrealSeaInfoUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaInfoUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaInfoUIComplement p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (CoverIcon != p1.CoverIcon)
		{
			return false;
		}
		if (CoverTitle1StrKey != p1.CoverTitle1StrKey)
		{
			return false;
		}
		if (CoverTitle2StrKey != p1.CoverTitle2StrKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CoverIcon.Length != 0)
		{
			num ^= CoverIcon.GetHashCode();
		}
		if (CoverTitle1StrKey.Length != 0)
		{
			num ^= CoverTitle1StrKey.GetHashCode();
		}
		if (CoverTitle2StrKey.Length != 0)
		{
			num ^= CoverTitle2StrKey.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CoverIcon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(CoverIcon);
		}
		if (CoverTitle1StrKey.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(CoverTitle1StrKey);
		}
		if (CoverTitle2StrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(CoverTitle2StrKey);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CoverIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CoverIcon);
		}
		if (CoverTitle1StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CoverTitle1StrKey);
		}
		if (CoverTitle2StrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CoverTitle2StrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaInfoUIComplement p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CoverIcon.Length != 0)
			{
				CoverIcon = p1.CoverIcon;
			}
			if (p1.CoverTitle1StrKey.Length != 0)
			{
				CoverTitle1StrKey = p1.CoverTitle1StrKey;
			}
			if (p1.CoverTitle2StrKey.Length != 0)
			{
				CoverTitle2StrKey = p1.CoverTitle2StrKey;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				CoverIcon = string.Intern(p1.ReadString());
				break;
			case 34u:
				CoverTitle1StrKey = string.Intern(p1.ReadString());
				break;
			case 42u:
				CoverTitle2StrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
