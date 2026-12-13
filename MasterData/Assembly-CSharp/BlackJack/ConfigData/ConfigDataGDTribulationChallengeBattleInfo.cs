using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationChallengeBattleInfo : IMessage<ConfigDataGDTribulationChallengeBattleInfo>, IMessage, IEquatable<ConfigDataGDTribulationChallengeBattleInfo>, IDeepCloneable<ConfigDataGDTribulationChallengeBattleInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationChallengeBattleInfo> _parser = new MessageParser<ConfigDataGDTribulationChallengeBattleInfo>(() => new ConfigDataGDTribulationChallengeBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSceneIDSFieldNumber = 3;

	private static readonly FieldCodec<GDChallengeLevelInfo> _repeated_BattleSceneIDS_codec = FieldCodec.ForMessage(26u, GDChallengeLevelInfo.Parser);

	private RepeatedField<GDChallengeLevelInfo> BattleSceneIDS_ = CommonFields.DefaultGDChallengeLevelInfos;

	public const int LimitTreasureInfoFieldNumber = 4;

	private static readonly FieldCodec<LimitTreasureInfo> _repeated_LimitTreasureInfo_codec = FieldCodec.ForMessage(34u, BlackJack.ConfigData.LimitTreasureInfo.Parser);

	private RepeatedField<LimitTreasureInfo> LimitTreasureInfo_ = CommonFields.DefaultLimitTreasureInfos;

	public const int MapDescResPathFieldNumber = 5;

	private string MapDescResPath_ = "";

	public const int CricleResPathFieldNumber = 6;

	private string CricleResPath_ = "";

	public const int BattleRecordNumFieldNumber = 7;

	private int BattleRecordNum_;

	public const int DeforeDialogueIdFieldNumber = 8;

	private int DeforeDialogueId_;

	public const int AfterDialogueIdFieldNumber = 9;

	private int AfterDialogueId_;

	public const int SceneDescStrKeyFieldNumber = 10;

	private string SceneDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationChallengeBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationChallengeBattleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<GDChallengeLevelInfo> BattleSceneIDS => BattleSceneIDS_;

	[DebuggerNonUserCode]
	public RepeatedField<LimitTreasureInfo> LimitTreasureInfo => LimitTreasureInfo_;

	[DebuggerNonUserCode]
	public string MapDescResPath
	{
		get
		{
			return MapDescResPath_;
		}
		set
		{
			MapDescResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CricleResPath
	{
		get
		{
			return CricleResPath_;
		}
		set
		{
			CricleResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BattleRecordNum
	{
		get
		{
			return BattleRecordNum_;
		}
		set
		{
			BattleRecordNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DeforeDialogueId
	{
		get
		{
			return DeforeDialogueId_;
		}
		set
		{
			DeforeDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AfterDialogueId
	{
		get
		{
			return AfterDialogueId_;
		}
		set
		{
			AfterDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SceneDescStrKey
	{
		get
		{
			return SceneDescStrKey_;
		}
		set
		{
			SceneDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SceneDesc => ConfigDataUtils._0024MGb(SceneDescStrKey);

	public LimitTreasureInfo GetLimitTreasure(int _1)
	{
		foreach (LimitTreasureInfo item in LimitTreasureInfo)
		{
			if (item.TId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public GDChallengeLevelInfo GetLevelInfoOfDiff(int _1)
	{
		if (_1 < 1 || _1 > BattleSceneIDS.Count)
		{
			return null;
		}
		return BattleSceneIDS.get_Item(_1 - 1);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeBattleInfo(ConfigDataGDTribulationChallengeBattleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSceneIDS_ = _1.BattleSceneIDS_.Clone();
		LimitTreasureInfo_ = _1.LimitTreasureInfo_.Clone();
		MapDescResPath_ = _1.MapDescResPath_;
		CricleResPath_ = _1.CricleResPath_;
		BattleRecordNum_ = _1.BattleRecordNum_;
		DeforeDialogueId_ = _1.DeforeDialogueId_;
		AfterDialogueId_ = _1.AfterDialogueId_;
		SceneDescStrKey_ = _1.SceneDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeBattleInfo Clone()
	{
		return new ConfigDataGDTribulationChallengeBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataGDTribulationChallengeBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationChallengeBattleInfo _1)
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
		if (!BattleSceneIDS_.Equals(_1.BattleSceneIDS_))
		{
			return false;
		}
		if (!LimitTreasureInfo_.Equals(_1.LimitTreasureInfo_))
		{
			return false;
		}
		if (MapDescResPath != _1.MapDescResPath)
		{
			return false;
		}
		if (CricleResPath != _1.CricleResPath)
		{
			return false;
		}
		if (BattleRecordNum != _1.BattleRecordNum)
		{
			return false;
		}
		if (DeforeDialogueId != _1.DeforeDialogueId)
		{
			return false;
		}
		if (AfterDialogueId != _1.AfterDialogueId)
		{
			return false;
		}
		if (SceneDescStrKey != _1.SceneDescStrKey)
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
		num ^= BattleSceneIDS_.GetHashCode();
		num ^= LimitTreasureInfo_.GetHashCode();
		if (MapDescResPath.Length != 0)
		{
			num ^= MapDescResPath.GetHashCode();
		}
		if (CricleResPath.Length != 0)
		{
			num ^= CricleResPath.GetHashCode();
		}
		if (BattleRecordNum != 0)
		{
			num ^= BattleRecordNum.GetHashCode();
		}
		if (DeforeDialogueId != 0)
		{
			num ^= DeforeDialogueId.GetHashCode();
		}
		if (AfterDialogueId != 0)
		{
			num ^= AfterDialogueId.GetHashCode();
		}
		if (SceneDescStrKey.Length != 0)
		{
			num ^= SceneDescStrKey.GetHashCode();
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
		BattleSceneIDS_.WriteTo(_1, _repeated_BattleSceneIDS_codec);
		LimitTreasureInfo_.WriteTo(_1, _repeated_LimitTreasureInfo_codec);
		if (MapDescResPath.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(MapDescResPath);
		}
		if (CricleResPath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(CricleResPath);
		}
		if (BattleRecordNum != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BattleRecordNum);
		}
		if (DeforeDialogueId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(AfterDialogueId);
		}
		if (SceneDescStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(SceneDescStrKey);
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
		num += BattleSceneIDS_.CalculateSize(_repeated_BattleSceneIDS_codec);
		num += LimitTreasureInfo_.CalculateSize(_repeated_LimitTreasureInfo_codec);
		if (MapDescResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MapDescResPath);
		}
		if (CricleResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CricleResPath);
		}
		if (BattleRecordNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleRecordNum);
		}
		if (DeforeDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterDialogueId);
		}
		if (SceneDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SceneDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationChallengeBattleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BattleSceneIDS_ == CommonFields.DefaultGDChallengeLevelInfos)
		{
			BattleSceneIDS_ = CommonFields.TempGDChallengeLevelInfos;
			BattleSceneIDS_.Add(_1.BattleSceneIDS_);
			if (BattleSceneIDS_.Count != 0)
			{
				CommonFields.TempGDChallengeLevelInfos = new RepeatedField<GDChallengeLevelInfo>();
			}
			else
			{
				BattleSceneIDS_ = CommonFields.DefaultGDChallengeLevelInfos;
			}
		}
		else
		{
			BattleSceneIDS_.Add(_1.BattleSceneIDS_);
		}
		if (LimitTreasureInfo_ == CommonFields.DefaultLimitTreasureInfos)
		{
			LimitTreasureInfo_ = CommonFields.TempLimitTreasureInfos;
			LimitTreasureInfo_.Add(_1.LimitTreasureInfo_);
			if (LimitTreasureInfo_.Count != 0)
			{
				CommonFields.TempLimitTreasureInfos = new RepeatedField<LimitTreasureInfo>();
			}
			else
			{
				LimitTreasureInfo_ = CommonFields.DefaultLimitTreasureInfos;
			}
		}
		else
		{
			LimitTreasureInfo_.Add(_1.LimitTreasureInfo_);
		}
		if (_1.MapDescResPath.Length != 0)
		{
			MapDescResPath = _1.MapDescResPath;
		}
		if (_1.CricleResPath.Length != 0)
		{
			CricleResPath = _1.CricleResPath;
		}
		if (_1.BattleRecordNum != 0)
		{
			BattleRecordNum = _1.BattleRecordNum;
		}
		if (_1.DeforeDialogueId != 0)
		{
			DeforeDialogueId = _1.DeforeDialogueId;
		}
		if (_1.AfterDialogueId != 0)
		{
			AfterDialogueId = _1.AfterDialogueId;
		}
		if (_1.SceneDescStrKey.Length != 0)
		{
			SceneDescStrKey = _1.SceneDescStrKey;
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
			case 26u:
				if (BattleSceneIDS_ == CommonFields.DefaultGDChallengeLevelInfos)
				{
					BattleSceneIDS_ = CommonFields.TempGDChallengeLevelInfos;
					BattleSceneIDS_.AddEntriesFrom(_1, _repeated_BattleSceneIDS_codec);
					if (BattleSceneIDS_.Count != 0)
					{
						CommonFields.TempGDChallengeLevelInfos = new RepeatedField<GDChallengeLevelInfo>();
					}
					else
					{
						BattleSceneIDS_ = CommonFields.DefaultGDChallengeLevelInfos;
					}
				}
				else
				{
					BattleSceneIDS_.AddEntriesFrom(_1, _repeated_BattleSceneIDS_codec);
				}
				break;
			case 34u:
				if (LimitTreasureInfo_ == CommonFields.DefaultLimitTreasureInfos)
				{
					LimitTreasureInfo_ = CommonFields.TempLimitTreasureInfos;
					LimitTreasureInfo_.AddEntriesFrom(_1, _repeated_LimitTreasureInfo_codec);
					if (LimitTreasureInfo_.Count != 0)
					{
						CommonFields.TempLimitTreasureInfos = new RepeatedField<LimitTreasureInfo>();
					}
					else
					{
						LimitTreasureInfo_ = CommonFields.DefaultLimitTreasureInfos;
					}
				}
				else
				{
					LimitTreasureInfo_.AddEntriesFrom(_1, _repeated_LimitTreasureInfo_codec);
				}
				break;
			case 42u:
				MapDescResPath = string.Intern(_1.ReadString());
				break;
			case 50u:
				CricleResPath = string.Intern(_1.ReadString());
				break;
			case 56u:
				BattleRecordNum = _1.ReadInt32();
				break;
			case 64u:
				DeforeDialogueId = _1.ReadInt32();
				break;
			case 72u:
				AfterDialogueId = _1.ReadInt32();
				break;
			case 82u:
				SceneDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
