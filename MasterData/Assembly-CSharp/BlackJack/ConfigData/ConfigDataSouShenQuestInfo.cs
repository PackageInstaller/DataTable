using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenQuestInfo : IMessage<ConfigDataSouShenQuestInfo>, IMessage, IEquatable<ConfigDataSouShenQuestInfo>, IDeepCloneable<ConfigDataSouShenQuestInfo>
{
	private static readonly MessageParser<ConfigDataSouShenQuestInfo> _parser = new MessageParser<ConfigDataSouShenQuestInfo>(() => new ConfigDataSouShenQuestInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AreaFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Area_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Area_ = CommonFields.DefaultInts;

	public const int ShowConditionListFieldNumber = 4;

	private static readonly FieldCodec<SouShenExploreEventUnlockCondition> _repeated_ShowConditionList_codec = FieldCodec.ForMessage(34u, SouShenExploreEventUnlockCondition.Parser);

	private RepeatedField<SouShenExploreEventUnlockCondition> ShowConditionList_ = CommonFields.DefaultSouShenExploreEventUnlockConditions;

	public const int Param1FieldNumber = 5;

	private int Param1_;

	public const int DisapperEventListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_DisapperEventList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> DisapperEventList_ = CommonFields.DefaultInts;

	public const int IsMasterFieldNumber = 7;

	private bool IsMaster_;

	public const int IsCountdownFieldNumber = 8;

	private bool IsCountdown_;

	public const int WordsStrKeyFieldNumber = 9;

	private string WordsStrKey_ = "";

	public const int FixedTimeWordsStrKeyFieldNumber = 10;

	private string FixedTimeWordsStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenQuestInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenQuestInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Area => Area_;

	[DebuggerNonUserCode]
	public RepeatedField<SouShenExploreEventUnlockCondition> ShowConditionList => ShowConditionList_;

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DisapperEventList => DisapperEventList_;

	[DebuggerNonUserCode]
	public bool IsMaster
	{
		get
		{
			return IsMaster_;
		}
		set
		{
			IsMaster_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCountdown
	{
		get
		{
			return IsCountdown_;
		}
		set
		{
			IsCountdown_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string WordsStrKey
	{
		get
		{
			return WordsStrKey_;
		}
		set
		{
			WordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Words => ConfigDataUtils._0024Shb(WordsStrKey);

	[DebuggerNonUserCode]
	public string FixedTimeWordsStrKey
	{
		get
		{
			return FixedTimeWordsStrKey_;
		}
		set
		{
			FixedTimeWordsStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string FixedTimeWords => ConfigDataUtils._0024Shb(FixedTimeWordsStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenQuestInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenQuestInfo(ConfigDataSouShenQuestInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Area_ = p1.Area_.Clone();
		ShowConditionList_ = p1.ShowConditionList_.Clone();
		Param1_ = p1.Param1_;
		DisapperEventList_ = p1.DisapperEventList_.Clone();
		IsMaster_ = p1.IsMaster_;
		IsCountdown_ = p1.IsCountdown_;
		WordsStrKey_ = p1.WordsStrKey_;
		FixedTimeWordsStrKey_ = p1.FixedTimeWordsStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenQuestInfo Clone()
	{
		return new ConfigDataSouShenQuestInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenQuestInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenQuestInfo p1)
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
		if (!Area_.Equals(p1.Area_))
		{
			return false;
		}
		if (!ShowConditionList_.Equals(p1.ShowConditionList_))
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (!DisapperEventList_.Equals(p1.DisapperEventList_))
		{
			return false;
		}
		if (IsMaster != p1.IsMaster)
		{
			return false;
		}
		if (IsCountdown != p1.IsCountdown)
		{
			return false;
		}
		if (WordsStrKey != p1.WordsStrKey)
		{
			return false;
		}
		if (FixedTimeWordsStrKey != p1.FixedTimeWordsStrKey)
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
		num ^= Area_.GetHashCode();
		num ^= ShowConditionList_.GetHashCode();
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		num ^= DisapperEventList_.GetHashCode();
		if (IsMaster)
		{
			num ^= IsMaster.GetHashCode();
		}
		if (IsCountdown)
		{
			num ^= IsCountdown.GetHashCode();
		}
		if (WordsStrKey.Length != 0)
		{
			num ^= WordsStrKey.GetHashCode();
		}
		if (FixedTimeWordsStrKey.Length != 0)
		{
			num ^= FixedTimeWordsStrKey.GetHashCode();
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
		Area_.WriteTo(p1, _repeated_Area_codec);
		ShowConditionList_.WriteTo(p1, _repeated_ShowConditionList_codec);
		if (Param1 != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Param1);
		}
		DisapperEventList_.WriteTo(p1, _repeated_DisapperEventList_codec);
		if (IsMaster)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsMaster);
		}
		if (IsCountdown)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsCountdown);
		}
		if (WordsStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(WordsStrKey);
		}
		if (FixedTimeWordsStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(FixedTimeWordsStrKey);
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
		num += Area_.CalculateSize(_repeated_Area_codec);
		num += ShowConditionList_.CalculateSize(_repeated_ShowConditionList_codec);
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		num += DisapperEventList_.CalculateSize(_repeated_DisapperEventList_codec);
		if (IsMaster)
		{
			num += 2;
		}
		if (IsCountdown)
		{
			num += 2;
		}
		if (WordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(WordsStrKey);
		}
		if (FixedTimeWordsStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FixedTimeWordsStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenQuestInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Area_ == CommonFields.DefaultInts)
		{
			Area_ = CommonFields.TempInts;
			Area_.Add(p1.Area_);
			if (Area_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Area_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Area_.Add(p1.Area_);
		}
		if (ShowConditionList_ == CommonFields.DefaultSouShenExploreEventUnlockConditions)
		{
			ShowConditionList_ = CommonFields.TempSouShenExploreEventUnlockConditions;
			ShowConditionList_.Add(p1.ShowConditionList_);
			if (ShowConditionList_.Count != 0)
			{
				CommonFields.TempSouShenExploreEventUnlockConditions = new RepeatedField<SouShenExploreEventUnlockCondition>();
			}
			else
			{
				ShowConditionList_ = CommonFields.DefaultSouShenExploreEventUnlockConditions;
			}
		}
		else
		{
			ShowConditionList_.Add(p1.ShowConditionList_);
		}
		if (p1.Param1 != 0)
		{
			Param1 = p1.Param1;
		}
		if (DisapperEventList_ == CommonFields.DefaultInts)
		{
			DisapperEventList_ = CommonFields.TempInts;
			DisapperEventList_.Add(p1.DisapperEventList_);
			if (DisapperEventList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DisapperEventList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DisapperEventList_.Add(p1.DisapperEventList_);
		}
		if (p1.IsMaster)
		{
			IsMaster = p1.IsMaster;
		}
		if (p1.IsCountdown)
		{
			IsCountdown = p1.IsCountdown;
		}
		if (p1.WordsStrKey.Length != 0)
		{
			WordsStrKey = p1.WordsStrKey;
		}
		if (p1.FixedTimeWordsStrKey.Length != 0)
		{
			FixedTimeWordsStrKey = p1.FixedTimeWordsStrKey;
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
			case 26u:
				if (Area_ == CommonFields.DefaultInts)
				{
					Area_ = CommonFields.TempInts;
					Area_.AddEntriesFrom(p1, _repeated_Area_codec);
					if (Area_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Area_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Area_.AddEntriesFrom(p1, _repeated_Area_codec);
				}
				break;
			case 34u:
				if (ShowConditionList_ == CommonFields.DefaultSouShenExploreEventUnlockConditions)
				{
					ShowConditionList_ = CommonFields.TempSouShenExploreEventUnlockConditions;
					ShowConditionList_.AddEntriesFrom(p1, _repeated_ShowConditionList_codec);
					if (ShowConditionList_.Count != 0)
					{
						CommonFields.TempSouShenExploreEventUnlockConditions = new RepeatedField<SouShenExploreEventUnlockCondition>();
					}
					else
					{
						ShowConditionList_ = CommonFields.DefaultSouShenExploreEventUnlockConditions;
					}
				}
				else
				{
					ShowConditionList_.AddEntriesFrom(p1, _repeated_ShowConditionList_codec);
				}
				break;
			case 40u:
				Param1 = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (DisapperEventList_ == CommonFields.DefaultInts)
				{
					DisapperEventList_ = CommonFields.TempInts;
					DisapperEventList_.AddEntriesFrom(p1, _repeated_DisapperEventList_codec);
					if (DisapperEventList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DisapperEventList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DisapperEventList_.AddEntriesFrom(p1, _repeated_DisapperEventList_codec);
				}
				break;
			case 56u:
				IsMaster = p1.ReadBool();
				break;
			case 64u:
				IsCountdown = p1.ReadBool();
				break;
			case 74u:
				WordsStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				FixedTimeWordsStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
