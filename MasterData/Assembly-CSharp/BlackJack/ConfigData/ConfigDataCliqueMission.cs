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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Des => ConfigDataUtils._0024MGb(DesStrKey);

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

	public string Clue => ConfigDataUtils._0024MGb(ClueStrKey);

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

	public string Tips => ConfigDataUtils._0024MGb(TipsStrKey);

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
	public ConfigDataCliqueMission(ConfigDataCliqueMission _1)
		: this()
	{
		ID_ = _1.ID_;
		ActorId_ = _1.ActorId_;
		CliqueId_ = _1.CliqueId_;
		Icon_ = _1.Icon_;
		ShowType_ = _1.ShowType_;
		UnLockCondition_ = _1.UnLockCondition_.Clone();
		MissionType_ = _1.MissionType_.Clone();
		Reward_ = _1.Reward_;
		ClueDlg_ = _1.ClueDlg_;
		LockDlg_ = _1.LockDlg_;
		MissionDlg_ = _1.MissionDlg_;
		NameStrKey_ = _1.NameStrKey_;
		DesStrKey_ = _1.DesStrKey_;
		ClueStrKey_ = _1.ClueStrKey_;
		TipsStrKey_ = _1.TipsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueMission Clone()
	{
		return new ConfigDataCliqueMission(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueMission);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueMission _1)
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
		if (ActorId != _1.ActorId)
		{
			return false;
		}
		if (CliqueId != _1.CliqueId)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (ShowType != _1.ShowType)
		{
			return false;
		}
		if (!UnLockCondition_.Equals(_1.UnLockCondition_))
		{
			return false;
		}
		if (!MissionType_.Equals(_1.MissionType_))
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (ClueDlg != _1.ClueDlg)
		{
			return false;
		}
		if (LockDlg != _1.LockDlg)
		{
			return false;
		}
		if (MissionDlg != _1.MissionDlg)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DesStrKey != _1.DesStrKey)
		{
			return false;
		}
		if (ClueStrKey != _1.ClueStrKey)
		{
			return false;
		}
		if (TipsStrKey != _1.TipsStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (ActorId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActorId);
		}
		if (CliqueId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CliqueId);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(Icon);
		}
		if (ShowType != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ShowType);
		}
		UnLockCondition_.WriteTo(_1, _repeated_UnLockCondition_codec);
		MissionType_.WriteTo(_1, _repeated_MissionType_codec);
		if (Reward != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Reward);
		}
		if (ClueDlg != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(ClueDlg);
		}
		if (LockDlg != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(LockDlg);
		}
		if (MissionDlg != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(MissionDlg);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
		}
		if (DesStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(DesStrKey);
		}
		if (ClueStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ClueStrKey);
		}
		if (TipsStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(TipsStrKey);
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
	public void MergeFrom(ConfigDataCliqueMission _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActorId != 0)
		{
			ActorId = _1.ActorId;
		}
		if (_1.CliqueId != 0)
		{
			CliqueId = _1.CliqueId;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.ShowType != 0)
		{
			ShowType = _1.ShowType;
		}
		if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
		{
			UnLockCondition_ = CommonFields.TempConditionInfos;
			UnLockCondition_.Add(_1.UnLockCondition_);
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
			UnLockCondition_.Add(_1.UnLockCondition_);
		}
		if (MissionType_ == CommonFields.DefaultCliqueMissionTypeInfos)
		{
			MissionType_ = CommonFields.TempCliqueMissionTypeInfos;
			MissionType_.Add(_1.MissionType_);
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
			MissionType_.Add(_1.MissionType_);
		}
		if (_1.Reward != 0)
		{
			Reward = _1.Reward;
		}
		if (_1.ClueDlg != 0)
		{
			ClueDlg = _1.ClueDlg;
		}
		if (_1.LockDlg != 0)
		{
			LockDlg = _1.LockDlg;
		}
		if (_1.MissionDlg != 0)
		{
			MissionDlg = _1.MissionDlg;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DesStrKey.Length != 0)
		{
			DesStrKey = _1.DesStrKey;
		}
		if (_1.ClueStrKey.Length != 0)
		{
			ClueStrKey = _1.ClueStrKey;
		}
		if (_1.TipsStrKey.Length != 0)
		{
			TipsStrKey = _1.TipsStrKey;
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
				ActorId = _1.ReadInt32();
				break;
			case 32u:
				CliqueId = _1.ReadInt32();
				break;
			case 42u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 48u:
				ShowType = _1.ReadInt32();
				break;
			case 58u:
				if (UnLockCondition_ == CommonFields.DefaultConditionInfos)
				{
					UnLockCondition_ = CommonFields.TempConditionInfos;
					UnLockCondition_.AddEntriesFrom(_1, _repeated_UnLockCondition_codec);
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
					UnLockCondition_.AddEntriesFrom(_1, _repeated_UnLockCondition_codec);
				}
				break;
			case 66u:
				if (MissionType_ == CommonFields.DefaultCliqueMissionTypeInfos)
				{
					MissionType_ = CommonFields.TempCliqueMissionTypeInfos;
					MissionType_.AddEntriesFrom(_1, _repeated_MissionType_codec);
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
					MissionType_.AddEntriesFrom(_1, _repeated_MissionType_codec);
				}
				break;
			case 72u:
				Reward = _1.ReadInt32();
				break;
			case 80u:
				ClueDlg = _1.ReadInt32();
				break;
			case 88u:
				LockDlg = _1.ReadInt32();
				break;
			case 96u:
				MissionDlg = _1.ReadInt32();
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 114u:
				DesStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				ClueStrKey = string.Intern(_1.ReadString());
				break;
			case 130u:
				TipsStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
