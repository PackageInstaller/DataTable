using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataUnrealSeaBattleSectionInfo : IMessage<ConfigDataUnrealSeaBattleSectionInfo>, IMessage, IEquatable<ConfigDataUnrealSeaBattleSectionInfo>, IDeepCloneable<ConfigDataUnrealSeaBattleSectionInfo>
{
	private static readonly MessageParser<ConfigDataUnrealSeaBattleSectionInfo> _parser = new MessageParser<ConfigDataUnrealSeaBattleSectionInfo>(() => new ConfigDataUnrealSeaBattleSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartLevelFieldNumber = 3;

	private int StartLevel_;

	public const int CompleteLevelFieldNumber = 4;

	private int CompleteLevel_;

	public const int TianDiJourneyCompleteLevelIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_TianDiJourneyCompleteLevelIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> TianDiJourneyCompleteLevelIds_ = CommonFields.DefaultInts;

	public const int ShowTypeFieldNumber = 6;

	private UnrealSeaLevelInfotShowType ShowType_;

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	public ConfigDataUnrealSeaInfo Belong { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataUnrealSeaBattleSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataUnrealSeaBattleSectionInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StartLevel
	{
		get
		{
			return StartLevel_;
		}
		set
		{
			StartLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteLevel
	{
		get
		{
			return CompleteLevel_;
		}
		set
		{
			CompleteLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TianDiJourneyCompleteLevelIds => TianDiJourneyCompleteLevelIds_;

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
	public ConfigDataUnrealSeaBattleSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaBattleSectionInfo(ConfigDataUnrealSeaBattleSectionInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartLevel_ = p1.StartLevel_;
		CompleteLevel_ = p1.CompleteLevel_;
		TianDiJourneyCompleteLevelIds_ = p1.TianDiJourneyCompleteLevelIds_.Clone();
		ShowType_ = p1.ShowType_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataUnrealSeaBattleSectionInfo Clone()
	{
		return new ConfigDataUnrealSeaBattleSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataUnrealSeaBattleSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataUnrealSeaBattleSectionInfo p1)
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
		if (StartLevel != p1.StartLevel)
		{
			return false;
		}
		if (CompleteLevel != p1.CompleteLevel)
		{
			return false;
		}
		if (!TianDiJourneyCompleteLevelIds_.Equals(p1.TianDiJourneyCompleteLevelIds_))
		{
			return false;
		}
		if (ShowType != p1.ShowType)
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
		if (StartLevel != 0)
		{
			num ^= StartLevel.GetHashCode();
		}
		if (CompleteLevel != 0)
		{
			num ^= CompleteLevel.GetHashCode();
		}
		num ^= TianDiJourneyCompleteLevelIds_.GetHashCode();
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			num ^= ShowType.GetHashCode();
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
		if (StartLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartLevel);
		}
		if (CompleteLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CompleteLevel);
		}
		TianDiJourneyCompleteLevelIds_.WriteTo(p1, _repeated_TianDiJourneyCompleteLevelIds_codec);
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)ShowType);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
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
		if (StartLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartLevel);
		}
		if (CompleteLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteLevel);
		}
		num += TianDiJourneyCompleteLevelIds_.CalculateSize(_repeated_TianDiJourneyCompleteLevelIds_codec);
		if (ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShowType);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataUnrealSeaBattleSectionInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StartLevel != 0)
		{
			StartLevel = p1.StartLevel;
		}
		if (p1.CompleteLevel != 0)
		{
			CompleteLevel = p1.CompleteLevel;
		}
		if (TianDiJourneyCompleteLevelIds_ == CommonFields.DefaultInts)
		{
			TianDiJourneyCompleteLevelIds_ = CommonFields.TempInts;
			TianDiJourneyCompleteLevelIds_.Add(p1.TianDiJourneyCompleteLevelIds_);
			if (TianDiJourneyCompleteLevelIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TianDiJourneyCompleteLevelIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TianDiJourneyCompleteLevelIds_.Add(p1.TianDiJourneyCompleteLevelIds_);
		}
		if (p1.ShowType != UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_UnKnown)
		{
			ShowType = p1.ShowType;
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
				StartLevel = p1.ReadInt32();
				break;
			case 32u:
				CompleteLevel = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (TianDiJourneyCompleteLevelIds_ == CommonFields.DefaultInts)
				{
					TianDiJourneyCompleteLevelIds_ = CommonFields.TempInts;
					TianDiJourneyCompleteLevelIds_.AddEntriesFrom(p1, _repeated_TianDiJourneyCompleteLevelIds_codec);
					if (TianDiJourneyCompleteLevelIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TianDiJourneyCompleteLevelIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TianDiJourneyCompleteLevelIds_.AddEntriesFrom(p1, _repeated_TianDiJourneyCompleteLevelIds_codec);
				}
				break;
			case 48u:
				ShowType_ = (UnrealSeaLevelInfotShowType)p1.ReadEnum();
				break;
			case 58u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
