using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkipMessageInfo : IMessage<ConfigDataSkipMessageInfo>, IMessage, IEquatable<ConfigDataSkipMessageInfo>, IDeepCloneable<ConfigDataSkipMessageInfo>
{
	private static readonly MessageParser<ConfigDataSkipMessageInfo> _parser = new MessageParser<ConfigDataSkipMessageInfo>(() => new ConfigDataSkipMessageInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TitleStrKeyFieldNumber = 3;

	private string TitleStrKey_ = "";

	public const int ContentStrKeyFieldNumber = 4;

	private string ContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkipMessageInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkipMessageInfoReflection.Descriptor.MessageTypes.get_Item(0);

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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string Content => ConfigDataUtils._0024kGb(ContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSkipMessageInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkipMessageInfo(ConfigDataSkipMessageInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		TitleStrKey_ = _1.TitleStrKey_;
		ContentStrKey_ = _1.ContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkipMessageInfo Clone()
	{
		return new ConfigDataSkipMessageInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkipMessageInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkipMessageInfo _1)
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
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(TitleStrKey);
		}
		if (ContentStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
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
	public void MergeFrom(ConfigDataSkipMessageInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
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
			case 26u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 34u:
				ContentStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
