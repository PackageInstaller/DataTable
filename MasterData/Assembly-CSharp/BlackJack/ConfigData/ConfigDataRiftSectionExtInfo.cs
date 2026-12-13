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
	public ConfigDataRiftSectionExtInfo(ConfigDataRiftSectionExtInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockCond_ = _1.UnlockCond_.Clone();
		PreSection_ = _1.PreSection_;
		DaysSinceActivity_ = _1.DaysSinceActivity_;
		ChapterId_ = _1.ChapterId_;
		ShowType_ = _1.ShowType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRiftSectionExtInfo Clone()
	{
		return new ConfigDataRiftSectionExtInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRiftSectionExtInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRiftSectionExtInfo _1)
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
		if (!UnlockCond_.Equals(_1.UnlockCond_))
		{
			return false;
		}
		if (PreSection != _1.PreSection)
		{
			return false;
		}
		if (DaysSinceActivity != _1.DaysSinceActivity)
		{
			return false;
		}
		if (ChapterId != _1.ChapterId)
		{
			return false;
		}
		if (ShowType != _1.ShowType)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		UnlockCond_.WriteTo(_1, _repeated_UnlockCond_codec);
		if (PreSection != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PreSection);
		}
		if (DaysSinceActivity != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DaysSinceActivity);
		}
		if (ChapterId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ChapterId);
		}
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)ShowType);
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
	public void MergeFrom(ConfigDataRiftSectionExtInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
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
		if (_1.PreSection != 0)
		{
			PreSection = _1.PreSection;
		}
		if (_1.DaysSinceActivity != 0)
		{
			DaysSinceActivity = _1.DaysSinceActivity;
		}
		if (_1.ChapterId != 0)
		{
			ChapterId = _1.ChapterId;
		}
		if (_1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			ShowType = _1.ShowType;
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
			case 32u:
				PreSection = _1.ReadInt32();
				break;
			case 40u:
				DaysSinceActivity = _1.ReadInt32();
				break;
			case 48u:
				ChapterId = _1.ReadInt32();
				break;
			case 56u:
				ShowType_ = (UnrealSeaLevelInfotShowType)_1.ReadEnum();
				break;
			}
		}
	}
}
