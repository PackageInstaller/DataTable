using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildBattleFetterInfo : IMessage<ConfigDataGuildBattleFetterInfo>, IMessage, IEquatable<ConfigDataGuildBattleFetterInfo>, IDeepCloneable<ConfigDataGuildBattleFetterInfo>
{
	private static readonly MessageParser<ConfigDataGuildBattleFetterInfo> _parser = new MessageParser<ConfigDataGuildBattleFetterInfo>(() => new ConfigDataGuildBattleFetterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FetterAttrTypeFieldNumber = 3;

	private GuildBattleFetterAttrType FetterAttrType_;

	public const int UnlockActorCountFieldNumber = 4;

	private int UnlockActorCount_;

	public const int BattleEventTriggerIdFieldNumber = 5;

	private int BattleEventTriggerId_;

	public const int TitleStrKeyFieldNumber = 6;

	private string TitleStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 7;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildBattleFetterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildBattleFetterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GuildBattleFetterAttrType FetterAttrType
	{
		get
		{
			return FetterAttrType_;
		}
		set
		{
			FetterAttrType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockActorCount
	{
		get
		{
			return UnlockActorCount_;
		}
		set
		{
			UnlockActorCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleEventTriggerId
	{
		get
		{
			return BattleEventTriggerId_;
		}
		set
		{
			BattleEventTriggerId_ = value;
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

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleFetterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleFetterInfo(ConfigDataGuildBattleFetterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FetterAttrType_ = p1.FetterAttrType_;
		UnlockActorCount_ = p1.UnlockActorCount_;
		BattleEventTriggerId_ = p1.BattleEventTriggerId_;
		TitleStrKey_ = p1.TitleStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleFetterInfo Clone()
	{
		return new ConfigDataGuildBattleFetterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildBattleFetterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleFetterInfo p1)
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
		if (FetterAttrType != p1.FetterAttrType)
		{
			return false;
		}
		if (UnlockActorCount != p1.UnlockActorCount)
		{
			return false;
		}
		if (BattleEventTriggerId != p1.BattleEventTriggerId)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (FetterAttrType != GuildBattleFetterAttrType.GuildBattleFetterAttrType_Unknow)
		{
			num ^= FetterAttrType.GetHashCode();
		}
		if (UnlockActorCount != 0)
		{
			num ^= UnlockActorCount.GetHashCode();
		}
		if (BattleEventTriggerId != 0)
		{
			num ^= BattleEventTriggerId.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (FetterAttrType != GuildBattleFetterAttrType.GuildBattleFetterAttrType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)FetterAttrType);
		}
		if (UnlockActorCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockActorCount);
		}
		if (BattleEventTriggerId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattleEventTriggerId);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(DescriptionStrKey);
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
		if (FetterAttrType != GuildBattleFetterAttrType.GuildBattleFetterAttrType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FetterAttrType);
		}
		if (UnlockActorCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockActorCount);
		}
		if (BattleEventTriggerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleEventTriggerId);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildBattleFetterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.FetterAttrType != GuildBattleFetterAttrType.GuildBattleFetterAttrType_Unknow)
			{
				FetterAttrType = p1.FetterAttrType;
			}
			if (p1.UnlockActorCount != 0)
			{
				UnlockActorCount = p1.UnlockActorCount;
			}
			if (p1.BattleEventTriggerId != 0)
			{
				BattleEventTriggerId = p1.BattleEventTriggerId;
			}
			if (p1.TitleStrKey.Length != 0)
			{
				TitleStrKey = p1.TitleStrKey;
			}
			if (p1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = p1.DescriptionStrKey;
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
				FetterAttrType_ = (GuildBattleFetterAttrType)p1.ReadEnum();
				break;
			case 32u:
				UnlockActorCount = p1.ReadInt32();
				break;
			case 40u:
				BattleEventTriggerId = p1.ReadInt32();
				break;
			case 50u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 58u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
