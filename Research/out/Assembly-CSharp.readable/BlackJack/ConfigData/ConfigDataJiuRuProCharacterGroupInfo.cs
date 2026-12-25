using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProCharacterGroupInfo : IMessage<ConfigDataJiuRuProCharacterGroupInfo>, IMessage, IEquatable<ConfigDataJiuRuProCharacterGroupInfo>, IDeepCloneable<ConfigDataJiuRuProCharacterGroupInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProCharacterGroupInfo> _parser = new MessageParser<ConfigDataJiuRuProCharacterGroupInfo>(() => new ConfigDataJiuRuProCharacterGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterGroupTypeFieldNumber = 3;

	private JiuRuProCharacterGroupType CharacterGroupType_;

	public const int NormalCharacterListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NormalCharacterList_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NormalCharacterList_ = CommonFields.DefaultInts;

	public const int NormalCountFieldNumber = 5;

	private int NormalCount_;

	public const int RareCharacterListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_RareCharacterList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> RareCharacterList_ = CommonFields.DefaultInts;

	public const int RareCountFieldNumber = 7;

	private int RareCount_;

	public const int HeroCharacterListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_HeroCharacterList_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> HeroCharacterList_ = CommonFields.DefaultInts;

	public const int HeroCountFieldNumber = 9;

	private int HeroCount_;

	public const int FacilitieListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_FacilitieList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> FacilitieList_ = CommonFields.DefaultInts;

	public const int FacilitieCountFieldNumber = 11;

	private int FacilitieCount_;

	public const int RandomCharacterListFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_RandomCharacterList_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> RandomCharacterList_ = CommonFields.DefaultInts;

	public const int AffixIdFieldNumber = 13;

	private int AffixId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProCharacterGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProCharacterGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JiuRuProCharacterGroupType CharacterGroupType
	{
		get
		{
			return CharacterGroupType_;
		}
		set
		{
			CharacterGroupType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NormalCharacterList => NormalCharacterList_;

	[DebuggerNonUserCode]
	public int NormalCount
	{
		get
		{
			return NormalCount_;
		}
		set
		{
			NormalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RareCharacterList => RareCharacterList_;

	[DebuggerNonUserCode]
	public int RareCount
	{
		get
		{
			return RareCount_;
		}
		set
		{
			RareCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HeroCharacterList => HeroCharacterList_;

	[DebuggerNonUserCode]
	public int HeroCount
	{
		get
		{
			return HeroCount_;
		}
		set
		{
			HeroCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FacilitieList => FacilitieList_;

	[DebuggerNonUserCode]
	public int FacilitieCount
	{
		get
		{
			return FacilitieCount_;
		}
		set
		{
			FacilitieCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomCharacterList => RandomCharacterList_;

	[DebuggerNonUserCode]
	public int AffixId
	{
		get
		{
			return AffixId_;
		}
		set
		{
			AffixId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProCharacterGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProCharacterGroupInfo(ConfigDataJiuRuProCharacterGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterGroupType_ = p1.CharacterGroupType_;
		NormalCharacterList_ = p1.NormalCharacterList_.Clone();
		NormalCount_ = p1.NormalCount_;
		RareCharacterList_ = p1.RareCharacterList_.Clone();
		RareCount_ = p1.RareCount_;
		HeroCharacterList_ = p1.HeroCharacterList_.Clone();
		HeroCount_ = p1.HeroCount_;
		FacilitieList_ = p1.FacilitieList_.Clone();
		FacilitieCount_ = p1.FacilitieCount_;
		RandomCharacterList_ = p1.RandomCharacterList_.Clone();
		AffixId_ = p1.AffixId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProCharacterGroupInfo Clone()
	{
		return new ConfigDataJiuRuProCharacterGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProCharacterGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProCharacterGroupInfo p1)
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
		if (CharacterGroupType != p1.CharacterGroupType)
		{
			return false;
		}
		if (!NormalCharacterList_.Equals(p1.NormalCharacterList_))
		{
			return false;
		}
		if (NormalCount != p1.NormalCount)
		{
			return false;
		}
		if (!RareCharacterList_.Equals(p1.RareCharacterList_))
		{
			return false;
		}
		if (RareCount != p1.RareCount)
		{
			return false;
		}
		if (!HeroCharacterList_.Equals(p1.HeroCharacterList_))
		{
			return false;
		}
		if (HeroCount != p1.HeroCount)
		{
			return false;
		}
		if (!FacilitieList_.Equals(p1.FacilitieList_))
		{
			return false;
		}
		if (FacilitieCount != p1.FacilitieCount)
		{
			return false;
		}
		if (!RandomCharacterList_.Equals(p1.RandomCharacterList_))
		{
			return false;
		}
		if (AffixId != p1.AffixId)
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
		if (CharacterGroupType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			num ^= CharacterGroupType.GetHashCode();
		}
		num ^= NormalCharacterList_.GetHashCode();
		if (NormalCount != 0)
		{
			num ^= NormalCount.GetHashCode();
		}
		num ^= RareCharacterList_.GetHashCode();
		if (RareCount != 0)
		{
			num ^= RareCount.GetHashCode();
		}
		num ^= HeroCharacterList_.GetHashCode();
		if (HeroCount != 0)
		{
			num ^= HeroCount.GetHashCode();
		}
		num ^= FacilitieList_.GetHashCode();
		if (FacilitieCount != 0)
		{
			num ^= FacilitieCount.GetHashCode();
		}
		num ^= RandomCharacterList_.GetHashCode();
		if (AffixId != 0)
		{
			num ^= AffixId.GetHashCode();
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
		if (CharacterGroupType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)CharacterGroupType);
		}
		NormalCharacterList_.WriteTo(p1, _repeated_NormalCharacterList_codec);
		if (NormalCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NormalCount);
		}
		RareCharacterList_.WriteTo(p1, _repeated_RareCharacterList_codec);
		if (RareCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RareCount);
		}
		HeroCharacterList_.WriteTo(p1, _repeated_HeroCharacterList_codec);
		if (HeroCount != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(HeroCount);
		}
		FacilitieList_.WriteTo(p1, _repeated_FacilitieList_codec);
		if (FacilitieCount != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(FacilitieCount);
		}
		RandomCharacterList_.WriteTo(p1, _repeated_RandomCharacterList_codec);
		if (AffixId != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(AffixId);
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
		if (CharacterGroupType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CharacterGroupType);
		}
		num += NormalCharacterList_.CalculateSize(_repeated_NormalCharacterList_codec);
		if (NormalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalCount);
		}
		num += RareCharacterList_.CalculateSize(_repeated_RareCharacterList_codec);
		if (RareCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RareCount);
		}
		num += HeroCharacterList_.CalculateSize(_repeated_HeroCharacterList_codec);
		if (HeroCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeroCount);
		}
		num += FacilitieList_.CalculateSize(_repeated_FacilitieList_codec);
		if (FacilitieCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FacilitieCount);
		}
		num += RandomCharacterList_.CalculateSize(_repeated_RandomCharacterList_codec);
		if (AffixId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AffixId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProCharacterGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharacterGroupType != JiuRuProCharacterGroupType.JiuRuProCharacterGroupType_Normal)
		{
			CharacterGroupType = p1.CharacterGroupType;
		}
		if (NormalCharacterList_ == CommonFields.DefaultInts)
		{
			NormalCharacterList_ = CommonFields.TempInts;
			NormalCharacterList_.Add(p1.NormalCharacterList_);
			if (NormalCharacterList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NormalCharacterList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NormalCharacterList_.Add(p1.NormalCharacterList_);
		}
		if (p1.NormalCount != 0)
		{
			NormalCount = p1.NormalCount;
		}
		if (RareCharacterList_ == CommonFields.DefaultInts)
		{
			RareCharacterList_ = CommonFields.TempInts;
			RareCharacterList_.Add(p1.RareCharacterList_);
			if (RareCharacterList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RareCharacterList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RareCharacterList_.Add(p1.RareCharacterList_);
		}
		if (p1.RareCount != 0)
		{
			RareCount = p1.RareCount;
		}
		if (HeroCharacterList_ == CommonFields.DefaultInts)
		{
			HeroCharacterList_ = CommonFields.TempInts;
			HeroCharacterList_.Add(p1.HeroCharacterList_);
			if (HeroCharacterList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				HeroCharacterList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			HeroCharacterList_.Add(p1.HeroCharacterList_);
		}
		if (p1.HeroCount != 0)
		{
			HeroCount = p1.HeroCount;
		}
		if (FacilitieList_ == CommonFields.DefaultInts)
		{
			FacilitieList_ = CommonFields.TempInts;
			FacilitieList_.Add(p1.FacilitieList_);
			if (FacilitieList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FacilitieList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FacilitieList_.Add(p1.FacilitieList_);
		}
		if (p1.FacilitieCount != 0)
		{
			FacilitieCount = p1.FacilitieCount;
		}
		if (RandomCharacterList_ == CommonFields.DefaultInts)
		{
			RandomCharacterList_ = CommonFields.TempInts;
			RandomCharacterList_.Add(p1.RandomCharacterList_);
			if (RandomCharacterList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomCharacterList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomCharacterList_.Add(p1.RandomCharacterList_);
		}
		if (p1.AffixId != 0)
		{
			AffixId = p1.AffixId;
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
				CharacterGroupType_ = (JiuRuProCharacterGroupType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (NormalCharacterList_ == CommonFields.DefaultInts)
				{
					NormalCharacterList_ = CommonFields.TempInts;
					NormalCharacterList_.AddEntriesFrom(p1, _repeated_NormalCharacterList_codec);
					if (NormalCharacterList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NormalCharacterList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NormalCharacterList_.AddEntriesFrom(p1, _repeated_NormalCharacterList_codec);
				}
				break;
			case 40u:
				NormalCount = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (RareCharacterList_ == CommonFields.DefaultInts)
				{
					RareCharacterList_ = CommonFields.TempInts;
					RareCharacterList_.AddEntriesFrom(p1, _repeated_RareCharacterList_codec);
					if (RareCharacterList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RareCharacterList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RareCharacterList_.AddEntriesFrom(p1, _repeated_RareCharacterList_codec);
				}
				break;
			case 56u:
				RareCount = p1.ReadInt32();
				break;
			case 64u:
			case 66u:
				if (HeroCharacterList_ == CommonFields.DefaultInts)
				{
					HeroCharacterList_ = CommonFields.TempInts;
					HeroCharacterList_.AddEntriesFrom(p1, _repeated_HeroCharacterList_codec);
					if (HeroCharacterList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						HeroCharacterList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					HeroCharacterList_.AddEntriesFrom(p1, _repeated_HeroCharacterList_codec);
				}
				break;
			case 72u:
				HeroCount = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (FacilitieList_ == CommonFields.DefaultInts)
				{
					FacilitieList_ = CommonFields.TempInts;
					FacilitieList_.AddEntriesFrom(p1, _repeated_FacilitieList_codec);
					if (FacilitieList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FacilitieList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FacilitieList_.AddEntriesFrom(p1, _repeated_FacilitieList_codec);
				}
				break;
			case 88u:
				FacilitieCount = p1.ReadInt32();
				break;
			case 96u:
			case 98u:
				if (RandomCharacterList_ == CommonFields.DefaultInts)
				{
					RandomCharacterList_ = CommonFields.TempInts;
					RandomCharacterList_.AddEntriesFrom(p1, _repeated_RandomCharacterList_codec);
					if (RandomCharacterList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomCharacterList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomCharacterList_.AddEntriesFrom(p1, _repeated_RandomCharacterList_codec);
				}
				break;
			case 104u:
				AffixId = p1.ReadInt32();
				break;
			}
		}
	}
}
