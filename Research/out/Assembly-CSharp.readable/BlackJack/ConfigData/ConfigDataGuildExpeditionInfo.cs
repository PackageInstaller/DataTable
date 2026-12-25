using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildExpeditionInfo : IMessage<ConfigDataGuildExpeditionInfo>, IMessage, IEquatable<ConfigDataGuildExpeditionInfo>, IDeepCloneable<ConfigDataGuildExpeditionInfo>
{
	private static readonly MessageParser<ConfigDataGuildExpeditionInfo> _parser = new MessageParser<ConfigDataGuildExpeditionInfo>(() => new ConfigDataGuildExpeditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TitleFieldNumber = 3;

	private string Title_ = "";

	public const int DescFieldNumber = 4;

	private string Desc_ = "";

	public const int FightStartTimeFieldNumber = 5;

	private string FightStartTime_ = "";

	public const int FightEndTimeFieldNumber = 6;

	private string FightEndTime_ = "";

	public const int RewardStartTimeFieldNumber = 7;

	private string RewardStartTime_ = "";

	public const int BossStartLevelFieldNumber = 8;

	private int BossStartLevel_;

	public const int BossEndLevelFieldNumber = 9;

	private int BossEndLevel_;

	public const int BossMailTemplateIdFieldNumber = 10;

	private int BossMailTemplateId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildExpeditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildExpeditionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Title
	{
		get
		{
			return Title_;
		}
		set
		{
			Title_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Desc
	{
		get
		{
			return Desc_;
		}
		set
		{
			Desc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FightStartTime
	{
		get
		{
			return FightStartTime_;
		}
		set
		{
			FightStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FightEndTime
	{
		get
		{
			return FightEndTime_;
		}
		set
		{
			FightEndTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string RewardStartTime
	{
		get
		{
			return RewardStartTime_;
		}
		set
		{
			RewardStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BossStartLevel
	{
		get
		{
			return BossStartLevel_;
		}
		set
		{
			BossStartLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossEndLevel
	{
		get
		{
			return BossEndLevel_;
		}
		set
		{
			BossEndLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BossMailTemplateId
	{
		get
		{
			return BossMailTemplateId_;
		}
		set
		{
			BossMailTemplateId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionInfo(ConfigDataGuildExpeditionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Title_ = p1.Title_;
		Desc_ = p1.Desc_;
		FightStartTime_ = p1.FightStartTime_;
		FightEndTime_ = p1.FightEndTime_;
		RewardStartTime_ = p1.RewardStartTime_;
		BossStartLevel_ = p1.BossStartLevel_;
		BossEndLevel_ = p1.BossEndLevel_;
		BossMailTemplateId_ = p1.BossMailTemplateId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionInfo Clone()
	{
		return new ConfigDataGuildExpeditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildExpeditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildExpeditionInfo p1)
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
		if (Title != p1.Title)
		{
			return false;
		}
		if (Desc != p1.Desc)
		{
			return false;
		}
		if (FightStartTime != p1.FightStartTime)
		{
			return false;
		}
		if (FightEndTime != p1.FightEndTime)
		{
			return false;
		}
		if (RewardStartTime != p1.RewardStartTime)
		{
			return false;
		}
		if (BossStartLevel != p1.BossStartLevel)
		{
			return false;
		}
		if (BossEndLevel != p1.BossEndLevel)
		{
			return false;
		}
		if (BossMailTemplateId != p1.BossMailTemplateId)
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
		if (Title.Length != 0)
		{
			num ^= Title.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (FightStartTime.Length != 0)
		{
			num ^= FightStartTime.GetHashCode();
		}
		if (FightEndTime.Length != 0)
		{
			num ^= FightEndTime.GetHashCode();
		}
		if (RewardStartTime.Length != 0)
		{
			num ^= RewardStartTime.GetHashCode();
		}
		if (BossStartLevel != 0)
		{
			num ^= BossStartLevel.GetHashCode();
		}
		if (BossEndLevel != 0)
		{
			num ^= BossEndLevel.GetHashCode();
		}
		if (BossMailTemplateId != 0)
		{
			num ^= BossMailTemplateId.GetHashCode();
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
		if (Title.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Title);
		}
		if (Desc.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Desc);
		}
		if (FightStartTime.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(FightStartTime);
		}
		if (FightEndTime.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(FightEndTime);
		}
		if (RewardStartTime.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(RewardStartTime);
		}
		if (BossStartLevel != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BossStartLevel);
		}
		if (BossEndLevel != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(BossEndLevel);
		}
		if (BossMailTemplateId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(BossMailTemplateId);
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
		if (Title.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Title);
		}
		if (Desc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (FightStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FightStartTime);
		}
		if (FightEndTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FightEndTime);
		}
		if (RewardStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(RewardStartTime);
		}
		if (BossStartLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossStartLevel);
		}
		if (BossEndLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossEndLevel);
		}
		if (BossMailTemplateId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossMailTemplateId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildExpeditionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Title.Length != 0)
			{
				Title = p1.Title;
			}
			if (p1.Desc.Length != 0)
			{
				Desc = p1.Desc;
			}
			if (p1.FightStartTime.Length != 0)
			{
				FightStartTime = p1.FightStartTime;
			}
			if (p1.FightEndTime.Length != 0)
			{
				FightEndTime = p1.FightEndTime;
			}
			if (p1.RewardStartTime.Length != 0)
			{
				RewardStartTime = p1.RewardStartTime;
			}
			if (p1.BossStartLevel != 0)
			{
				BossStartLevel = p1.BossStartLevel;
			}
			if (p1.BossEndLevel != 0)
			{
				BossEndLevel = p1.BossEndLevel;
			}
			if (p1.BossMailTemplateId != 0)
			{
				BossMailTemplateId = p1.BossMailTemplateId;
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
				Title = string.Intern(p1.ReadString());
				break;
			case 34u:
				Desc = string.Intern(p1.ReadString());
				break;
			case 42u:
				FightStartTime = string.Intern(p1.ReadString());
				break;
			case 50u:
				FightEndTime = string.Intern(p1.ReadString());
				break;
			case 58u:
				RewardStartTime = string.Intern(p1.ReadString());
				break;
			case 64u:
				BossStartLevel = p1.ReadInt32();
				break;
			case 72u:
				BossEndLevel = p1.ReadInt32();
				break;
			case 80u:
				BossMailTemplateId = p1.ReadInt32();
				break;
			}
		}
	}
}
