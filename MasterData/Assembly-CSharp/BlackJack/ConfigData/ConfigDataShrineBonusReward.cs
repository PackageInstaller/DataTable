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

	public string GetRewardTitleWord => ConfigDataUtils._0024kGb(GetRewardTitleWordStrKey);

	[DebuggerNonUserCode]
	public ConfigDataShrineBonusReward()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineBonusReward(ConfigDataShrineBonusReward _1)
		: this()
	{
		ID_ = _1.ID_;
		GetRewardTitleWordStrKey_ = _1.GetRewardTitleWordStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataShrineBonusReward Clone()
	{
		return new ConfigDataShrineBonusReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataShrineBonusReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataShrineBonusReward _1)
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
		if (GetRewardTitleWordStrKey != _1.GetRewardTitleWordStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (GetRewardTitleWordStrKey.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(GetRewardTitleWordStrKey);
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
	public void MergeFrom(ConfigDataShrineBonusReward _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.GetRewardTitleWordStrKey.Length != 0)
			{
				GetRewardTitleWordStrKey = _1.GetRewardTitleWordStrKey;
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
				GetRewardTitleWordStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
