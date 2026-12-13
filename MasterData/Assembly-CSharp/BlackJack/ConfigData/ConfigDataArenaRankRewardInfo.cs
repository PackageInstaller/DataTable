using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaRankRewardInfo : IMessage<ConfigDataArenaRankRewardInfo>, IMessage, IEquatable<ConfigDataArenaRankRewardInfo>, IDeepCloneable<ConfigDataArenaRankRewardInfo>
{
	private static readonly MessageParser<ConfigDataArenaRankRewardInfo> _parser = new MessageParser<ConfigDataArenaRankRewardInfo>(() => new ConfigDataArenaRankRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int HighRankFieldNumber = 4;

	private int HighRank_;

	public const int LowRankFieldNumber = 5;

	private int LowRank_;

	public const int MailTemplateIdFieldNumber = 6;

	private int MailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaRankRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaRankRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HighRank
	{
		get
		{
			return HighRank_;
		}
		set
		{
			HighRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LowRank
	{
		get
		{
			return LowRank_;
		}
		set
		{
			LowRank_ = value;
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
	public ConfigDataArenaRankRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaRankRewardInfo(ConfigDataArenaRankRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Name_ = _1.Name_;
		HighRank_ = _1.HighRank_;
		LowRank_ = _1.LowRank_;
		MailTemplateId_ = _1.MailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaRankRewardInfo Clone()
	{
		return new ConfigDataArenaRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaRankRewardInfo _1)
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
		if (Name != _1.Name)
		{
			return false;
		}
		if (HighRank != _1.HighRank)
		{
			return false;
		}
		if (LowRank != _1.LowRank)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (HighRank != 0)
		{
			num ^= HighRank.GetHashCode();
		}
		if (LowRank != 0)
		{
			num ^= LowRank.GetHashCode();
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
		if (Name.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Name);
		}
		if (HighRank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HighRank);
		}
		if (LowRank != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(LowRank);
		}
		if (MailTemplateId != 0)
		{
			_1.WriteRawTag(48);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HighRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighRank);
		}
		if (LowRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LowRank);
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
	public void MergeFrom(ConfigDataArenaRankRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Name.Length != 0)
			{
				Name = _1.Name;
			}
			if (_1.HighRank != 0)
			{
				HighRank = _1.HighRank;
			}
			if (_1.LowRank != 0)
			{
				LowRank = _1.LowRank;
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
			case 26u:
				Name = string.Intern(_1.ReadString());
				break;
			case 32u:
				HighRank = _1.ReadInt32();
				break;
			case 40u:
				LowRank = _1.ReadInt32();
				break;
			case 48u:
				MailTemplateId = _1.ReadInt32();
				break;
			}
		}
	}
}
