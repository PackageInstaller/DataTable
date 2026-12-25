using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateBattleEventInfo : IMessage<ConfigDataTearlessGateBattleEventInfo>, IMessage, IEquatable<ConfigDataTearlessGateBattleEventInfo>, IDeepCloneable<ConfigDataTearlessGateBattleEventInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateBattleEventInfo> _parser = new MessageParser<ConfigDataTearlessGateBattleEventInfo>(() => new ConfigDataTearlessGateBattleEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int MonsterTypeFieldNumber = 4;

	private TearlessGateMonsterType MonsterType_;

	public const int ActSignFieldNumber = 5;

	private ActorSign ActSign_;

	public const int MonsterHpFieldNumber = 6;

	private int MonsterHp_;

	public const int DropIdFieldNumber = 7;

	private int DropId_;

	public const int BufsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Bufs_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Bufs_ = CommonFields.DefaultInts;

	public const int IsFromEventFieldNumber = 9;

	private bool IsFromEvent_;

	public const int SignIconFieldNumber = 10;

	private string SignIcon_ = "";

	public const int HpDisplayYOffsetFieldNumber = 11;

	private int HpDisplayYOffset_;

	public const int ScoreFieldNumber = 12;

	private int Score_;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 14;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateBattleEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateBattleEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateMonsterType MonsterType
	{
		get
		{
			return MonsterType_;
		}
		set
		{
			MonsterType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActorSign ActSign
	{
		get
		{
			return ActSign_;
		}
		set
		{
			ActSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterHp
	{
		get
		{
			return MonsterHp_;
		}
		set
		{
			MonsterHp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Bufs => Bufs_;

	[DebuggerNonUserCode]
	public bool IsFromEvent
	{
		get
		{
			return IsFromEvent_;
		}
		set
		{
			IsFromEvent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SignIcon
	{
		get
		{
			return SignIcon_;
		}
		set
		{
			SignIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int HpDisplayYOffset
	{
		get
		{
			return HpDisplayYOffset_;
		}
		set
		{
			HpDisplayYOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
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
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Attributes => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBattleEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBattleEventInfo(ConfigDataTearlessGateBattleEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneId_ = p1.BattleSceneId_;
		MonsterType_ = p1.MonsterType_;
		ActSign_ = p1.ActSign_;
		MonsterHp_ = p1.MonsterHp_;
		DropId_ = p1.DropId_;
		Bufs_ = p1.Bufs_.Clone();
		IsFromEvent_ = p1.IsFromEvent_;
		SignIcon_ = p1.SignIcon_;
		HpDisplayYOffset_ = p1.HpDisplayYOffset_;
		Score_ = p1.Score_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateBattleEventInfo Clone()
	{
		return new ConfigDataTearlessGateBattleEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateBattleEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateBattleEventInfo p1)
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
		if (BattleSceneId != p1.BattleSceneId)
		{
			return false;
		}
		if (MonsterType != p1.MonsterType)
		{
			return false;
		}
		if (ActSign != p1.ActSign)
		{
			return false;
		}
		if (MonsterHp != p1.MonsterHp)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (!Bufs_.Equals(p1.Bufs_))
		{
			return false;
		}
		if (IsFromEvent != p1.IsFromEvent)
		{
			return false;
		}
		if (SignIcon != p1.SignIcon)
		{
			return false;
		}
		if (HpDisplayYOffset != p1.HpDisplayYOffset)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Invalid)
		{
			num ^= MonsterType.GetHashCode();
		}
		if (ActSign != ActorSign.ActorSign_Unknow)
		{
			num ^= ActSign.GetHashCode();
		}
		if (MonsterHp != 0)
		{
			num ^= MonsterHp.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		num ^= Bufs_.GetHashCode();
		if (IsFromEvent)
		{
			num ^= IsFromEvent.GetHashCode();
		}
		if (SignIcon.Length != 0)
		{
			num ^= SignIcon.GetHashCode();
		}
		if (HpDisplayYOffset != 0)
		{
			num ^= HpDisplayYOffset.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (BattleSceneId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSceneId);
		}
		if (MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Invalid)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)MonsterType);
		}
		if (ActSign != ActorSign.ActorSign_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ActSign);
		}
		if (MonsterHp != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(MonsterHp);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DropId);
		}
		Bufs_.WriteTo(p1, _repeated_Bufs_codec);
		if (IsFromEvent)
		{
			p1.WriteRawTag(72);
			p1.WriteBool(IsFromEvent);
		}
		if (SignIcon.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(SignIcon);
		}
		if (HpDisplayYOffset != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(HpDisplayYOffset);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(Score);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DescStrKey);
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
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MonsterType);
		}
		if (ActSign != ActorSign.ActorSign_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActSign);
		}
		if (MonsterHp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterHp);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		num += Bufs_.CalculateSize(_repeated_Bufs_codec);
		if (IsFromEvent)
		{
			num += 2;
		}
		if (SignIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SignIcon);
		}
		if (HpDisplayYOffset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HpDisplayYOffset);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateBattleEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BattleSceneId != 0)
		{
			BattleSceneId = p1.BattleSceneId;
		}
		if (p1.MonsterType != TearlessGateMonsterType.TearlessGateMonsterType_Invalid)
		{
			MonsterType = p1.MonsterType;
		}
		if (p1.ActSign != ActorSign.ActorSign_Unknow)
		{
			ActSign = p1.ActSign;
		}
		if (p1.MonsterHp != 0)
		{
			MonsterHp = p1.MonsterHp;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (Bufs_ == CommonFields.DefaultInts)
		{
			Bufs_ = CommonFields.TempInts;
			Bufs_.Add(p1.Bufs_);
			if (Bufs_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Bufs_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Bufs_.Add(p1.Bufs_);
		}
		if (p1.IsFromEvent)
		{
			IsFromEvent = p1.IsFromEvent;
		}
		if (p1.SignIcon.Length != 0)
		{
			SignIcon = p1.SignIcon;
		}
		if (p1.HpDisplayYOffset != 0)
		{
			HpDisplayYOffset = p1.HpDisplayYOffset;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
				BattleSceneId = p1.ReadInt32();
				break;
			case 32u:
				MonsterType_ = (TearlessGateMonsterType)p1.ReadEnum();
				break;
			case 40u:
				ActSign_ = (ActorSign)p1.ReadEnum();
				break;
			case 48u:
				MonsterHp = p1.ReadInt32();
				break;
			case 56u:
				DropId = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (Bufs_ == CommonFields.DefaultInts)
				{
					Bufs_ = CommonFields.TempInts;
					Bufs_.AddEntriesFrom(p1, _repeated_Bufs_codec);
					if (Bufs_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Bufs_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Bufs_.AddEntriesFrom(p1, _repeated_Bufs_codec);
				}
				break;
			case 72u:
				IsFromEvent = p1.ReadBool();
				break;
			case 82u:
				SignIcon = string.Intern(p1.ReadString());
				break;
			case 88u:
				HpDisplayYOffset = p1.ReadInt32();
				break;
			case 96u:
				Score = p1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
