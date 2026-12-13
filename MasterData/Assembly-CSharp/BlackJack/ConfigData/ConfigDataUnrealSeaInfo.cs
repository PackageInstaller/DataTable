using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaInfo : IMessage<ConfigDataUnrealSeaInfo>, IMessage, IEquatable<ConfigDataUnrealSeaInfo>, IDeepCloneable<ConfigDataUnrealSeaInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaInfo> _parser = new MessageParser<ConfigDataUnrealSeaInfo>(() => new ConfigDataUnrealSeaInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleSectionIdFieldNumber = 3;

	private int BattleSectionId_;

	public const int DialogSectionIdFieldNumber = 4;

	private int DialogSectionId_;

	public const int TreasureBoxSectionIdFieldNumber = 5;

	private int TreasureBoxSectionId_;

	public const int UnlockCondFieldNumber = 6;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(50u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int PreSectionFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_PreSection_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> PreSection_ = CommonFields.DefaultInts;

	public const int DaysSinceFuncOpenFieldNumber = 8;

	private int DaysSinceFuncOpen_;

	public const int ImageFieldNumber = 9;

	private string Image_ = "";

	public const int ImageBeforeFieldNumber = 10;

	private string ImageBefore_ = "";

	public const int UnLockBeforeActionFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_UnLockBeforeAction_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> UnLockBeforeAction_ = CommonFields.DefaultInts;

	public const int UnLockAfterActionFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_UnLockAfterAction_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> UnLockAfterAction_ = CommonFields.DefaultInts;

	public const int ChapterTypeFieldNumber = 13;

	private UnrealSeaNodeChapterType ChapterType_;

	public const int NameStrKeyFieldNumber = 14;

	private string NameStrKey_ = "";

	public const int ScenarioStrKeyFieldNumber = 15;

	private string ScenarioStrKey_ = "";

	public ConfigDataUnrealSeaInfo Next { get; set; }

	public ConfigDataUnrealSeaLineExtInfo LineNodeInfo { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleSectionId
	{
		get
		{
			return BattleSectionId_;
		}
		set
		{
			BattleSectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogSectionId
	{
		get
		{
			return DialogSectionId_;
		}
		set
		{
			DialogSectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TreasureBoxSectionId
	{
		get
		{
			return TreasureBoxSectionId_;
		}
		set
		{
			TreasureBoxSectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public RepeatedField<int> PreSection => PreSection_;

	[DebuggerNonUserCode]
	public int DaysSinceFuncOpen
	{
		get
		{
			return DaysSinceFuncOpen_;
		}
		set
		{
			DaysSinceFuncOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ImageBefore
	{
		get
		{
			return ImageBefore_;
		}
		set
		{
			ImageBefore_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnLockBeforeAction => UnLockBeforeAction_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnLockAfterAction => UnLockAfterAction_;

	[DebuggerNonUserCode]
	public UnrealSeaNodeChapterType ChapterType
	{
		get
		{
			return ChapterType_;
		}
		set
		{
			ChapterType_ = value;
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
	public string ScenarioStrKey
	{
		get
		{
			return ScenarioStrKey_;
		}
		set
		{
			ScenarioStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Scenario => ConfigDataUtils._0024kGb(ScenarioStrKey);

	public bool IsLineModeSupport()
	{
		return LineNodeInfo != null;
	}

	public IEnumerable<LineSectionInfo> GetAllLineSections()
	{
		if (!IsLineModeSupport())
		{
			yield break;
		}
		foreach (LineSectionInfo lineSection in LineNodeInfo.LineSections)
		{
			yield return lineSection;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfo(ConfigDataUnrealSeaInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleSectionId_ = _1.BattleSectionId_;
		DialogSectionId_ = _1.DialogSectionId_;
		TreasureBoxSectionId_ = _1.TreasureBoxSectionId_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		PreSection_ = _1.PreSection_.Clone();
		DaysSinceFuncOpen_ = _1.DaysSinceFuncOpen_;
		Image_ = _1.Image_;
		ImageBefore_ = _1.ImageBefore_;
		UnLockBeforeAction_ = _1.UnLockBeforeAction_.Clone();
		UnLockAfterAction_ = _1.UnLockAfterAction_.Clone();
		ChapterType_ = _1.ChapterType_;
		NameStrKey_ = _1.NameStrKey_;
		ScenarioStrKey_ = _1.ScenarioStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfo Clone()
	{
		return new ConfigDataUnrealSeaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataUnrealSeaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaInfo _1)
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
		if (BattleSectionId != _1.BattleSectionId)
		{
			return false;
		}
		if (DialogSectionId != _1.DialogSectionId)
		{
			return false;
		}
		if (TreasureBoxSectionId != _1.TreasureBoxSectionId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (!PreSection_.Equals(_1.PreSection_))
		{
			return false;
		}
		if (DaysSinceFuncOpen != _1.DaysSinceFuncOpen)
		{
			return false;
		}
		if (Image != _1.Image)
		{
			return false;
		}
		if (ImageBefore != _1.ImageBefore)
		{
			return false;
		}
		if (!UnLockBeforeAction_.Equals(_1.UnLockBeforeAction_))
		{
			return false;
		}
		if (!UnLockAfterAction_.Equals(_1.UnLockAfterAction_))
		{
			return false;
		}
		if (ChapterType != _1.ChapterType)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (ScenarioStrKey != _1.ScenarioStrKey)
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
		if (BattleSectionId != 0)
		{
			num ^= BattleSectionId.GetHashCode();
		}
		if (DialogSectionId != 0)
		{
			num ^= DialogSectionId.GetHashCode();
		}
		if (TreasureBoxSectionId != 0)
		{
			num ^= TreasureBoxSectionId.GetHashCode();
		}
		num ^= UnlockCond_.GetHashCode();
		num ^= PreSection_.GetHashCode();
		if (DaysSinceFuncOpen != 0)
		{
			num ^= DaysSinceFuncOpen.GetHashCode();
		}
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (ImageBefore.Length != 0)
		{
			num ^= ImageBefore.GetHashCode();
		}
		num ^= UnLockBeforeAction_.GetHashCode();
		num ^= UnLockAfterAction_.GetHashCode();
		if (ChapterType != UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_Default)
		{
			num ^= ChapterType.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (ScenarioStrKey.Length != 0)
		{
			num ^= ScenarioStrKey.GetHashCode();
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
		if (BattleSectionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSectionId);
		}
		if (DialogSectionId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DialogSectionId);
		}
		if (TreasureBoxSectionId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TreasureBoxSectionId);
		}
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		PreSection_.WriteTo(_1, _repeated_PreSection_codec);
		if (DaysSinceFuncOpen != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(DaysSinceFuncOpen);
		}
		if (Image.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Image);
		}
		if (ImageBefore.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(ImageBefore);
		}
		UnLockBeforeAction_.WriteTo(_1, _repeated_UnLockBeforeAction_codec);
		UnLockAfterAction_.WriteTo(_1, _repeated_UnLockAfterAction_codec);
		if (ChapterType != UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_Default)
		{
			_1.WriteRawTag(104);
			_1.WriteEnum((int)ChapterType);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(ScenarioStrKey);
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
		if (BattleSectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSectionId);
		}
		if (DialogSectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogSectionId);
		}
		if (TreasureBoxSectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureBoxSectionId);
		}
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		num += PreSection_.CalculateSize(_repeated_PreSection_codec);
		if (DaysSinceFuncOpen != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DaysSinceFuncOpen);
		}
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (ImageBefore.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ImageBefore);
		}
		num += UnLockBeforeAction_.CalculateSize(_repeated_UnLockBeforeAction_codec);
		num += UnLockAfterAction_.CalculateSize(_repeated_UnLockAfterAction_codec);
		if (ChapterType != UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChapterType);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScenarioStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BattleSectionId != 0)
		{
			BattleSectionId = _1.BattleSectionId;
		}
		if (_1.DialogSectionId != 0)
		{
			DialogSectionId = _1.DialogSectionId;
		}
		if (_1.TreasureBoxSectionId != 0)
		{
			TreasureBoxSectionId = _1.TreasureBoxSectionId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(_1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockCond_.Add(_1.UnlockCond_);
		}
		if (PreSection_ == CommonFields.DefaultInts)
		{
			PreSection_ = CommonFields.TempInts;
			PreSection_.Add(_1.PreSection_);
			if (PreSection_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreSection_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreSection_.Add(_1.PreSection_);
		}
		if (_1.DaysSinceFuncOpen != 0)
		{
			DaysSinceFuncOpen = _1.DaysSinceFuncOpen;
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (_1.ImageBefore.Length != 0)
		{
			ImageBefore = _1.ImageBefore;
		}
		if (UnLockBeforeAction_ == CommonFields.DefaultInts)
		{
			UnLockBeforeAction_ = CommonFields.TempInts;
			UnLockBeforeAction_.Add(_1.UnLockBeforeAction_);
			if (UnLockBeforeAction_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnLockBeforeAction_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnLockBeforeAction_.Add(_1.UnLockBeforeAction_);
		}
		if (UnLockAfterAction_ == CommonFields.DefaultInts)
		{
			UnLockAfterAction_ = CommonFields.TempInts;
			UnLockAfterAction_.Add(_1.UnLockAfterAction_);
			if (UnLockAfterAction_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UnLockAfterAction_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UnLockAfterAction_.Add(_1.UnLockAfterAction_);
		}
		if (_1.ChapterType != UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_Default)
		{
			ChapterType = _1.ChapterType;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.ScenarioStrKey.Length != 0)
		{
			ScenarioStrKey = _1.ScenarioStrKey;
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
				BattleSectionId = _1.ReadInt32();
				break;
			case 32u:
				DialogSectionId = _1.ReadInt32();
				break;
			case 40u:
				TreasureBoxSectionId = _1.ReadInt32();
				break;
			case 50u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(_1, _repeated_UnlockCond_codec);
				}
				break;
			case 56u:
			case 58u:
				if (PreSection_ == CommonFields.DefaultInts)
				{
					PreSection_ = CommonFields.TempInts;
					PreSection_.AddEntriesFrom(_1, _repeated_PreSection_codec);
					if (PreSection_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreSection_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreSection_.AddEntriesFrom(_1, _repeated_PreSection_codec);
				}
				break;
			case 64u:
				DaysSinceFuncOpen = _1.ReadInt32();
				break;
			case 74u:
				Image = string.Intern(_1.ReadString());
				break;
			case 82u:
				ImageBefore = string.Intern(_1.ReadString());
				break;
			case 88u:
			case 90u:
				if (UnLockBeforeAction_ == CommonFields.DefaultInts)
				{
					UnLockBeforeAction_ = CommonFields.TempInts;
					UnLockBeforeAction_.AddEntriesFrom(_1, _repeated_UnLockBeforeAction_codec);
					if (UnLockBeforeAction_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnLockBeforeAction_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnLockBeforeAction_.AddEntriesFrom(_1, _repeated_UnLockBeforeAction_codec);
				}
				break;
			case 96u:
			case 98u:
				if (UnLockAfterAction_ == CommonFields.DefaultInts)
				{
					UnLockAfterAction_ = CommonFields.TempInts;
					UnLockAfterAction_.AddEntriesFrom(_1, _repeated_UnLockAfterAction_codec);
					if (UnLockAfterAction_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UnLockAfterAction_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UnLockAfterAction_.AddEntriesFrom(_1, _repeated_UnLockAfterAction_codec);
				}
				break;
			case 104u:
				ChapterType_ = (UnrealSeaNodeChapterType)_1.ReadEnum();
				break;
			case 114u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 122u:
				ScenarioStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
