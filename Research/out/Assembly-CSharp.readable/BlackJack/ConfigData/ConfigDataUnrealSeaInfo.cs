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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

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

	public string Scenario => ConfigDataUtils._0024Shb(ScenarioStrKey);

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
	public ConfigDataUnrealSeaInfo(ConfigDataUnrealSeaInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleSectionId_ = p1.BattleSectionId_;
		DialogSectionId_ = p1.DialogSectionId_;
		TreasureBoxSectionId_ = p1.TreasureBoxSectionId_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		PreSection_ = p1.PreSection_.Clone();
		DaysSinceFuncOpen_ = p1.DaysSinceFuncOpen_;
		Image_ = p1.Image_;
		ImageBefore_ = p1.ImageBefore_;
		UnLockBeforeAction_ = p1.UnLockBeforeAction_.Clone();
		UnLockAfterAction_ = p1.UnLockAfterAction_.Clone();
		ChapterType_ = p1.ChapterType_;
		NameStrKey_ = p1.NameStrKey_;
		ScenarioStrKey_ = p1.ScenarioStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaInfo Clone()
	{
		return new ConfigDataUnrealSeaInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaInfo p1)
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
		if (BattleSectionId != p1.BattleSectionId)
		{
			return false;
		}
		if (DialogSectionId != p1.DialogSectionId)
		{
			return false;
		}
		if (TreasureBoxSectionId != p1.TreasureBoxSectionId)
		{
			return false;
		}
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (!PreSection_.Equals(p1.PreSection_))
		{
			return false;
		}
		if (DaysSinceFuncOpen != p1.DaysSinceFuncOpen)
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (ImageBefore != p1.ImageBefore)
		{
			return false;
		}
		if (!UnLockBeforeAction_.Equals(p1.UnLockBeforeAction_))
		{
			return false;
		}
		if (!UnLockAfterAction_.Equals(p1.UnLockAfterAction_))
		{
			return false;
		}
		if (ChapterType != p1.ChapterType)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (ScenarioStrKey != p1.ScenarioStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (BattleSectionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleSectionId);
		}
		if (DialogSectionId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DialogSectionId);
		}
		if (TreasureBoxSectionId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TreasureBoxSectionId);
		}
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		PreSection_.WriteTo(p1, _repeated_PreSection_codec);
		if (DaysSinceFuncOpen != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(DaysSinceFuncOpen);
		}
		if (Image.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Image);
		}
		if (ImageBefore.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(ImageBefore);
		}
		UnLockBeforeAction_.WriteTo(p1, _repeated_UnLockBeforeAction_codec);
		UnLockAfterAction_.WriteTo(p1, _repeated_UnLockAfterAction_codec);
		if (ChapterType != UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_Default)
		{
			p1.WriteRawTag(104);
			p1.WriteEnum((int)ChapterType);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(NameStrKey);
		}
		if (ScenarioStrKey.Length != 0)
		{
			p1.WriteRawTag(122);
			p1.WriteString(ScenarioStrKey);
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
	public void MergeFrom(ConfigDataUnrealSeaInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BattleSectionId != 0)
		{
			BattleSectionId = p1.BattleSectionId;
		}
		if (p1.DialogSectionId != 0)
		{
			DialogSectionId = p1.DialogSectionId;
		}
		if (p1.TreasureBoxSectionId != 0)
		{
			TreasureBoxSectionId = p1.TreasureBoxSectionId;
		}
		if (UnlockCond_ == CommonFields.DefaultConditionInfos)
		{
			UnlockCond_ = CommonFields.TempConditionInfos;
			UnlockCond_.Add(p1.UnlockCond_);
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
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (PreSection_ == CommonFields.DefaultInts)
		{
			PreSection_ = CommonFields.TempInts;
			PreSection_.Add(p1.PreSection_);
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
			PreSection_.Add(p1.PreSection_);
		}
		if (p1.DaysSinceFuncOpen != 0)
		{
			DaysSinceFuncOpen = p1.DaysSinceFuncOpen;
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.ImageBefore.Length != 0)
		{
			ImageBefore = p1.ImageBefore;
		}
		if (UnLockBeforeAction_ == CommonFields.DefaultInts)
		{
			UnLockBeforeAction_ = CommonFields.TempInts;
			UnLockBeforeAction_.Add(p1.UnLockBeforeAction_);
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
			UnLockBeforeAction_.Add(p1.UnLockBeforeAction_);
		}
		if (UnLockAfterAction_ == CommonFields.DefaultInts)
		{
			UnLockAfterAction_ = CommonFields.TempInts;
			UnLockAfterAction_.Add(p1.UnLockAfterAction_);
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
			UnLockAfterAction_.Add(p1.UnLockAfterAction_);
		}
		if (p1.ChapterType != UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_Default)
		{
			ChapterType = p1.ChapterType;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.ScenarioStrKey.Length != 0)
		{
			ScenarioStrKey = p1.ScenarioStrKey;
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
				BattleSectionId = p1.ReadInt32();
				break;
			case 32u:
				DialogSectionId = p1.ReadInt32();
				break;
			case 40u:
				TreasureBoxSectionId = p1.ReadInt32();
				break;
			case 50u:
				if (UnlockCond_ == CommonFields.DefaultConditionInfos)
				{
					UnlockCond_ = CommonFields.TempConditionInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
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
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 56u:
			case 58u:
				if (PreSection_ == CommonFields.DefaultInts)
				{
					PreSection_ = CommonFields.TempInts;
					PreSection_.AddEntriesFrom(p1, _repeated_PreSection_codec);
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
					PreSection_.AddEntriesFrom(p1, _repeated_PreSection_codec);
				}
				break;
			case 64u:
				DaysSinceFuncOpen = p1.ReadInt32();
				break;
			case 74u:
				Image = string.Intern(p1.ReadString());
				break;
			case 82u:
				ImageBefore = string.Intern(p1.ReadString());
				break;
			case 88u:
			case 90u:
				if (UnLockBeforeAction_ == CommonFields.DefaultInts)
				{
					UnLockBeforeAction_ = CommonFields.TempInts;
					UnLockBeforeAction_.AddEntriesFrom(p1, _repeated_UnLockBeforeAction_codec);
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
					UnLockBeforeAction_.AddEntriesFrom(p1, _repeated_UnLockBeforeAction_codec);
				}
				break;
			case 96u:
			case 98u:
				if (UnLockAfterAction_ == CommonFields.DefaultInts)
				{
					UnLockAfterAction_ = CommonFields.TempInts;
					UnLockAfterAction_.AddEntriesFrom(p1, _repeated_UnLockAfterAction_codec);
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
					UnLockAfterAction_.AddEntriesFrom(p1, _repeated_UnLockAfterAction_codec);
				}
				break;
			case 104u:
				ChapterType_ = (UnrealSeaNodeChapterType)p1.ReadEnum();
				break;
			case 114u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 122u:
				ScenarioStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
