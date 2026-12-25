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
	public ConfigDataArenaRankRewardInfo(ConfigDataArenaRankRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		HighRank_ = p1.HighRank_;
		LowRank_ = p1.LowRank_;
		MailTemplateId_ = p1.MailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaRankRewardInfo Clone()
	{
		return new ConfigDataArenaRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataArenaRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaRankRewardInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (HighRank != p1.HighRank)
		{
			return false;
		}
		if (LowRank != p1.LowRank)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (HighRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HighRank);
		}
		if (LowRank != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LowRank);
		}
		if (MailTemplateId != 0)
		{
			p1.WriteRawTag(48);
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
	public void MergeFrom(ConfigDataArenaRankRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Name.Length != 0)
			{
				Name = p1.Name;
			}
			if (p1.HighRank != 0)
			{
				HighRank = p1.HighRank;
			}
			if (p1.LowRank != 0)
			{
				LowRank = p1.LowRank;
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
			case 26u:
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				HighRank = p1.ReadInt32();
				break;
			case 40u:
				LowRank = p1.ReadInt32();
				break;
			case 48u:
				MailTemplateId = p1.ReadInt32();
				break;
			}
		}
	}
}
