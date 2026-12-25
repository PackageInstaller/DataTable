using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSwordCompetitionPointInfo : IMessage<ConfigDataSwordCompetitionPointInfo>, IMessage, IEquatable<ConfigDataSwordCompetitionPointInfo>, IDeepCloneable<ConfigDataSwordCompetitionPointInfo>
{
	private static readonly MessageParser<ConfigDataSwordCompetitionPointInfo> _parser = new MessageParser<ConfigDataSwordCompetitionPointInfo>(() => new ConfigDataSwordCompetitionPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int NameNumsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NameNums_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NameNums_ = CommonFields.DefaultInts;

	public const int UnlockPointIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UnlockPointIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UnlockPointIds_ = CommonFields.DefaultInts;

	public const int SwordCompetitionTypeFieldNumber = 6;

	private SwordCompetitionType SwordCompetitionType_;

	public const int HeadImageFieldNumber = 7;

	private string HeadImage_ = "";

	public const int PointStateFieldNumber = 8;

	private string PointState_ = "";

	public const int SwordCompetitionBattleIdFieldNumber = 9;

	private int SwordCompetitionBattleId_;

	public const int DialogPointIdFieldNumber = 10;

	private int DialogPointId_;

	public const int DialogPointRewardDropIdFieldNumber = 11;

	private int DialogPointRewardDropId_;

	public const int DialogBeforeIdFieldNumber = 12;

	private int DialogBeforeId_;

	public const int DialogAfterIdFieldNumber = 13;

	private int DialogAfterId_;

	public const int LoadInVideoIdFieldNumber = 14;

	private int LoadInVideoId_;

	public const int LoadOutVideoIdFieldNumber = 15;

	private int LoadOutVideoId_;

	public const int NameStrKeyFieldNumber = 16;

	private string NameStrKey_ = "";

	public ConfigDataSwordCompetitionChapterInfo BelongChapterInfo { get; set; }

	public int PrePointId { get; set; }

	public ConfigDataSwordCompetitionBattleInfo BattleInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSwordCompetitionPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSwordCompetitionPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NameNums => NameNums_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockPointIds => UnlockPointIds_;

	[DebuggerNonUserCode]
	public SwordCompetitionType SwordCompetitionType
	{
		get
		{
			return SwordCompetitionType_;
		}
		set
		{
			SwordCompetitionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HeadImage
	{
		get
		{
			return HeadImage_;
		}
		set
		{
			HeadImage_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PointState
	{
		get
		{
			return PointState_;
		}
		set
		{
			PointState_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int SwordCompetitionBattleId
	{
		get
		{
			return SwordCompetitionBattleId_;
		}
		set
		{
			SwordCompetitionBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogPointId
	{
		get
		{
			return DialogPointId_;
		}
		set
		{
			DialogPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogPointRewardDropId
	{
		get
		{
			return DialogPointRewardDropId_;
		}
		set
		{
			DialogPointRewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogBeforeId
	{
		get
		{
			return DialogBeforeId_;
		}
		set
		{
			DialogBeforeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogAfterId
	{
		get
		{
			return DialogAfterId_;
		}
		set
		{
			DialogAfterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadInVideoId
	{
		get
		{
			return LoadInVideoId_;
		}
		set
		{
			LoadInVideoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LoadOutVideoId
	{
		get
		{
			return LoadOutVideoId_;
		}
		set
		{
			LoadOutVideoId_ = value;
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
	public ConfigDataSwordCompetitionPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionPointInfo(ConfigDataSwordCompetitionPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		NameNums_ = p1.NameNums_.Clone();
		UnlockPointIds_ = p1.UnlockPointIds_.Clone();
		SwordCompetitionType_ = p1.SwordCompetitionType_;
		HeadImage_ = p1.HeadImage_;
		PointState_ = p1.PointState_;
		SwordCompetitionBattleId_ = p1.SwordCompetitionBattleId_;
		DialogPointId_ = p1.DialogPointId_;
		DialogPointRewardDropId_ = p1.DialogPointRewardDropId_;
		DialogBeforeId_ = p1.DialogBeforeId_;
		DialogAfterId_ = p1.DialogAfterId_;
		LoadInVideoId_ = p1.LoadInVideoId_;
		LoadOutVideoId_ = p1.LoadOutVideoId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionPointInfo Clone()
	{
		return new ConfigDataSwordCompetitionPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSwordCompetitionPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionPointInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (!NameNums_.Equals(p1.NameNums_))
		{
			return false;
		}
		if (!UnlockPointIds_.Equals(p1.UnlockPointIds_))
		{
			return false;
		}
		if (SwordCompetitionType != p1.SwordCompetitionType)
		{
			return false;
		}
		if (HeadImage != p1.HeadImage)
		{
			return false;
		}
		if (PointState != p1.PointState)
		{
			return false;
		}
		if (SwordCompetitionBattleId != p1.SwordCompetitionBattleId)
		{
			return false;
		}
		if (DialogPointId != p1.DialogPointId)
		{
			return false;
		}
		if (DialogPointRewardDropId != p1.DialogPointRewardDropId)
		{
			return false;
		}
		if (DialogBeforeId != p1.DialogBeforeId)
		{
			return false;
		}
		if (DialogAfterId != p1.DialogAfterId)
		{
			return false;
		}
		if (LoadInVideoId != p1.LoadInVideoId)
		{
			return false;
		}
		if (LoadOutVideoId != p1.LoadOutVideoId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		num ^= NameNums_.GetHashCode();
		num ^= UnlockPointIds_.GetHashCode();
		if (SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			num ^= SwordCompetitionType.GetHashCode();
		}
		if (HeadImage.Length != 0)
		{
			num ^= HeadImage.GetHashCode();
		}
		if (PointState.Length != 0)
		{
			num ^= PointState.GetHashCode();
		}
		if (SwordCompetitionBattleId != 0)
		{
			num ^= SwordCompetitionBattleId.GetHashCode();
		}
		if (DialogPointId != 0)
		{
			num ^= DialogPointId.GetHashCode();
		}
		if (DialogPointRewardDropId != 0)
		{
			num ^= DialogPointRewardDropId.GetHashCode();
		}
		if (DialogBeforeId != 0)
		{
			num ^= DialogBeforeId.GetHashCode();
		}
		if (DialogAfterId != 0)
		{
			num ^= DialogAfterId.GetHashCode();
		}
		if (LoadInVideoId != 0)
		{
			num ^= LoadInVideoId.GetHashCode();
		}
		if (LoadOutVideoId != 0)
		{
			num ^= LoadOutVideoId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		NameNums_.WriteTo(p1, _repeated_NameNums_codec);
		UnlockPointIds_.WriteTo(p1, _repeated_UnlockPointIds_codec);
		if (SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)SwordCompetitionType);
		}
		if (HeadImage.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(HeadImage);
		}
		if (PointState.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(PointState);
		}
		if (SwordCompetitionBattleId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SwordCompetitionBattleId);
		}
		if (DialogPointId != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(DialogPointId);
		}
		if (DialogPointRewardDropId != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(DialogPointRewardDropId);
		}
		if (DialogBeforeId != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(DialogAfterId);
		}
		if (LoadInVideoId != 0)
		{
			p1.WriteRawTag(112);
			p1.WriteInt32(LoadInVideoId);
		}
		if (LoadOutVideoId != 0)
		{
			p1.WriteRawTag(120);
			p1.WriteInt32(LoadOutVideoId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(NameStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		num += NameNums_.CalculateSize(_repeated_NameNums_codec);
		num += UnlockPointIds_.CalculateSize(_repeated_UnlockPointIds_codec);
		if (SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SwordCompetitionType);
		}
		if (HeadImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HeadImage);
		}
		if (PointState.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PointState);
		}
		if (SwordCompetitionBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SwordCompetitionBattleId);
		}
		if (DialogPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogPointId);
		}
		if (DialogPointRewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogPointRewardDropId);
		}
		if (DialogBeforeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogBeforeId);
		}
		if (DialogAfterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogAfterId);
		}
		if (LoadInVideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadInVideoId);
		}
		if (LoadOutVideoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadOutVideoId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (NameNums_ == CommonFields.DefaultInts)
		{
			NameNums_ = CommonFields.TempInts;
			NameNums_.Add(p1.NameNums_);
			if (NameNums_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NameNums_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NameNums_.Add(p1.NameNums_);
		}
		if (UnlockPointIds_ == CommonFields.DefaultInts)
		{
			UnlockPointIds_ = CommonFields.TempInts;
			UnlockPointIds_.Add(p1.UnlockPointIds_);
			if (UnlockPointIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnlockPointIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnlockPointIds_.Add(p1.UnlockPointIds_);
		}
		if (p1.SwordCompetitionType != SwordCompetitionType.SwordCompetitionType_None)
		{
			SwordCompetitionType = p1.SwordCompetitionType;
		}
		if (p1.HeadImage.Length != 0)
		{
			HeadImage = p1.HeadImage;
		}
		if (p1.PointState.Length != 0)
		{
			PointState = p1.PointState;
		}
		if (p1.SwordCompetitionBattleId != 0)
		{
			SwordCompetitionBattleId = p1.SwordCompetitionBattleId;
		}
		if (p1.DialogPointId != 0)
		{
			DialogPointId = p1.DialogPointId;
		}
		if (p1.DialogPointRewardDropId != 0)
		{
			DialogPointRewardDropId = p1.DialogPointRewardDropId;
		}
		if (p1.DialogBeforeId != 0)
		{
			DialogBeforeId = p1.DialogBeforeId;
		}
		if (p1.DialogAfterId != 0)
		{
			DialogAfterId = p1.DialogAfterId;
		}
		if (p1.LoadInVideoId != 0)
		{
			LoadInVideoId = p1.LoadInVideoId;
		}
		if (p1.LoadOutVideoId != 0)
		{
			LoadOutVideoId = p1.LoadOutVideoId;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (NameNums_ == CommonFields.DefaultInts)
				{
					NameNums_ = CommonFields.TempInts;
					NameNums_.AddEntriesFrom(p1, _repeated_NameNums_codec);
					if (NameNums_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NameNums_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NameNums_.AddEntriesFrom(p1, _repeated_NameNums_codec);
				}
				break;
			case 40u:
			case 42u:
				if (UnlockPointIds_ == CommonFields.DefaultInts)
				{
					UnlockPointIds_ = CommonFields.TempInts;
					UnlockPointIds_.AddEntriesFrom(p1, _repeated_UnlockPointIds_codec);
					if (UnlockPointIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnlockPointIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnlockPointIds_.AddEntriesFrom(p1, _repeated_UnlockPointIds_codec);
				}
				break;
			case 48u:
				SwordCompetitionType_ = (SwordCompetitionType)p1.ReadEnum();
				break;
			case 58u:
				HeadImage = string.Intern(p1.ReadString());
				break;
			case 66u:
				PointState = string.Intern(p1.ReadString());
				break;
			case 72u:
				SwordCompetitionBattleId = p1.ReadInt32();
				break;
			case 80u:
				DialogPointId = p1.ReadInt32();
				break;
			case 88u:
				DialogPointRewardDropId = p1.ReadInt32();
				break;
			case 96u:
				DialogBeforeId = p1.ReadInt32();
				break;
			case 104u:
				DialogAfterId = p1.ReadInt32();
				break;
			case 112u:
				LoadInVideoId = p1.ReadInt32();
				break;
			case 120u:
				LoadOutVideoId = p1.ReadInt32();
				break;
			case 130u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
