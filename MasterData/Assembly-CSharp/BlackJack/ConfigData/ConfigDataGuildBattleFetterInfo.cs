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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleFetterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleFetterInfo(ConfigDataGuildBattleFetterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FetterAttrType_ = _1.FetterAttrType_;
		UnlockActorCount_ = _1.UnlockActorCount_;
		BattleEventTriggerId_ = _1.BattleEventTriggerId_;
		TitleStrKey_ = _1.TitleStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildBattleFetterInfo Clone()
	{
		return new ConfigDataGuildBattleFetterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildBattleFetterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildBattleFetterInfo _1)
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
		if (FetterAttrType != _1.FetterAttrType)
		{
			return false;
		}
		if (UnlockActorCount != _1.UnlockActorCount)
		{
			return false;
		}
		if (BattleEventTriggerId != _1.BattleEventTriggerId)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (FetterAttrType != GuildBattleFetterAttrType.GuildBattleFetterAttrType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)FetterAttrType);
		}
		if (UnlockActorCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(UnlockActorCount);
		}
		if (BattleEventTriggerId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleEventTriggerId);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataGuildBattleFetterInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.FetterAttrType != GuildBattleFetterAttrType.GuildBattleFetterAttrType_Unknow)
			{
				FetterAttrType = _1.FetterAttrType;
			}
			if (_1.UnlockActorCount != 0)
			{
				UnlockActorCount = _1.UnlockActorCount;
			}
			if (_1.BattleEventTriggerId != 0)
			{
				BattleEventTriggerId = _1.BattleEventTriggerId;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
			}
			if (_1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = _1.DescriptionStrKey;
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
				FetterAttrType_ = (GuildBattleFetterAttrType)_1.ReadEnum();
				break;
			case 32u:
				UnlockActorCount = _1.ReadInt32();
				break;
			case 40u:
				BattleEventTriggerId = _1.ReadInt32();
				break;
			case 50u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 58u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
