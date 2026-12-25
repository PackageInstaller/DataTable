using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowRecommendItemInfo : IMessage<ConfigDataBackFlowRecommendItemInfo>, IMessage, IEquatable<ConfigDataBackFlowRecommendItemInfo>, IDeepCloneable<ConfigDataBackFlowRecommendItemInfo>
{
	private static readonly MessageParser<ConfigDataBackFlowRecommendItemInfo> _parser = new MessageParser<ConfigDataBackFlowRecommendItemInfo>(() => new ConfigDataBackFlowRecommendItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private BackFlowRecommendType Type_;

	public const int PriorityFieldNumber = 4;

	private int Priority_;

	public const int ConditionsFieldNumber = 5;

	private static readonly FieldCodec<ConditionInfo> _repeated_Conditions_codec = FieldCodec.ForMessage(42u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> Conditions_ = CommonFields.DefaultConditionInfos;

	public const int CharConditionsFieldNumber = 6;

	private static readonly FieldCodec<CharConditionInfo> _repeated_CharConditions_codec = FieldCodec.ForMessage(50u, CharConditionInfo.Parser);

	private RepeatedField<CharConditionInfo> CharConditions_ = CommonFields.DefaultCharConditionInfos;

	public const int DropItemsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_DropItems_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> DropItems_ = CommonFields.DefaultInts;

	public const int RecommonTagFieldNumber = 8;

	private static readonly FieldCodec<BackFlowRecommendTag> _repeated_RecommonTag_codec = FieldCodec.ForEnum(66u, (BackFlowRecommendTag p1) => (int)p1, (int p1) => (BackFlowRecommendTag)p1);

	private RepeatedField<BackFlowRecommendTag> RecommonTag_ = CommonFields.DefaultBackFlowRecommendTags;

	public const int TitleStrKeyFieldNumber = 9;

	private string TitleStrKey_ = "";

	public const int SubTitleStrKeyFieldNumber = 10;

	private string SubTitleStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 11;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowRecommendItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowRecommendItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BackFlowRecommendType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Priority
	{
		get
		{
			return Priority_;
		}
		set
		{
			Priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> Conditions => Conditions_;

	[DebuggerNonUserCode]
	public RepeatedField<CharConditionInfo> CharConditions => CharConditions_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DropItems => DropItems_;

	[DebuggerNonUserCode]
	public RepeatedField<BackFlowRecommendTag> RecommonTag => RecommonTag_;

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string SubTitleStrKey
	{
		get
		{
			return SubTitleStrKey_;
		}
		set
		{
			SubTitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string SubTitle => ConfigDataUtils._0024Shb(SubTitleStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBackFlowRecommendItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowRecommendItemInfo(ConfigDataBackFlowRecommendItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		Priority_ = p1.Priority_;
		Conditions_ = p1.Conditions_.Clone();
		CharConditions_ = p1.CharConditions_.Clone();
		DropItems_ = p1.DropItems_.Clone();
		RecommonTag_ = p1.RecommonTag_.Clone();
		TitleStrKey_ = p1.TitleStrKey_;
		SubTitleStrKey_ = p1.SubTitleStrKey_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowRecommendItemInfo Clone()
	{
		return new ConfigDataBackFlowRecommendItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowRecommendItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowRecommendItemInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (Priority != p1.Priority)
		{
			return false;
		}
		if (!Conditions_.Equals(p1.Conditions_))
		{
			return false;
		}
		if (!CharConditions_.Equals(p1.CharConditions_))
		{
			return false;
		}
		if (!DropItems_.Equals(p1.DropItems_))
		{
			return false;
		}
		if (!RecommonTag_.Equals(p1.RecommonTag_))
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (SubTitleStrKey != p1.SubTitleStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
		if (Type != BackFlowRecommendType.BackFlowRecommendType_None)
		{
			num ^= Type.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		num ^= Conditions_.GetHashCode();
		num ^= CharConditions_.GetHashCode();
		num ^= DropItems_.GetHashCode();
		num ^= RecommonTag_.GetHashCode();
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (SubTitleStrKey.Length != 0)
		{
			num ^= SubTitleStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (Type != BackFlowRecommendType.BackFlowRecommendType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		if (Priority != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Priority);
		}
		Conditions_.WriteTo(p1, _repeated_Conditions_codec);
		CharConditions_.WriteTo(p1, _repeated_CharConditions_codec);
		DropItems_.WriteTo(p1, _repeated_DropItems_codec);
		RecommonTag_.WriteTo(p1, _repeated_RecommonTag_codec);
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(TitleStrKey);
		}
		if (SubTitleStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(SubTitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescriptionStrKey);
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
		if (Type != BackFlowRecommendType.BackFlowRecommendType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		num += Conditions_.CalculateSize(_repeated_Conditions_codec);
		num += CharConditions_.CalculateSize(_repeated_CharConditions_codec);
		num += DropItems_.CalculateSize(_repeated_DropItems_codec);
		num += RecommonTag_.CalculateSize(_repeated_RecommonTag_codec);
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (SubTitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SubTitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowRecommendItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != BackFlowRecommendType.BackFlowRecommendType_None)
		{
			Type = p1.Type;
		}
		if (p1.Priority != 0)
		{
			Priority = p1.Priority;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(p1.Conditions_);
			if (Conditions_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				Conditions_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			Conditions_.Add(p1.Conditions_);
		}
		if (CharConditions_ == CommonFields.DefaultCharConditionInfos)
		{
			CharConditions_ = CommonFields.TempCharConditionInfos;
			CharConditions_.Add(p1.CharConditions_);
			if (CharConditions_.Count != 0)
			{
				CommonFields.TempCharConditionInfos = new RepeatedField<CharConditionInfo>();
			}
			else
			{
				CharConditions_ = CommonFields.DefaultCharConditionInfos;
			}
		}
		else
		{
			CharConditions_.Add(p1.CharConditions_);
		}
		if (DropItems_ == CommonFields.DefaultInts)
		{
			DropItems_ = CommonFields.TempInts;
			DropItems_.Add(p1.DropItems_);
			if (DropItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropItems_.Add(p1.DropItems_);
		}
		if (RecommonTag_ == CommonFields.DefaultBackFlowRecommendTags)
		{
			RecommonTag_ = CommonFields.TempBackFlowRecommendTags;
			RecommonTag_.Add(p1.RecommonTag_);
			if (RecommonTag_.Count != 0)
			{
				CommonFields.TempBackFlowRecommendTags = new RepeatedField<BackFlowRecommendTag>();
			}
			else
			{
				RecommonTag_ = CommonFields.DefaultBackFlowRecommendTags;
			}
		}
		else
		{
			RecommonTag_.Add(p1.RecommonTag_);
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
		}
		if (p1.SubTitleStrKey.Length != 0)
		{
			SubTitleStrKey = p1.SubTitleStrKey;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				Type_ = (BackFlowRecommendType)p1.ReadEnum();
				break;
			case 32u:
				Priority = p1.ReadInt32();
				break;
			case 42u:
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
					if (Conditions_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						Conditions_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					Conditions_.AddEntriesFrom(p1, _repeated_Conditions_codec);
				}
				break;
			case 50u:
				if (CharConditions_ == CommonFields.DefaultCharConditionInfos)
				{
					CharConditions_ = CommonFields.TempCharConditionInfos;
					CharConditions_.AddEntriesFrom(p1, _repeated_CharConditions_codec);
					if (CharConditions_.Count != 0)
					{
						CommonFields.TempCharConditionInfos = new RepeatedField<CharConditionInfo>();
					}
					else
					{
						CharConditions_ = CommonFields.DefaultCharConditionInfos;
					}
				}
				else
				{
					CharConditions_.AddEntriesFrom(p1, _repeated_CharConditions_codec);
				}
				break;
			case 56u:
			case 58u:
				if (DropItems_ == CommonFields.DefaultInts)
				{
					DropItems_ = CommonFields.TempInts;
					DropItems_.AddEntriesFrom(p1, _repeated_DropItems_codec);
					if (DropItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropItems_.AddEntriesFrom(p1, _repeated_DropItems_codec);
				}
				break;
			case 64u:
			case 66u:
				if (RecommonTag_ == CommonFields.DefaultBackFlowRecommendTags)
				{
					RecommonTag_ = CommonFields.TempBackFlowRecommendTags;
					RecommonTag_.AddEntriesFrom(p1, _repeated_RecommonTag_codec);
					if (RecommonTag_.Count != 0)
					{
						CommonFields.TempBackFlowRecommendTags = new RepeatedField<BackFlowRecommendTag>();
					}
					else
					{
						RecommonTag_ = CommonFields.DefaultBackFlowRecommendTags;
					}
				}
				else
				{
					RecommonTag_.AddEntriesFrom(p1, _repeated_RecommonTag_codec);
				}
				break;
			case 74u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				SubTitleStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
