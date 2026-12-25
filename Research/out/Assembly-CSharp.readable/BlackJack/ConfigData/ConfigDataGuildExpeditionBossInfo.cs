using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGuildExpeditionBossInfo : IMessage<ConfigDataGuildExpeditionBossInfo>, IMessage, IEquatable<ConfigDataGuildExpeditionBossInfo>, IDeepCloneable<ConfigDataGuildExpeditionBossInfo>
{
	private static readonly MessageParser<ConfigDataGuildExpeditionBossInfo> _parser = new MessageParser<ConfigDataGuildExpeditionBossInfo>(() => new ConfigDataGuildExpeditionBossInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterCountFieldNumber = 3;

	private int CharacterCount_;

	public const int CondListFieldNumber = 4;

	private static readonly FieldCodec<ExpeditionCondInfo> _repeated_CondList_codec = FieldCodec.ForMessage(34u, ExpeditionCondInfo.Parser);

	private RepeatedField<ExpeditionCondInfo> CondList_ = CommonFields.DefaultExpeditionCondInfos;

	public const int PlayerNumberFieldNumber = 5;

	private int PlayerNumber_;

	public const int FightFieldNumber = 6;

	private int Fight_;

	public const int DropRewardFieldNumber = 7;

	private int DropReward_;

	public const int DropReward0FieldNumber = 8;

	private int DropReward0_;

	public const int DropReward3FieldNumber = 9;

	private int DropReward3_;

	public const int DropReward6FieldNumber = 10;

	private int DropReward6_;

	public const int SpineFieldNumber = 11;

	private int Spine_;

	public const int ItemIconFieldNumber = 12;

	private string ItemIcon_ = "";

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int LevelDescStrKeyFieldNumber = 14;

	private string LevelDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGuildExpeditionBossInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGuildExpeditionBossInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharacterCount
	{
		get
		{
			return CharacterCount_;
		}
		set
		{
			CharacterCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ExpeditionCondInfo> CondList => CondList_;

	[DebuggerNonUserCode]
	public int PlayerNumber
	{
		get
		{
			return PlayerNumber_;
		}
		set
		{
			PlayerNumber_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Fight
	{
		get
		{
			return Fight_;
		}
		set
		{
			Fight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropReward
	{
		get
		{
			return DropReward_;
		}
		set
		{
			DropReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropReward0
	{
		get
		{
			return DropReward0_;
		}
		set
		{
			DropReward0_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropReward3
	{
		get
		{
			return DropReward3_;
		}
		set
		{
			DropReward3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropReward6
	{
		get
		{
			return DropReward6_;
		}
		set
		{
			DropReward6_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Spine
	{
		get
		{
			return Spine_;
		}
		set
		{
			Spine_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ItemIcon
	{
		get
		{
			return ItemIcon_;
		}
		set
		{
			ItemIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string LevelDescStrKey
	{
		get
		{
			return LevelDescStrKey_;
		}
		set
		{
			LevelDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string LevelDesc => ConfigDataUtils._0024Shb(LevelDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionBossInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionBossInfo(ConfigDataGuildExpeditionBossInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterCount_ = p1.CharacterCount_;
		CondList_ = p1.CondList_.Clone();
		PlayerNumber_ = p1.PlayerNumber_;
		Fight_ = p1.Fight_;
		DropReward_ = p1.DropReward_;
		DropReward0_ = p1.DropReward0_;
		DropReward3_ = p1.DropReward3_;
		DropReward6_ = p1.DropReward6_;
		Spine_ = p1.Spine_;
		ItemIcon_ = p1.ItemIcon_;
		NameStrKey_ = p1.NameStrKey_;
		LevelDescStrKey_ = p1.LevelDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionBossInfo Clone()
	{
		return new ConfigDataGuildExpeditionBossInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGuildExpeditionBossInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildExpeditionBossInfo p1)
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
		if (CharacterCount != p1.CharacterCount)
		{
			return false;
		}
		if (!CondList_.Equals(p1.CondList_))
		{
			return false;
		}
		if (PlayerNumber != p1.PlayerNumber)
		{
			return false;
		}
		if (Fight != p1.Fight)
		{
			return false;
		}
		if (DropReward != p1.DropReward)
		{
			return false;
		}
		if (DropReward0 != p1.DropReward0)
		{
			return false;
		}
		if (DropReward3 != p1.DropReward3)
		{
			return false;
		}
		if (DropReward6 != p1.DropReward6)
		{
			return false;
		}
		if (Spine != p1.Spine)
		{
			return false;
		}
		if (ItemIcon != p1.ItemIcon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (LevelDescStrKey != p1.LevelDescStrKey)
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
		if (CharacterCount != 0)
		{
			num ^= CharacterCount.GetHashCode();
		}
		num ^= CondList_.GetHashCode();
		if (PlayerNumber != 0)
		{
			num ^= PlayerNumber.GetHashCode();
		}
		if (Fight != 0)
		{
			num ^= Fight.GetHashCode();
		}
		if (DropReward != 0)
		{
			num ^= DropReward.GetHashCode();
		}
		if (DropReward0 != 0)
		{
			num ^= DropReward0.GetHashCode();
		}
		if (DropReward3 != 0)
		{
			num ^= DropReward3.GetHashCode();
		}
		if (DropReward6 != 0)
		{
			num ^= DropReward6.GetHashCode();
		}
		if (Spine != 0)
		{
			num ^= Spine.GetHashCode();
		}
		if (ItemIcon.Length != 0)
		{
			num ^= ItemIcon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (LevelDescStrKey.Length != 0)
		{
			num ^= LevelDescStrKey.GetHashCode();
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
		if (CharacterCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharacterCount);
		}
		CondList_.WriteTo(p1, _repeated_CondList_codec);
		if (PlayerNumber != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PlayerNumber);
		}
		if (Fight != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Fight);
		}
		if (DropReward != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DropReward);
		}
		if (DropReward0 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DropReward0);
		}
		if (DropReward3 != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(DropReward3);
		}
		if (DropReward6 != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DropReward6);
		}
		if (Spine != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Spine);
		}
		if (ItemIcon.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(ItemIcon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (LevelDescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(LevelDescStrKey);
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
		if (CharacterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharacterCount);
		}
		num += CondList_.CalculateSize(_repeated_CondList_codec);
		if (PlayerNumber != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerNumber);
		}
		if (Fight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fight);
		}
		if (DropReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward);
		}
		if (DropReward0 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward0);
		}
		if (DropReward3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward3);
		}
		if (DropReward6 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropReward6);
		}
		if (Spine != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Spine);
		}
		if (ItemIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ItemIcon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (LevelDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LevelDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGuildExpeditionBossInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharacterCount != 0)
		{
			CharacterCount = p1.CharacterCount;
		}
		if (CondList_ == CommonFields.DefaultExpeditionCondInfos)
		{
			CondList_ = CommonFields.TempExpeditionCondInfos;
			CondList_.Add(p1.CondList_);
			if (CondList_.Count != 0)
			{
				CommonFields.TempExpeditionCondInfos = new RepeatedField<ExpeditionCondInfo>();
			}
			else
			{
				CondList_ = CommonFields.DefaultExpeditionCondInfos;
			}
		}
		else
		{
			CondList_.Add(p1.CondList_);
		}
		if (p1.PlayerNumber != 0)
		{
			PlayerNumber = p1.PlayerNumber;
		}
		if (p1.Fight != 0)
		{
			Fight = p1.Fight;
		}
		if (p1.DropReward != 0)
		{
			DropReward = p1.DropReward;
		}
		if (p1.DropReward0 != 0)
		{
			DropReward0 = p1.DropReward0;
		}
		if (p1.DropReward3 != 0)
		{
			DropReward3 = p1.DropReward3;
		}
		if (p1.DropReward6 != 0)
		{
			DropReward6 = p1.DropReward6;
		}
		if (p1.Spine != 0)
		{
			Spine = p1.Spine;
		}
		if (p1.ItemIcon.Length != 0)
		{
			ItemIcon = p1.ItemIcon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.LevelDescStrKey.Length != 0)
		{
			LevelDescStrKey = p1.LevelDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				CharacterCount = p1.ReadInt32();
				break;
			case 34u:
				if (CondList_ == CommonFields.DefaultExpeditionCondInfos)
				{
					CondList_ = CommonFields.TempExpeditionCondInfos;
					CondList_.AddEntriesFrom(p1, _repeated_CondList_codec);
					if (CondList_.Count != 0)
					{
						CommonFields.TempExpeditionCondInfos = new RepeatedField<ExpeditionCondInfo>();
					}
					else
					{
						CondList_ = CommonFields.DefaultExpeditionCondInfos;
					}
				}
				else
				{
					CondList_.AddEntriesFrom(p1, _repeated_CondList_codec);
				}
				break;
			case 40u:
				PlayerNumber = p1.ReadInt32();
				break;
			case 48u:
				Fight = p1.ReadInt32();
				break;
			case 56u:
				DropReward = p1.ReadInt32();
				break;
			case 64u:
				DropReward0 = p1.ReadInt32();
				break;
			case 72u:
				DropReward3 = p1.ReadInt32();
				break;
			case 80u:
				DropReward6 = p1.ReadInt32();
				break;
			case 88u:
				Spine = p1.ReadInt32();
				break;
			case 98u:
				ItemIcon = string.Intern(p1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				LevelDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
