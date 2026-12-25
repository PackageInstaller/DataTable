using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNotificationTemplate : IMessage<ConfigDataNotificationTemplate>, IMessage, IEquatable<ConfigDataNotificationTemplate>, IDeepCloneable<ConfigDataNotificationTemplate>
{
	private static readonly MessageParser<ConfigDataNotificationTemplate> _parser = new MessageParser<ConfigDataNotificationTemplate>(() => new ConfigDataNotificationTemplate());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TemplateDescStrKeyFieldNumber = 3;

	private string TemplateDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNotificationTemplate> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNotificationTemplateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string TemplateDescStrKey
	{
		get
		{
			return TemplateDescStrKey_;
		}
		set
		{
			TemplateDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TemplateDesc => ConfigDataUtils._0024Shb(TemplateDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataNotificationTemplate()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNotificationTemplate(ConfigDataNotificationTemplate p1)
		: this()
	{
		ID_ = p1.ID_;
		TemplateDescStrKey_ = p1.TemplateDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNotificationTemplate Clone()
	{
		return new ConfigDataNotificationTemplate(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataNotificationTemplate);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNotificationTemplate p1)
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
		if (TemplateDescStrKey != p1.TemplateDescStrKey)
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
		if (TemplateDescStrKey.Length != 0)
		{
			num ^= TemplateDescStrKey.GetHashCode();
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
		if (TemplateDescStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(TemplateDescStrKey);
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
		if (TemplateDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TemplateDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNotificationTemplate p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.TemplateDescStrKey.Length != 0)
			{
				TemplateDescStrKey = p1.TemplateDescStrKey;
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
				TemplateDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
