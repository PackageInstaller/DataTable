using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActivityEndRemindInfo : IMessage<ConfigDataActivityEndRemindInfo>, IMessage, IEquatable<ConfigDataActivityEndRemindInfo>, IDeepCloneable<ConfigDataActivityEndRemindInfo>
{
	private static readonly MessageParser<ConfigDataActivityEndRemindInfo> _parser = new MessageParser<ConfigDataActivityEndRemindInfo>(() => new ConfigDataActivityEndRemindInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BeginTimeFieldNumber = 3;

	private int BeginTime_;

	public const int EndTimeFieldNumber = 4;

	private int EndTime_;

	public const int MailTemplateIdFieldNumber = 5;

	private int MailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActivityEndRemindInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActivityEndRemindInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BeginTime
	{
		get
		{
			return BeginTime_;
		}
		set
		{
			BeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndTime
	{
		get
		{
			return EndTime_;
		}
		set
		{
			EndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MailTemplateId
	{
		get
		{
			return MailTemplateId_;
		}
		set
		{
			MailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityEndRemindInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityEndRemindInfo(ConfigDataActivityEndRemindInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BeginTime_ = p1.BeginTime_;
		EndTime_ = p1.EndTime_;
		MailTemplateId_ = p1.MailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityEndRemindInfo Clone()
	{
		return new ConfigDataActivityEndRemindInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActivityEndRemindInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityEndRemindInfo p1)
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
		if (BeginTime != p1.BeginTime)
		{
			return false;
		}
		if (EndTime != p1.EndTime)
		{
			return false;
		}
		if (MailTemplateId != p1.MailTemplateId)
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
		if (BeginTime != 0)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (MailTemplateId != 0)
		{
			num ^= MailTemplateId.GetHashCode();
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
		if (BeginTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BeginTime);
		}
		if (EndTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EndTime);
		}
		if (MailTemplateId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MailTemplateId);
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
		if (BeginTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BeginTime);
		}
		if (EndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndTime);
		}
		if (MailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MailTemplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActivityEndRemindInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BeginTime != 0)
			{
				BeginTime = p1.BeginTime;
			}
			if (p1.EndTime != 0)
			{
				EndTime = p1.EndTime;
			}
			if (p1.MailTemplateId != 0)
			{
				MailTemplateId = p1.MailTemplateId;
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
			case 24u:
				BeginTime = p1.ReadInt32();
				break;
			case 32u:
				EndTime = p1.ReadInt32();
				break;
			case 40u:
				MailTemplateId = p1.ReadInt32();
				break;
			}
		}
	}
}
