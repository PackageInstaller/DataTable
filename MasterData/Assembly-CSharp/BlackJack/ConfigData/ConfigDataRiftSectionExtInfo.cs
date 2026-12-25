using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRiftSectionExtInfo : IMessage<ConfigDataRiftSectionExtInfo>, IMessage, IEquatable<ConfigDataRiftSectionExtInfo>, IDeepCloneable<ConfigDataRiftSectionExtInfo>
{
	private static readonly MessageParser<ConfigDataRiftSectionExtInfo> _parser = new MessageParser<ConfigDataRiftSectionExtInfo>(() => new ConfigDataRiftSectionExtInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockCond_ = CommonFields.DefaultConditionInfos;

	public const int PreSectionFieldNumber = 4;

	private int PreSection_;

	public const int DaysSinceActivityFieldNumber = 5;

	private int DaysSinceActivity_;

	public const int ChapterIdFieldNumber = 6;

	private int ChapterId_;

	public const int ShowTypeFieldNumber = 7;

	private UnrealSeaLevelInfotShowType ShowType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRiftSectionExtInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRiftSectionExtInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public int PreSection
	{
		get
		{
			return PreSection_;
		}
		set
		{
			PreSection_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DaysSinceActivity
	{
		get
		{
			return DaysSinceActivity_;
		}
		set
		{
			DaysSinceActivity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaLevelInfotShowType ShowType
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
	public ConfigDataRiftSectionExtInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftSectionExtInfo(ConfigDataRiftSectionExtInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockCond_ = p1.UnlockCond_.Clone();
		PreSection_ = p1.PreSection_;
		DaysSinceActivity_ = p1.DaysSinceActivity_;
		ChapterId_ = p1.ChapterId_;
		ShowType_ = p1.ShowType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftSectionExtInfo Clone()
	{
		return new ConfigDataRiftSectionExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRiftSectionExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftSectionExtInfo p1)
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
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (PreSection != p1.PreSection)
		{
			return false;
		}
		if (DaysSinceActivity != p1.DaysSinceActivity)
		{
			return false;
		}
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (ShowType != p1.ShowType)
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
		num ^= UnlockCond_.GetHashCode();
		if (PreSection != 0)
		{
			num ^= PreSection.GetHashCode();
		}
		if (DaysSinceActivity != 0)
		{
			num ^= DaysSinceActivity.GetHashCode();
		}
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			num ^= ShowType.GetHashCode();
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
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		if (PreSection != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PreSection);
		}
		if (DaysSinceActivity != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DaysSinceActivity);
		}
		if (ChapterId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ChapterId);
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)ShowType);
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
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (PreSection != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreSection);
		}
		if (DaysSinceActivity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DaysSinceActivity);
		}
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRiftSectionExtInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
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
		if (p1.PreSection != 0)
		{
			PreSection = p1.PreSection;
		}
		if (p1.DaysSinceActivity != 0)
		{
			DaysSinceActivity = p1.DaysSinceActivity;
		}
		if (p1.ChapterId != 0)
		{
			ChapterId = p1.ChapterId;
		}
		if (p1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			ShowType = p1.ShowType;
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
			case 32u:
				PreSection = p1.ReadInt32();
				break;
			case 40u:
				DaysSinceActivity = p1.ReadInt32();
				break;
			case 48u:
				ChapterId = p1.ReadInt32();
				break;
			case 56u:
				ShowType_ = (UnrealSeaLevelInfotShowType)p1.ReadEnum();
				break;
			}
		}
	}
}
