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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string LevelDesc => ConfigDataUtils._0024kGb(LevelDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionBossInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionBossInfo(ConfigDataGuildExpeditionBossInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterCount_ = _1.CharacterCount_;
		CondList_ = _1.CondList_.Clone();
		PlayerNumber_ = _1.PlayerNumber_;
		Fight_ = _1.Fight_;
		DropReward_ = _1.DropReward_;
		DropReward0_ = _1.DropReward0_;
		DropReward3_ = _1.DropReward3_;
		DropReward6_ = _1.DropReward6_;
		Spine_ = _1.Spine_;
		ItemIcon_ = _1.ItemIcon_;
		NameStrKey_ = _1.NameStrKey_;
		LevelDescStrKey_ = _1.LevelDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGuildExpeditionBossInfo Clone()
	{
		return new ConfigDataGuildExpeditionBossInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGuildExpeditionBossInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGuildExpeditionBossInfo _1)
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
		if (CharacterCount != _1.CharacterCount)
		{
			return false;
		}
		if (!CondList_.Equals(_1.CondList_))
		{
			return false;
		}
		if (PlayerNumber != _1.PlayerNumber)
		{
			return false;
		}
		if (Fight != _1.Fight)
		{
			return false;
		}
		if (DropReward != _1.DropReward)
		{
			return false;
		}
		if (DropReward0 != _1.DropReward0)
		{
			return false;
		}
		if (DropReward3 != _1.DropReward3)
		{
			return false;
		}
		if (DropReward6 != _1.DropReward6)
		{
			return false;
		}
		if (Spine != _1.Spine)
		{
			return false;
		}
		if (ItemIcon != _1.ItemIcon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (LevelDescStrKey != _1.LevelDescStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CharacterCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharacterCount);
		}
		CondList_.WriteTo(_1, _repeated_CondList_codec);
		if (PlayerNumber != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PlayerNumber);
		}
		if (Fight != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Fight);
		}
		if (DropReward != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DropReward);
		}
		if (DropReward0 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DropReward0);
		}
		if (DropReward3 != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(DropReward3);
		}
		if (DropReward6 != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(DropReward6);
		}
		if (Spine != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Spine);
		}
		if (ItemIcon.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(ItemIcon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (LevelDescStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(LevelDescStrKey);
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
	public void MergeFrom(ConfigDataGuildExpeditionBossInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CharacterCount != 0)
		{
			CharacterCount = _1.CharacterCount;
		}
		if (CondList_ == CommonFields.DefaultExpeditionCondInfos)
		{
			CondList_ = CommonFields.TempExpeditionCondInfos;
			CondList_.Add(_1.CondList_);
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
			CondList_.Add(_1.CondList_);
		}
		if (_1.PlayerNumber != 0)
		{
			PlayerNumber = _1.PlayerNumber;
		}
		if (_1.Fight != 0)
		{
			Fight = _1.Fight;
		}
		if (_1.DropReward != 0)
		{
			DropReward = _1.DropReward;
		}
		if (_1.DropReward0 != 0)
		{
			DropReward0 = _1.DropReward0;
		}
		if (_1.DropReward3 != 0)
		{
			DropReward3 = _1.DropReward3;
		}
		if (_1.DropReward6 != 0)
		{
			DropReward6 = _1.DropReward6;
		}
		if (_1.Spine != 0)
		{
			Spine = _1.Spine;
		}
		if (_1.ItemIcon.Length != 0)
		{
			ItemIcon = _1.ItemIcon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.LevelDescStrKey.Length != 0)
		{
			LevelDescStrKey = _1.LevelDescStrKey;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				CharacterCount = _1.ReadInt32();
				break;
			case 34u:
				if (CondList_ == CommonFields.DefaultExpeditionCondInfos)
				{
					CondList_ = CommonFields.TempExpeditionCondInfos;
					CondList_.AddEntriesFrom(_1, _repeated_CondList_codec);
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
					CondList_.AddEntriesFrom(_1, _repeated_CondList_codec);
				}
				break;
			case 40u:
				PlayerNumber = _1.ReadInt32();
				break;
			case 48u:
				Fight = _1.ReadInt32();
				break;
			case 56u:
				DropReward = _1.ReadInt32();
				break;
			case 64u:
				DropReward0 = _1.ReadInt32();
				break;
			case 72u:
				DropReward3 = _1.ReadInt32();
				break;
			case 80u:
				DropReward6 = _1.ReadInt32();
				break;
			case 88u:
				Spine = _1.ReadInt32();
				break;
			case 98u:
				ItemIcon = string.Intern(_1.ReadString());
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				LevelDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
