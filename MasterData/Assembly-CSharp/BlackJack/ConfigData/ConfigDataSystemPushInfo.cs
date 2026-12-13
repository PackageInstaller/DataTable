using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSystemPushInfo : IMessage<ConfigDataSystemPushInfo>, IMessage, IEquatable<ConfigDataSystemPushInfo>, IDeepCloneable<ConfigDataSystemPushInfo>
{
	private static readonly MessageParser<ConfigDataSystemPushInfo> _parser = new MessageParser<ConfigDataSystemPushInfo>(() => new ConfigDataSystemPushInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SystemPushTypeFieldNumber = 3;

	private SystemPushType SystemPushType_;

	public const int TitleStrKeyFieldNumber = 4;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 5;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSystemPushInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSystemPushInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SystemPushType SystemPushType
	{
		get
		{
			return SystemPushType_;
		}
		set
		{
			SystemPushType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

	[DebuggerNonUserCode]
	public string ContentStrKey
	{
		get
		{
			return ContentStrKey_;
		}
		set
		{
			ContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Content => ConfigDataUtils._0024MGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSystemPushInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSystemPushInfo(ConfigDataSystemPushInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SystemPushType_ = _1.SystemPushType_;
		TitleStrKey_ = _1.TitleStrKey_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSystemPushInfo Clone()
	{
		return new ConfigDataSystemPushInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSystemPushInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSystemPushInfo _1)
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
		if (SystemPushType != _1.SystemPushType)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (ContentStrKey != _1.ContentStrKey)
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
		if (SystemPushType != SystemPushType.SystemPushType_InvalidEnum)
		{
			num ^= SystemPushType.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (ContentStrKey.Length != 0)
		{
			num ^= ContentStrKey.GetHashCode();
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
		if (SystemPushType != SystemPushType.SystemPushType_InvalidEnum)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)SystemPushType);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(ContentStrKey);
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
		if (SystemPushType != SystemPushType.SystemPushType_InvalidEnum)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SystemPushType);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSystemPushInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.SystemPushType != SystemPushType.SystemPushType_InvalidEnum)
			{
				SystemPushType = _1.SystemPushType;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
			}
			if (_1.ContentStrKey.Length != 0)
			{
				ContentStrKey = _1.ContentStrKey;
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
			case 24u:
				SystemPushType_ = (SystemPushType)_1.ReadEnum();
				break;
			case 34u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 42u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
