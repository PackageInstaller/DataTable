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

	private static readonly FieldCodec<BackFlowRecommendTag> _repeated_RecommonTag_codec = FieldCodec.ForEnum(66u, (BackFlowRecommendTag result) => (int)result, (int result) => (BackFlowRecommendTag)result);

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

	public string Title => ConfigDataUtils._0024kGb(TitleStrKey);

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

	public string SubTitle => ConfigDataUtils._0024kGb(SubTitleStrKey);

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

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBackFlowRecommendItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowRecommendItemInfo(ConfigDataBackFlowRecommendItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		Priority_ = _1.Priority_;
		Conditions_ = _1.Conditions_.Clone();
		CharConditions_ = _1.CharConditions_.Clone();
		DropItems_ = _1.DropItems_.Clone();
		RecommonTag_ = _1.RecommonTag_.Clone();
		TitleStrKey_ = _1.TitleStrKey_;
		SubTitleStrKey_ = _1.SubTitleStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowRecommendItemInfo Clone()
	{
		return new ConfigDataBackFlowRecommendItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBackFlowRecommendItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowRecommendItemInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (Priority != _1.Priority)
		{
			return false;
		}
		if (!Conditions_.Equals(_1.Conditions_))
		{
			return false;
		}
		if (!CharConditions_.Equals(_1.CharConditions_))
		{
			return false;
		}
		if (!DropItems_.Equals(_1.DropItems_))
		{
			return false;
		}
		if (!RecommonTag_.Equals(_1.RecommonTag_))
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (SubTitleStrKey != _1.SubTitleStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Type != BackFlowRecommendType.BackFlowRecommendType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		if (Priority != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Priority);
		}
		Conditions_.WriteTo(_1, _repeated_Conditions_codec);
		CharConditions_.WriteTo(_1, _repeated_CharConditions_codec);
		DropItems_.WriteTo(_1, _repeated_DropItems_codec);
		RecommonTag_.WriteTo(_1, _repeated_RecommonTag_codec);
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(TitleStrKey);
		}
		if (SubTitleStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(SubTitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataBackFlowRecommendItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != BackFlowRecommendType.BackFlowRecommendType_None)
		{
			Type = _1.Type;
		}
		if (_1.Priority != 0)
		{
			Priority = _1.Priority;
		}
		if (Conditions_ == CommonFields.DefaultConditionInfos)
		{
			Conditions_ = CommonFields.TempConditionInfos;
			Conditions_.Add(_1.Conditions_);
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
			Conditions_.Add(_1.Conditions_);
		}
		if (CharConditions_ == CommonFields.DefaultCharConditionInfos)
		{
			CharConditions_ = CommonFields.TempCharConditionInfos;
			CharConditions_.Add(_1.CharConditions_);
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
			CharConditions_.Add(_1.CharConditions_);
		}
		if (DropItems_ == CommonFields.DefaultInts)
		{
			DropItems_ = CommonFields.TempInts;
			DropItems_.Add(_1.DropItems_);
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
			DropItems_.Add(_1.DropItems_);
		}
		if (RecommonTag_ == CommonFields.DefaultBackFlowRecommendTags)
		{
			RecommonTag_ = CommonFields.TempBackFlowRecommendTags;
			RecommonTag_.Add(_1.RecommonTag_);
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
			RecommonTag_.Add(_1.RecommonTag_);
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
		}
		if (_1.SubTitleStrKey.Length != 0)
		{
			SubTitleStrKey = _1.SubTitleStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				Type_ = (BackFlowRecommendType)_1.ReadEnum();
				break;
			case 32u:
				Priority = _1.ReadInt32();
				break;
			case 42u:
				if (Conditions_ == CommonFields.DefaultConditionInfos)
				{
					Conditions_ = CommonFields.TempConditionInfos;
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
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
					Conditions_.AddEntriesFrom(_1, _repeated_Conditions_codec);
				}
				break;
			case 50u:
				if (CharConditions_ == CommonFields.DefaultCharConditionInfos)
				{
					CharConditions_ = CommonFields.TempCharConditionInfos;
					CharConditions_.AddEntriesFrom(_1, _repeated_CharConditions_codec);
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
					CharConditions_.AddEntriesFrom(_1, _repeated_CharConditions_codec);
				}
				break;
			case 56u:
			case 58u:
				if (DropItems_ == CommonFields.DefaultInts)
				{
					DropItems_ = CommonFields.TempInts;
					DropItems_.AddEntriesFrom(_1, _repeated_DropItems_codec);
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
					DropItems_.AddEntriesFrom(_1, _repeated_DropItems_codec);
				}
				break;
			case 64u:
			case 66u:
				if (RecommonTag_ == CommonFields.DefaultBackFlowRecommendTags)
				{
					RecommonTag_ = CommonFields.TempBackFlowRecommendTags;
					RecommonTag_.AddEntriesFrom(_1, _repeated_RecommonTag_codec);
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
					RecommonTag_.AddEntriesFrom(_1, _repeated_RecommonTag_codec);
				}
				break;
			case 74u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				SubTitleStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
