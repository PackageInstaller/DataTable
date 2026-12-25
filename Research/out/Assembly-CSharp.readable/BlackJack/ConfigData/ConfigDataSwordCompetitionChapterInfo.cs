using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSwordCompetitionChapterInfo : IMessage<ConfigDataSwordCompetitionChapterInfo>, IMessage, IEquatable<ConfigDataSwordCompetitionChapterInfo>, IDeepCloneable<ConfigDataSwordCompetitionChapterInfo>
{
	private static readonly MessageParser<ConfigDataSwordCompetitionChapterInfo> _parser = new MessageParser<ConfigDataSwordCompetitionChapterInfo>(() => new ConfigDataSwordCompetitionChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockConditionsFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditions_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditions_ = CommonFields.DefaultConditionInfos;

	public const int SwordCompetitionPointIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SwordCompetitionPointIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SwordCompetitionPointIds_ = CommonFields.DefaultInts;

	public const int IsOpenedFieldNumber = 5;

	private bool IsOpened_;

	public const int NewChapterFieldNumber = 6;

	private bool NewChapter_;

	public const int ActivityIDFieldNumber = 7;

	private int ActivityID_;

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSwordCompetitionChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSwordCompetitionChapterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> UnlockConditions => UnlockConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SwordCompetitionPointIds => SwordCompetitionPointIds_;

	[DebuggerNonUserCode]
	public bool IsOpened
	{
		get
		{
			return IsOpened_;
		}
		set
		{
			IsOpened_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NewChapter
	{
		get
		{
			return NewChapter_;
		}
		set
		{
			NewChapter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityID
	{
		get
		{
			return ActivityID_;
		}
		set
		{
			ActivityID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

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
	public ConfigDataSwordCompetitionChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionChapterInfo(ConfigDataSwordCompetitionChapterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		UnlockConditions_ = p1.UnlockConditions_.Clone();
		SwordCompetitionPointIds_ = p1.SwordCompetitionPointIds_.Clone();
		IsOpened_ = p1.IsOpened_;
		NewChapter_ = p1.NewChapter_;
		ActivityID_ = p1.ActivityID_;
		DescStrKey_ = p1.DescStrKey_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSwordCompetitionChapterInfo Clone()
	{
		return new ConfigDataSwordCompetitionChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSwordCompetitionChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSwordCompetitionChapterInfo p1)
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
		if (!UnlockConditions_.Equals(p1.UnlockConditions_))
		{
			return false;
		}
		if (!SwordCompetitionPointIds_.Equals(p1.SwordCompetitionPointIds_))
		{
			return false;
		}
		if (IsOpened != p1.IsOpened)
		{
			return false;
		}
		if (NewChapter != p1.NewChapter)
		{
			return false;
		}
		if (ActivityID != p1.ActivityID)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		num ^= UnlockConditions_.GetHashCode();
		num ^= SwordCompetitionPointIds_.GetHashCode();
		if (IsOpened)
		{
			num ^= IsOpened.GetHashCode();
		}
		if (NewChapter)
		{
			num ^= NewChapter.GetHashCode();
		}
		if (ActivityID != 0)
		{
			num ^= ActivityID.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		UnlockConditions_.WriteTo(p1, _repeated_UnlockConditions_codec);
		SwordCompetitionPointIds_.WriteTo(p1, _repeated_SwordCompetitionPointIds_codec);
		if (IsOpened)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsOpened);
		}
		if (NewChapter)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(NewChapter);
		}
		if (ActivityID != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ActivityID);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(DescStrKey);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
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
		num += UnlockConditions_.CalculateSize(_repeated_UnlockConditions_codec);
		num += SwordCompetitionPointIds_.CalculateSize(_repeated_SwordCompetitionPointIds_codec);
		if (IsOpened)
		{
			num += 2;
		}
		if (NewChapter)
		{
			num += 2;
		}
		if (ActivityID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityID);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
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
	public void MergeFrom(ConfigDataSwordCompetitionChapterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditions_ = CommonFields.TempConditionInfos;
			UnlockConditions_.Add(p1.UnlockConditions_);
			if (UnlockConditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditions_.Add(p1.UnlockConditions_);
		}
		if (SwordCompetitionPointIds_ == CommonFields.DefaultInts)
		{
			SwordCompetitionPointIds_ = CommonFields.TempInts;
			SwordCompetitionPointIds_.Add(p1.SwordCompetitionPointIds_);
			if (SwordCompetitionPointIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SwordCompetitionPointIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SwordCompetitionPointIds_.Add(p1.SwordCompetitionPointIds_);
		}
		if (p1.IsOpened)
		{
			IsOpened = p1.IsOpened;
		}
		if (p1.NewChapter)
		{
			NewChapter = p1.NewChapter;
		}
		if (p1.ActivityID != 0)
		{
			ActivityID = p1.ActivityID;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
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
			case 26u:
				if (UnlockConditions_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditions_ = CommonFields.TempConditionInfos;
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
					if (UnlockConditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditions_.AddEntriesFrom(p1, _repeated_UnlockConditions_codec);
				}
				break;
			case 32u:
			case 34u:
				if (SwordCompetitionPointIds_ == CommonFields.DefaultInts)
				{
					SwordCompetitionPointIds_ = CommonFields.TempInts;
					SwordCompetitionPointIds_.AddEntriesFrom(p1, _repeated_SwordCompetitionPointIds_codec);
					if (SwordCompetitionPointIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SwordCompetitionPointIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SwordCompetitionPointIds_.AddEntriesFrom(p1, _repeated_SwordCompetitionPointIds_codec);
				}
				break;
			case 40u:
				IsOpened = p1.ReadBool();
				break;
			case 48u:
				NewChapter = p1.ReadBool();
				break;
			case 56u:
				ActivityID = p1.ReadInt32();
				break;
			case 66u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
