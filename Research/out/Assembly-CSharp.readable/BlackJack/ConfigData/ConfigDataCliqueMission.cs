using System;
using System.Diagnostics;
using System.Linq;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueMission : IMessage<ConfigDataCliqueMission>, IMessage, IEquatable<ConfigDataCliqueMission>, IDeepCloneable<ConfigDataCliqueMission>
{
	private static readonly MessageParser<ConfigDataCliqueMission> _parser = new MessageParser<ConfigDataCliqueMission>(() => new ConfigDataCliqueMission());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActorIdFieldNumber = 3;

	private int ActorId_;

	public const int CliqueIdFieldNumber = 4;

	private int CliqueId_;

	public const int IconFieldNumber = 5;

	private string Icon_ = "";

	public const int ShowTypeFieldNumber = 6;

	private int ShowType_;

	public const int UnLockConditionFieldNumber = 7;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnLockCondition_codec = FieldCodec.ForMessage(58u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnLockCondition_ = CommonFields.DefaultConditionInfos;

	public const int MissionTypeFieldNumber = 8;

	private static readonly FieldCodec<CliqueMissionTypeInfo> _repeated_MissionType_codec = FieldCodec.ForMessage(66u, CliqueMissionTypeInfo.Parser);

	private RepeatedField<CliqueMissionTypeInfo> MissionType_ = CommonFields.DefaultCliqueMissionTypeInfos;

	public const int RewardFieldNumber = 9;

	private int Reward_;

	public const int ClueDlgFieldNumber = 10;

	private int ClueDlg_;

	public const int LockDlgFieldNumber = 11;

	private int LockDlg_;

	public const int MissionDlgFieldNumber = 12;

	private int MissionDlg_;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	public const int DesStrKeyFieldNumber = 14;

	private string DesStrKey_ = "";

	public const int ClueStrKeyFieldNumber = 15;

	private string ClueStrKey_ = "";

	public const int TipsStrKeyFieldNumber = 16;

	private string TipsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueMission> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueMissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActorId
	{
		get
		{
			return ActorId_;
		}
		set
		{
			ActorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CliqueId
	{
		get
		{
			return CliqueId_;
		}
		set
		{
			CliqueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int ShowType
	{
		get
		{
			return ShowType_;
		}
		set
		{
			ShowType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnLockCondition => UnLockCondition_;

	[DebuggerNonUserCode]
	public RepeatedField<CliqueMissionTypeInfo> MissionType => MissionType_;

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClueDlg
	{
		get
		{
			return ClueDlg_;
		}
		set
		{
			ClueDlg_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LockDlg
	{
		get
		{
			return LockDlg_;
		}
		set
		{
			LockDlg_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionDlg
	{
		get
		{
			return MissionDlg_;
		}
		set
		{
			MissionDlg_ = value;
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
	public string DesStrKey
	{
		get
		{
			return DesStrKey_;
		}
		set
		{
			DesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Des => ConfigDataUtils._0024Shb(DesStrKey);

	[DebuggerNonUserCode]
	public string ClueStrKey
	{
		get
		{
			return ClueStrKey_;
		}
		set
		{
			ClueStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Clue => ConfigDataUtils._0024Shb(ClueStrKey);

	[DebuggerNonUserCode]
	public string TipsStrKey
	{
		get
		{
			return TipsStrKey_;
		}
		set
		{
			TipsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Tips => ConfigDataUtils._0024Shb(TipsStrKey);

	public bool IsSecretMission()
	{
		CliqueMissionType condType = MissionType.First().CondType;
		if (condType != CliqueMissionType.CliqueMissionType_CreateLife)
		{
			return condType == CliqueMissionType.CliqueMissionType_SpiritLight;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueMission()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueMission(ConfigDataCliqueMission p1)
		: this()
	{
		ID_ = p1.ID_;
		ActorId_ = p1.ActorId_;
		CliqueId_ = p1.CliqueId_;
		Icon_ = p1.Icon_;
		ShowType_ = p1.ShowType_;
		UnLockCondition_ = p1.UnLockCondition_.Clone();
		MissionType_ = p1.MissionType_.Clone();
		Reward_ = p1.Reward_;
		ClueDlg_ = p1.ClueDlg_;
		LockDlg_ = p1.LockDlg_;
		MissionDlg_ = p1.MissionDlg_;
		NameStrKey_ = p1.NameStrKey_;
		DesStrKey_ = p1.DesStrKey_;
		ClueStrKey_ = p1.ClueStrKey_;
		TipsStrKey_ = p1.TipsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueMission Clone()
	{
		return new ConfigDataCliqueMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCliqueMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueMission p1)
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
		if (ActorId != p1.ActorId)
		{
			return false;
		}
		if (CliqueId != p1.CliqueId)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (ShowType != p1.ShowType)
		{
			return false;
		}
		if (!UnLockCondition_.Equals(p1.UnLockCondition_))
		{
			return false;
		}
		if (!MissionType_.Equals(p1.MissionType_))
		{
			return false;
		}
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (ClueDlg != p1.ClueDlg)
		{
			return false;
		}
		if (LockDlg != p1.LockDlg)
		{
			return false;
		}
		if (MissionDlg != p1.MissionDlg)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DesStrKey != p1.DesStrKey)
		{
			return false;
		}
		if (ClueStrKey != p1.ClueStrKey)
		{
			return false;
		}
		if (TipsStrKey != p1.TipsStrKey)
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
		if (ActorId != 0)
		{
			num ^= ActorId.GetHashCode();
		}
		if (CliqueId != 0)
		{
			num ^= CliqueId.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (ShowType != 0)
		{
			num ^= ShowType.GetHashCode();
		}
		num ^= UnLockCondition_.GetHashCode();
		num ^= MissionType_.GetHashCode();
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (ClueDlg != 0)
		{
			num ^= ClueDlg.GetHashCode();
		}
		if (LockDlg != 0)
		{
			num ^= LockDlg.GetHashCode();
		}
		if (MissionDlg != 0)
		{
			num ^= MissionDlg.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DesStrKey.Length != 0)
		{
			num ^= DesStrKey.GetHashCode();
		}
		if (ClueStrKey.Length != 0)
		{
			num ^= ClueStrKey.GetHashCode();
		}
		if (TipsStrKey.Length != 0)
		{
			num ^= TipsStrKey.GetHashCode();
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
		if (ActorId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActorId);
		}
		if (CliqueId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CliqueId);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Icon);
		}
		if (ShowType != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ShowType);
		}
		UnLockCondition_.WriteTo(p1, _repeated_UnLockCondition_codec);
		MissionType_.WriteTo(p1, _repeated_MissionType_codec);
		if (Reward != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Reward);
		}
		if (ClueDlg != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(ClueDlg);
		}
		if (LockDlg != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(LockDlg);
		}
		if (MissionDlg != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(MissionDlg);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
			p1.WriteString(NameStrKey);
		}
		if (DesStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(DesStrKey);
		}
		if (ClueStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(ClueStrKey);
		}
		if (TipsStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(TipsStrKey);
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
		if (ActorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorId);
		}
		if (CliqueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueId);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (ShowType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowType);
		}
		num += UnLockCondition_.CalculateSize(_repeated_UnLockCondition_codec);
		num += MissionType_.CalculateSize(_repeated_MissionType_codec);
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (ClueDlg != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClueDlg);
		}
		if (LockDlg != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LockDlg);
		}
		if (MissionDlg != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionDlg);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DesStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DesStrKey);
		}
		if (ClueStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClueStrKey);
		}
		if (TipsStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TipsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueMission p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActorId != 0)
		{
			ActorId = p1.ActorId;
		}
		if (p1.CliqueId != 0)
		{
			CliqueId = p1.CliqueId;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.ShowType != 0)
		{
			ShowType = p1.ShowType;
		}
		if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnLockCondition_ = CommonFields.TempConditionInfos;
			UnLockCondition_.Add(p1.UnLockCondition_);
			if (UnLockCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnLockCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnLockCondition_.Add(p1.UnLockCondition_);
		}
		if (MissionType_ == CommonFields.DefaultCliqueMissionTypeInfos)
		{
			MissionType_ = CommonFields.TempCliqueMissionTypeInfos;
			MissionType_.Add(p1.MissionType_);
			if (MissionType_.Count != 0)
			{
				CommonFields.TempCliqueMissionTypeInfos = new RepeatedField<CliqueMissionTypeInfo>();
			}
			else
			{
				MissionType_ = CommonFields.DefaultCliqueMissionTypeInfos;
			}
		}
		else
		{
			MissionType_.Add(p1.MissionType_);
		}
		if (p1.Reward != 0)
		{
			Reward = p1.Reward;
		}
		if (p1.ClueDlg != 0)
		{
			ClueDlg = p1.ClueDlg;
		}
		if (p1.LockDlg != 0)
		{
			LockDlg = p1.LockDlg;
		}
		if (p1.MissionDlg != 0)
		{
			MissionDlg = p1.MissionDlg;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DesStrKey.Length != 0)
		{
			DesStrKey = p1.DesStrKey;
		}
		if (p1.ClueStrKey.Length != 0)
		{
			ClueStrKey = p1.ClueStrKey;
		}
		if (p1.TipsStrKey.Length != 0)
		{
			TipsStrKey = p1.TipsStrKey;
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
				ActorId = p1.ReadInt32();
				break;
			case 32u:
				CliqueId = p1.ReadInt32();
				break;
			case 42u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 48u:
				ShowType = p1.ReadInt32();
				break;
			case 58u:
				if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnLockCondition_ = CommonFields.TempConditionInfos;
					UnLockCondition_.AddEntriesFrom(p1, _repeated_UnLockCondition_codec);
					if (UnLockCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnLockCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnLockCondition_.AddEntriesFrom(p1, _repeated_UnLockCondition_codec);
				}
				break;
			case 66u:
				if (MissionType_ == CommonFields.DefaultCliqueMissionTypeInfos)
				{
					MissionType_ = CommonFields.TempCliqueMissionTypeInfos;
					MissionType_.AddEntriesFrom(p1, _repeated_MissionType_codec);
					if (MissionType_.Count != 0)
					{
						CommonFields.TempCliqueMissionTypeInfos = new RepeatedField<CliqueMissionTypeInfo>();
					}
					else
					{
						MissionType_ = CommonFields.DefaultCliqueMissionTypeInfos;
					}
				}
				else
				{
					MissionType_.AddEntriesFrom(p1, _repeated_MissionType_codec);
				}
				break;
			case 72u:
				Reward = p1.ReadInt32();
				break;
			case 80u:
				ClueDlg = p1.ReadInt32();
				break;
			case 88u:
				LockDlg = p1.ReadInt32();
				break;
			case 96u:
				MissionDlg = p1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 114u:
				DesStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				ClueStrKey = string.Intern(p1.ReadString());
				break;
			case 130u:
				TipsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
