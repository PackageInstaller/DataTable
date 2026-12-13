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

	public string CoverTitle1 => ConfigDataUtils._0024kGb(CoverTitle1StrKey);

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

	public string CoverTitle2 => ConfigDataUtils._0024kGb(CoverTitle2StrKey);

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfoUIComplement()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfoUIComplement(ConfigDataUnrealSeaInfoUIComplement _1)
		: this()
	{
		ID_ = _1.ID_;
		CoverIcon_ = _1.CoverIcon_;
		CoverTitle1StrKey_ = _1.CoverTitle1StrKey_;
		CoverTitle2StrKey_ = _1.CoverTitle2StrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfoUIComplement Clone()
	{
		return new ConfigDataUnrealSeaInfoUIComplement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaInfoUIComplement);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaInfoUIComplement _1)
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
		if (CoverIcon != _1.CoverIcon)
		{
			return false;
		}
		if (CoverTitle1StrKey != _1.CoverTitle1StrKey)
		{
			return false;
		}
		if (CoverTitle2StrKey != _1.CoverTitle2StrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CoverIcon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(CoverIcon);
		}
		if (CoverTitle1StrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(CoverTitle1StrKey);
		}
		if (CoverTitle2StrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(CoverTitle2StrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaInfoUIComplement _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CoverIcon.Length != 0)
			{
				CoverIcon = _1.CoverIcon;
			}
			if (_1.CoverTitle1StrKey.Length != 0)
			{
				CoverTitle1StrKey = _1.CoverTitle1StrKey;
			}
			if (_1.CoverTitle2StrKey.Length != 0)
			{
				CoverTitle2StrKey = _1.CoverTitle2StrKey;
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
				CoverIcon = string.Intern(_1.ReadString());
				break;
			case 34u:
				CoverTitle1StrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				CoverTitle2StrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
