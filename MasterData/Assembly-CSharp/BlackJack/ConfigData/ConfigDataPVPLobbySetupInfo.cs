using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPVPLobbySetupInfo : IMessage<ConfigDataPVPLobbySetupInfo>, IMessage, IEquatable<ConfigDataPVPLobbySetupInfo>, IDeepCloneable<ConfigDataPVPLobbySetupInfo>
{
	private static readonly MessageParser<ConfigDataPVPLobbySetupInfo> _parser = new MessageParser<ConfigDataPVPLobbySetupInfo>(() => new ConfigDataPVPLobbySetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ESTypeFieldNumber = 3;

	private EquipSeparatorType ESType_;

	public const int BattleModesFieldNumber = 4;

	private static readonly FieldCodec<PVPLobbyBattleModeType> _repeated_BattleModes_codec = FieldCodec.ForEnum(34u, (PVPLobbyBattleModeType result) => (int)result, (int result) => (PVPLobbyBattleModeType)result);

	private RepeatedField<PVPLobbyBattleModeType> BattleModes_ = CommonFields.DefaultPVPLobbyBattleModeTypes;

	public const int RoundTotalsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_RoundTotals_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> RoundTotals_ = CommonFields.DefaultInts;

	public const int RoundTimesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RoundTimes_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RoundTimes_ = CommonFields.DefaultInts;

	public const int BackupTimesFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_BackupTimes_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> BackupTimes_ = CommonFields.DefaultInts;

	public const int FormationCharsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_FormationChars_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> FormationChars_ = CommonFields.DefaultInts;

	public const int IgnoreCharMaxFieldNumber = 9;

	private int IgnoreCharMax_;

	public const int BattleSceneIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_BattleSceneIds_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> BattleSceneIds_ = CommonFields.DefaultInts;

	public const int RoomNameMaxFieldNumber = 11;

	private int RoomNameMax_;

	public const int RoomPwdMaxFieldNumber = 12;

	private int RoomPwdMax_;

	public const int RoomUserNumFieldNumber = 13;

	private int RoomUserNum_;

	public const int QueryRoomNumFieldNumber = 14;

	private int QueryRoomNum_;

	public const int StartBattleOTFieldNumber = 15;

	private int StartBattleOT_;

	public const int LobbyRefreshTimeFieldNumber = 16;

	private int LobbyRefreshTime_;

	public const int LobbyRoomAutoRefreshTimeFieldNumber = 17;

	private int LobbyRoomAutoRefreshTime_;

	public const int DefaultSettingsFieldNumber = 18;

	private static readonly FieldCodec<Settings> _repeated_DefaultSettings_codec = FieldCodec.ForMessage(146u, Settings.Parser);

	private RepeatedField<Settings> DefaultSettings_ = CommonFields.DefaultSettingss;

	public static ConfigDataPVPLobbySetupInfo Default { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPVPLobbySetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPVPLobbySetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public EquipSeparatorType ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<PVPLobbyBattleModeType> BattleModes => BattleModes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoundTotals => RoundTotals_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoundTimes => RoundTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BackupTimes => BackupTimes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationChars => FormationChars_;

	[DebuggerNonUserCode]
	public int IgnoreCharMax
	{
		get
		{
			return IgnoreCharMax_;
		}
		set
		{
			IgnoreCharMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleSceneIds => BattleSceneIds_;

	[DebuggerNonUserCode]
	public int RoomNameMax
	{
		get
		{
			return RoomNameMax_;
		}
		set
		{
			RoomNameMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomPwdMax
	{
		get
		{
			return RoomPwdMax_;
		}
		set
		{
			RoomPwdMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoomUserNum
	{
		get
		{
			return RoomUserNum_;
		}
		set
		{
			RoomUserNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int QueryRoomNum
	{
		get
		{
			return QueryRoomNum_;
		}
		set
		{
			QueryRoomNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartBattleOT
	{
		get
		{
			return StartBattleOT_;
		}
		set
		{
			StartBattleOT_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LobbyRefreshTime
	{
		get
		{
			return LobbyRefreshTime_;
		}
		set
		{
			LobbyRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LobbyRoomAutoRefreshTime
	{
		get
		{
			return LobbyRoomAutoRefreshTime_;
		}
		set
		{
			LobbyRoomAutoRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<Settings> DefaultSettings => DefaultSettings_;

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbySetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbySetupInfo(ConfigDataPVPLobbySetupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ESType_ = _1.ESType_;
		BattleModes_ = _1.BattleModes_.Clone();
		RoundTotals_ = _1.RoundTotals_.Clone();
		RoundTimes_ = _1.RoundTimes_.Clone();
		BackupTimes_ = _1.BackupTimes_.Clone();
		FormationChars_ = _1.FormationChars_.Clone();
		IgnoreCharMax_ = _1.IgnoreCharMax_;
		BattleSceneIds_ = _1.BattleSceneIds_.Clone();
		RoomNameMax_ = _1.RoomNameMax_;
		RoomPwdMax_ = _1.RoomPwdMax_;
		RoomUserNum_ = _1.RoomUserNum_;
		QueryRoomNum_ = _1.QueryRoomNum_;
		StartBattleOT_ = _1.StartBattleOT_;
		LobbyRefreshTime_ = _1.LobbyRefreshTime_;
		LobbyRoomAutoRefreshTime_ = _1.LobbyRoomAutoRefreshTime_;
		DefaultSettings_ = _1.DefaultSettings_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPVPLobbySetupInfo Clone()
	{
		return new ConfigDataPVPLobbySetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPVPLobbySetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPVPLobbySetupInfo _1)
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
		if (ESType != _1.ESType)
		{
			return false;
		}
		if (!BattleModes_.Equals(_1.BattleModes_))
		{
			return false;
		}
		if (!RoundTotals_.Equals(_1.RoundTotals_))
		{
			return false;
		}
		if (!RoundTimes_.Equals(_1.RoundTimes_))
		{
			return false;
		}
		if (!BackupTimes_.Equals(_1.BackupTimes_))
		{
			return false;
		}
		if (!FormationChars_.Equals(_1.FormationChars_))
		{
			return false;
		}
		if (IgnoreCharMax != _1.IgnoreCharMax)
		{
			return false;
		}
		if (!BattleSceneIds_.Equals(_1.BattleSceneIds_))
		{
			return false;
		}
		if (RoomNameMax != _1.RoomNameMax)
		{
			return false;
		}
		if (RoomPwdMax != _1.RoomPwdMax)
		{
			return false;
		}
		if (RoomUserNum != _1.RoomUserNum)
		{
			return false;
		}
		if (QueryRoomNum != _1.QueryRoomNum)
		{
			return false;
		}
		if (StartBattleOT != _1.StartBattleOT)
		{
			return false;
		}
		if (LobbyRefreshTime != _1.LobbyRefreshTime)
		{
			return false;
		}
		if (LobbyRoomAutoRefreshTime != _1.LobbyRoomAutoRefreshTime)
		{
			return false;
		}
		if (!DefaultSettings_.Equals(_1.DefaultSettings_))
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
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num ^= ESType.GetHashCode();
		}
		num ^= BattleModes_.GetHashCode();
		num ^= RoundTotals_.GetHashCode();
		num ^= RoundTimes_.GetHashCode();
		num ^= BackupTimes_.GetHashCode();
		num ^= FormationChars_.GetHashCode();
		if (IgnoreCharMax != 0)
		{
			num ^= IgnoreCharMax.GetHashCode();
		}
		num ^= BattleSceneIds_.GetHashCode();
		if (RoomNameMax != 0)
		{
			num ^= RoomNameMax.GetHashCode();
		}
		if (RoomPwdMax != 0)
		{
			num ^= RoomPwdMax.GetHashCode();
		}
		if (RoomUserNum != 0)
		{
			num ^= RoomUserNum.GetHashCode();
		}
		if (QueryRoomNum != 0)
		{
			num ^= QueryRoomNum.GetHashCode();
		}
		if (StartBattleOT != 0)
		{
			num ^= StartBattleOT.GetHashCode();
		}
		if (LobbyRefreshTime != 0)
		{
			num ^= LobbyRefreshTime.GetHashCode();
		}
		if (LobbyRoomAutoRefreshTime != 0)
		{
			num ^= LobbyRoomAutoRefreshTime.GetHashCode();
		}
		num ^= DefaultSettings_.GetHashCode();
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
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ESType);
		}
		BattleModes_.WriteTo(_1, _repeated_BattleModes_codec);
		RoundTotals_.WriteTo(_1, _repeated_RoundTotals_codec);
		RoundTimes_.WriteTo(_1, _repeated_RoundTimes_codec);
		BackupTimes_.WriteTo(_1, _repeated_BackupTimes_codec);
		FormationChars_.WriteTo(_1, _repeated_FormationChars_codec);
		if (IgnoreCharMax != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(IgnoreCharMax);
		}
		BattleSceneIds_.WriteTo(_1, _repeated_BattleSceneIds_codec);
		if (RoomNameMax != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(RoomNameMax);
		}
		if (RoomPwdMax != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(RoomPwdMax);
		}
		if (RoomUserNum != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(RoomUserNum);
		}
		if (QueryRoomNum != 0)
		{
			_1.WriteRawTag(112);
			_1.WriteInt32(QueryRoomNum);
		}
		if (StartBattleOT != 0)
		{
			_1.WriteRawTag(120);
			_1.WriteInt32(StartBattleOT);
		}
		if (LobbyRefreshTime != 0)
		{
			_1.WriteRawTag(128, 1);
			_1.WriteInt32(LobbyRefreshTime);
		}
		if (LobbyRoomAutoRefreshTime != 0)
		{
			_1.WriteRawTag(136, 1);
			_1.WriteInt32(LobbyRoomAutoRefreshTime);
		}
		DefaultSettings_.WriteTo(_1, _repeated_DefaultSettings_codec);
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
		if (ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ESType);
		}
		num += BattleModes_.CalculateSize(_repeated_BattleModes_codec);
		num += RoundTotals_.CalculateSize(_repeated_RoundTotals_codec);
		num += RoundTimes_.CalculateSize(_repeated_RoundTimes_codec);
		num += BackupTimes_.CalculateSize(_repeated_BackupTimes_codec);
		num += FormationChars_.CalculateSize(_repeated_FormationChars_codec);
		if (IgnoreCharMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IgnoreCharMax);
		}
		num += BattleSceneIds_.CalculateSize(_repeated_BattleSceneIds_codec);
		if (RoomNameMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomNameMax);
		}
		if (RoomPwdMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomPwdMax);
		}
		if (RoomUserNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomUserNum);
		}
		if (QueryRoomNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QueryRoomNum);
		}
		if (StartBattleOT != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartBattleOT);
		}
		if (LobbyRefreshTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LobbyRefreshTime);
		}
		if (LobbyRoomAutoRefreshTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LobbyRoomAutoRefreshTime);
		}
		num += DefaultSettings_.CalculateSize(_repeated_DefaultSettings_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPVPLobbySetupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ESType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			ESType = _1.ESType;
		}
		if (BattleModes_ == CommonFields.DefaultPVPLobbyBattleModeTypes)
		{
			BattleModes_ = CommonFields.TempPVPLobbyBattleModeTypes;
			BattleModes_.Add(_1.BattleModes_);
			if (BattleModes_.Count != 0)
			{
				CommonFields.TempPVPLobbyBattleModeTypes = new RepeatedField<PVPLobbyBattleModeType>();
			}
			else
			{
				BattleModes_ = CommonFields.DefaultPVPLobbyBattleModeTypes;
			}
		}
		else
		{
			BattleModes_.Add(_1.BattleModes_);
		}
		if (RoundTotals_ == CommonFields.DefaultInts)
		{
			RoundTotals_ = CommonFields.TempInts;
			RoundTotals_.Add(_1.RoundTotals_);
			if (RoundTotals_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RoundTotals_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RoundTotals_.Add(_1.RoundTotals_);
		}
		if (RoundTimes_ == CommonFields.DefaultInts)
		{
			RoundTimes_ = CommonFields.TempInts;
			RoundTimes_.Add(_1.RoundTimes_);
			if (RoundTimes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RoundTimes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RoundTimes_.Add(_1.RoundTimes_);
		}
		if (BackupTimes_ == CommonFields.DefaultInts)
		{
			BackupTimes_ = CommonFields.TempInts;
			BackupTimes_.Add(_1.BackupTimes_);
			if (BackupTimes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BackupTimes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BackupTimes_.Add(_1.BackupTimes_);
		}
		if (FormationChars_ == CommonFields.DefaultInts)
		{
			FormationChars_ = CommonFields.TempInts;
			FormationChars_.Add(_1.FormationChars_);
			if (FormationChars_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FormationChars_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FormationChars_.Add(_1.FormationChars_);
		}
		if (_1.IgnoreCharMax != 0)
		{
			IgnoreCharMax = _1.IgnoreCharMax;
		}
		if (BattleSceneIds_ == CommonFields.DefaultInts)
		{
			BattleSceneIds_ = CommonFields.TempInts;
			BattleSceneIds_.Add(_1.BattleSceneIds_);
			if (BattleSceneIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BattleSceneIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BattleSceneIds_.Add(_1.BattleSceneIds_);
		}
		if (_1.RoomNameMax != 0)
		{
			RoomNameMax = _1.RoomNameMax;
		}
		if (_1.RoomPwdMax != 0)
		{
			RoomPwdMax = _1.RoomPwdMax;
		}
		if (_1.RoomUserNum != 0)
		{
			RoomUserNum = _1.RoomUserNum;
		}
		if (_1.QueryRoomNum != 0)
		{
			QueryRoomNum = _1.QueryRoomNum;
		}
		if (_1.StartBattleOT != 0)
		{
			StartBattleOT = _1.StartBattleOT;
		}
		if (_1.LobbyRefreshTime != 0)
		{
			LobbyRefreshTime = _1.LobbyRefreshTime;
		}
		if (_1.LobbyRoomAutoRefreshTime != 0)
		{
			LobbyRoomAutoRefreshTime = _1.LobbyRoomAutoRefreshTime;
		}
		if (DefaultSettings_ == CommonFields.DefaultSettingss)
		{
			DefaultSettings_ = CommonFields.TempSettingss;
			DefaultSettings_.Add(_1.DefaultSettings_);
			if (DefaultSettings_.Count != 0)
			{
				CommonFields.TempSettingss = new RepeatedField<Settings>();
			}
			else
			{
				DefaultSettings_ = CommonFields.DefaultSettingss;
			}
		}
		else
		{
			DefaultSettings_.Add(_1.DefaultSettings_);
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
				ESType_ = (EquipSeparatorType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (BattleModes_ == CommonFields.DefaultPVPLobbyBattleModeTypes)
				{
					BattleModes_ = CommonFields.TempPVPLobbyBattleModeTypes;
					BattleModes_.AddEntriesFrom(_1, _repeated_BattleModes_codec);
					if (BattleModes_.Count != 0)
					{
						CommonFields.TempPVPLobbyBattleModeTypes = new RepeatedField<PVPLobbyBattleModeType>();
					}
					else
					{
						BattleModes_ = CommonFields.DefaultPVPLobbyBattleModeTypes;
					}
				}
				else
				{
					BattleModes_.AddEntriesFrom(_1, _repeated_BattleModes_codec);
				}
				break;
			case 40u:
			case 42u:
				if (RoundTotals_ == CommonFields.DefaultInts)
				{
					RoundTotals_ = CommonFields.TempInts;
					RoundTotals_.AddEntriesFrom(_1, _repeated_RoundTotals_codec);
					if (RoundTotals_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RoundTotals_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RoundTotals_.AddEntriesFrom(_1, _repeated_RoundTotals_codec);
				}
				break;
			case 48u:
			case 50u:
				if (RoundTimes_ == CommonFields.DefaultInts)
				{
					RoundTimes_ = CommonFields.TempInts;
					RoundTimes_.AddEntriesFrom(_1, _repeated_RoundTimes_codec);
					if (RoundTimes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RoundTimes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RoundTimes_.AddEntriesFrom(_1, _repeated_RoundTimes_codec);
				}
				break;
			case 56u:
			case 58u:
				if (BackupTimes_ == CommonFields.DefaultInts)
				{
					BackupTimes_ = CommonFields.TempInts;
					BackupTimes_.AddEntriesFrom(_1, _repeated_BackupTimes_codec);
					if (BackupTimes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BackupTimes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BackupTimes_.AddEntriesFrom(_1, _repeated_BackupTimes_codec);
				}
				break;
			case 64u:
			case 66u:
				if (FormationChars_ == CommonFields.DefaultInts)
				{
					FormationChars_ = CommonFields.TempInts;
					FormationChars_.AddEntriesFrom(_1, _repeated_FormationChars_codec);
					if (FormationChars_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FormationChars_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FormationChars_.AddEntriesFrom(_1, _repeated_FormationChars_codec);
				}
				break;
			case 72u:
				IgnoreCharMax = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (BattleSceneIds_ == CommonFields.DefaultInts)
				{
					BattleSceneIds_ = CommonFields.TempInts;
					BattleSceneIds_.AddEntriesFrom(_1, _repeated_BattleSceneIds_codec);
					if (BattleSceneIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BattleSceneIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BattleSceneIds_.AddEntriesFrom(_1, _repeated_BattleSceneIds_codec);
				}
				break;
			case 88u:
				RoomNameMax = _1.ReadInt32();
				break;
			case 96u:
				RoomPwdMax = _1.ReadInt32();
				break;
			case 104u:
				RoomUserNum = _1.ReadInt32();
				break;
			case 112u:
				QueryRoomNum = _1.ReadInt32();
				break;
			case 120u:
				StartBattleOT = _1.ReadInt32();
				break;
			case 128u:
				LobbyRefreshTime = _1.ReadInt32();
				break;
			case 136u:
				LobbyRoomAutoRefreshTime = _1.ReadInt32();
				break;
			case 146u:
				if (DefaultSettings_ == CommonFields.DefaultSettingss)
				{
					DefaultSettings_ = CommonFields.TempSettingss;
					DefaultSettings_.AddEntriesFrom(_1, _repeated_DefaultSettings_codec);
					if (DefaultSettings_.Count != 0)
					{
						CommonFields.TempSettingss = new RepeatedField<Settings>();
					}
					else
					{
						DefaultSettings_ = CommonFields.DefaultSettingss;
					}
				}
				else
				{
					DefaultSettings_.AddEntriesFrom(_1, _repeated_DefaultSettings_codec);
				}
				break;
			}
		}
	}
}
