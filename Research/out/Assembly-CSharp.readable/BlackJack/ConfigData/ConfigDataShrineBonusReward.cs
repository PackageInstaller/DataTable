using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataShrineBonusReward : IMessage<ConfigDataShrineBonusReward>, IMessage, IEquatable<ConfigDataShrineBonusReward>, IDeepCloneable<ConfigDataShrineBonusReward>
{
	private static readonly MessageParser<ConfigDataShrineBonusReward> _parser = new MessageParser<ConfigDataShrineBonusReward>(() => new ConfigDataShrineBonusReward());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GetRewardTitleWordStrKeyFieldNumber = 3;

	private string GetRewardTitleWordStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataShrineBonusReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataShrineBonusRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string GetRewardTitleWordStrKey
	{
		get
		{
			return GetRewardTitleWordStrKey_;
		}
		set
		{
			GetRewardTitleWordStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GetRewardTitleWord => ConfigDataUtils._0024Shb(GetRewardTitleWordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineBonusReward()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineBonusReward(ConfigDataShrineBonusReward p1)
		: this()
	{
		ID_ = p1.ID_;
		GetRewardTitleWordStrKey_ = p1.GetRewardTitleWordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineBonusReward Clone()
	{
		return new ConfigDataShrineBonusReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataShrineBonusReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineBonusReward p1)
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
		if (GetRewardTitleWordStrKey != p1.GetRewardTitleWordStrKey)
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
		if (GetRewardTitleWordStrKey.Length != 0)
		{
			num ^= GetRewardTitleWordStrKey.GetHashCode();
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
		if (GetRewardTitleWordStrKey.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(GetRewardTitleWordStrKey);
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
		if (GetRewardTitleWordStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GetRewardTitleWordStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataShrineBonusReward p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.GetRewardTitleWordStrKey.Length != 0)
			{
				GetRewardTitleWordStrKey = p1.GetRewardTitleWordStrKey;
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
				GetRewardTitleWordStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
