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

	public string SceneDesc => ConfigDataUtils._0024Shb(SceneDescStrKey);

	public LimitTreasureInfo GetLimitTreasure(int p1)
	{
		foreach (LimitTreasureInfo item in LimitTreasureInfo)
		{
			if (item.TId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public GDChallengeLevelInfo GetLevelInfoOfDiff(int p1)
	{
		if (p1 < 1 || p1 > BattleSceneIDS.Count)
		{
			return null;
		}
		return BattleSceneIDS.get_Item(p1 - 1);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeBattleInfo(ConfigDataGDTribulationChallengeBattleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSceneIDS_ = p1.BattleSceneIDS_.Clone();
		LimitTreasureInfo_ = p1.LimitTreasureInfo_.Clone();
		MapDescResPath_ = p1.MapDescResPath_;
		CricleResPath_ = p1.CricleResPath_;
		BattleRecordNum_ = p1.BattleRecordNum_;
		DeforeDialogueId_ = p1.DeforeDialogueId_;
		AfterDialogueId_ = p1.AfterDialogueId_;
		SceneDescStrKey_ = p1.SceneDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationChallengeBattleInfo Clone()
	{
		return new ConfigDataGDTribulationChallengeBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationChallengeBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationChallengeBattleInfo p1)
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
		if (!BattleSceneIDS_.Equals(p1.BattleSceneIDS_))
		{
			return false;
		}
		if (!LimitTreasureInfo_.Equals(p1.LimitTreasureInfo_))
		{
			return false;
		}
		if (MapDescResPath != p1.MapDescResPath)
		{
			return false;
		}
		if (CricleResPath != p1.CricleResPath)
		{
			return false;
		}
		if (BattleRecordNum != p1.BattleRecordNum)
		{
			return false;
		}
		if (DeforeDialogueId != p1.DeforeDialogueId)
		{
			return false;
		}
		if (AfterDialogueId != p1.AfterDialogueId)
		{
			return false;
		}
		if (SceneDescStrKey != p1.SceneDescStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		BattleSceneIDS_.WriteTo(p1, _repeated_BattleSceneIDS_codec);
		LimitTreasureInfo_.WriteTo(p1, _repeated_LimitTreasureInfo_codec);
		if (MapDescResPath.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(MapDescResPath);
		}
		if (CricleResPath.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(CricleResPath);
		}
		if (BattleRecordNum != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BattleRecordNum);
		}
		if (DeforeDialogueId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DeforeDialogueId);
		}
		if (AfterDialogueId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(AfterDialogueId);
		}
		if (SceneDescStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(SceneDescStrKey);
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
	public void MergeFrom(ConfigDataGDTribulationChallengeBattleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BattleSceneIDS_ == CommonFields.DefaultGDChallengeLevelInfos)
		{
			BattleSceneIDS_ = CommonFields.TempGDChallengeLevelInfos;
			BattleSceneIDS_.Add(p1.BattleSceneIDS_);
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
			BattleSceneIDS_.Add(p1.BattleSceneIDS_);
		}
		if (LimitTreasureInfo_ == CommonFields.DefaultLimitTreasureInfos)
		{
			LimitTreasureInfo_ = CommonFields.TempLimitTreasureInfos;
			LimitTreasureInfo_.Add(p1.LimitTreasureInfo_);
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
			LimitTreasureInfo_.Add(p1.LimitTreasureInfo_);
		}
		if (p1.MapDescResPath.Length != 0)
		{
			MapDescResPath = p1.MapDescResPath;
		}
		if (p1.CricleResPath.Length != 0)
		{
			CricleResPath = p1.CricleResPath;
		}
		if (p1.BattleRecordNum != 0)
		{
			BattleRecordNum = p1.BattleRecordNum;
		}
		if (p1.DeforeDialogueId != 0)
		{
			DeforeDialogueId = p1.DeforeDialogueId;
		}
		if (p1.AfterDialogueId != 0)
		{
			AfterDialogueId = p1.AfterDialogueId;
		}
		if (p1.SceneDescStrKey.Length != 0)
		{
			SceneDescStrKey = p1.SceneDescStrKey;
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
			case 26u:
				if (BattleSceneIDS_ == CommonFields.DefaultGDChallengeLevelInfos)
				{
					BattleSceneIDS_ = CommonFields.TempGDChallengeLevelInfos;
					BattleSceneIDS_.AddEntriesFrom(p1, _repeated_BattleSceneIDS_codec);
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
					BattleSceneIDS_.AddEntriesFrom(p1, _repeated_BattleSceneIDS_codec);
				}
				break;
			case 34u:
				if (LimitTreasureInfo_ == CommonFields.DefaultLimitTreasureInfos)
				{
					LimitTreasureInfo_ = CommonFields.TempLimitTreasureInfos;
					LimitTreasureInfo_.AddEntriesFrom(p1, _repeated_LimitTreasureInfo_codec);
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
					LimitTreasureInfo_.AddEntriesFrom(p1, _repeated_LimitTreasureInfo_codec);
				}
				break;
			case 42u:
				MapDescResPath = string.Intern(p1.ReadString());
				break;
			case 50u:
				CricleResPath = string.Intern(p1.ReadString());
				break;
			case 56u:
				BattleRecordNum = p1.ReadInt32();
				break;
			case 64u:
				DeforeDialogueId = p1.ReadInt32();
				break;
			case 72u:
				AfterDialogueId = p1.ReadInt32();
				break;
			case 82u:
				SceneDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
