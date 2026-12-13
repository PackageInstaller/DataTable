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
	public ConfigDataActivityEndRemindInfo(ConfigDataActivityEndRemindInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BeginTime_ = _1.BeginTime_;
		EndTime_ = _1.EndTime_;
		MailTemplateId_ = _1.MailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActivityEndRemindInfo Clone()
	{
		return new ConfigDataActivityEndRemindInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActivityEndRemindInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActivityEndRemindInfo _1)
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
		if (BeginTime != _1.BeginTime)
		{
			return false;
		}
		if (EndTime != _1.EndTime)
		{
			return false;
		}
		if (MailTemplateId != _1.MailTemplateId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BeginTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BeginTime);
		}
		if (EndTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EndTime);
		}
		if (MailTemplateId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MailTemplateId);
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
	public void MergeFrom(ConfigDataActivityEndRemindInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BeginTime != 0)
			{
				BeginTime = _1.BeginTime;
			}
			if (_1.EndTime != 0)
			{
				EndTime = _1.EndTime;
			}
			if (_1.MailTemplateId != 0)
			{
				MailTemplateId = _1.MailTemplateId;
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
				BeginTime = _1.ReadInt32();
				break;
			case 32u:
				EndTime = _1.ReadInt32();
				break;
			case 40u:
				MailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
