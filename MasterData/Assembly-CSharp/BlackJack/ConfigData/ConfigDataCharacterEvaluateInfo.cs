using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterEvaluateInfo : IMessage<ConfigDataCharacterEvaluateInfo>, IMessage, IEquatable<ConfigDataCharacterEvaluateInfo>, IDeepCloneable<ConfigDataCharacterEvaluateInfo>
{
	private static readonly MessageParser<ConfigDataCharacterEvaluateInfo> _parser = new MessageParser<ConfigDataCharacterEvaluateInfo>(() => new ConfigDataCharacterEvaluateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharMinLevelFieldNumber = 3;

	private int CharMinLevel_;

	public const int CharMaxLevelFieldNumber = 4;

	private int CharMaxLevel_;

	public const int WeaponQualityFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_WeaponQuality_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> WeaponQuality_ = CommonFields.DefaultInts;

	public const int WeaponQualityRFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_WeaponQualityR_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> WeaponQualityR_ = CommonFields.DefaultInts;

	public const int WeaponEnhanceListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_WeaponEnhanceList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> WeaponEnhanceList_ = CommonFields.DefaultInts;

	public const int EquipLevelFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_EquipLevel_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> EquipLevel_ = CommonFields.DefaultInts;

	public const int SoulLevelFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_SoulLevel_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> SoulLevel_ = CommonFields.DefaultInts;

	public const int DestinyLevelFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_DestinyLevel_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> DestinyLevel_ = CommonFields.DefaultInts;

	public const int StarFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_Star_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> Star_ = CommonFields.DefaultInts;

	public const int SSRPowerFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_SSRPower_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> SSRPower_ = CommonFields.DefaultInts;

	public const int SRPowerFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_SRPower_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> SRPower_ = CommonFields.DefaultInts;

	public const int RPowerFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_RPower_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> RPower_ = CommonFields.DefaultInts;

	public const int InnerMainBranchFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_InnerMainBranch_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> InnerMainBranch_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterEvaluateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterEvaluateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharMinLevel
	{
		get
		{
			return CharMinLevel_;
		}
		set
		{
			CharMinLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharMaxLevel
	{
		get
		{
			return CharMaxLevel_;
		}
		set
		{
			CharMaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WeaponQuality => WeaponQuality_;

	[DebuggerNonUserCode]
	public RepeatedField<int> WeaponQualityR => WeaponQualityR_;

	[DebuggerNonUserCode]
	public RepeatedField<int> WeaponEnhanceList => WeaponEnhanceList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EquipLevel => EquipLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SoulLevel => SoulLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DestinyLevel => DestinyLevel_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Star => Star_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SSRPower => SSRPower_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SRPower => SRPower_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RPower => RPower_;

	[DebuggerNonUserCode]
	public RepeatedField<int> InnerMainBranch => InnerMainBranch_;

	[DebuggerNonUserCode]
	public ConfigDataCharacterEvaluateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEvaluateInfo(ConfigDataCharacterEvaluateInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharMinLevel_ = p1.CharMinLevel_;
		CharMaxLevel_ = p1.CharMaxLevel_;
		WeaponQuality_ = p1.WeaponQuality_.Clone();
		WeaponQualityR_ = p1.WeaponQualityR_.Clone();
		WeaponEnhanceList_ = p1.WeaponEnhanceList_.Clone();
		EquipLevel_ = p1.EquipLevel_.Clone();
		SoulLevel_ = p1.SoulLevel_.Clone();
		DestinyLevel_ = p1.DestinyLevel_.Clone();
		Star_ = p1.Star_.Clone();
		SSRPower_ = p1.SSRPower_.Clone();
		SRPower_ = p1.SRPower_.Clone();
		RPower_ = p1.RPower_.Clone();
		InnerMainBranch_ = p1.InnerMainBranch_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterEvaluateInfo Clone()
	{
		return new ConfigDataCharacterEvaluateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterEvaluateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterEvaluateInfo p1)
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
		if (CharMinLevel != p1.CharMinLevel)
		{
			return false;
		}
		if (CharMaxLevel != p1.CharMaxLevel)
		{
			return false;
		}
		if (!WeaponQuality_.Equals(p1.WeaponQuality_))
		{
			return false;
		}
		if (!WeaponQualityR_.Equals(p1.WeaponQualityR_))
		{
			return false;
		}
		if (!WeaponEnhanceList_.Equals(p1.WeaponEnhanceList_))
		{
			return false;
		}
		if (!EquipLevel_.Equals(p1.EquipLevel_))
		{
			return false;
		}
		if (!SoulLevel_.Equals(p1.SoulLevel_))
		{
			return false;
		}
		if (!DestinyLevel_.Equals(p1.DestinyLevel_))
		{
			return false;
		}
		if (!Star_.Equals(p1.Star_))
		{
			return false;
		}
		if (!SSRPower_.Equals(p1.SSRPower_))
		{
			return false;
		}
		if (!SRPower_.Equals(p1.SRPower_))
		{
			return false;
		}
		if (!RPower_.Equals(p1.RPower_))
		{
			return false;
		}
		if (!InnerMainBranch_.Equals(p1.InnerMainBranch_))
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
		if (CharMinLevel != 0)
		{
			num ^= CharMinLevel.GetHashCode();
		}
		if (CharMaxLevel != 0)
		{
			num ^= CharMaxLevel.GetHashCode();
		}
		num ^= WeaponQuality_.GetHashCode();
		num ^= WeaponQualityR_.GetHashCode();
		num ^= WeaponEnhanceList_.GetHashCode();
		num ^= EquipLevel_.GetHashCode();
		num ^= SoulLevel_.GetHashCode();
		num ^= DestinyLevel_.GetHashCode();
		num ^= Star_.GetHashCode();
		num ^= SSRPower_.GetHashCode();
		num ^= SRPower_.GetHashCode();
		num ^= RPower_.GetHashCode();
		num ^= InnerMainBranch_.GetHashCode();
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
		if (CharMinLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharMinLevel);
		}
		if (CharMaxLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(CharMaxLevel);
		}
		WeaponQuality_.WriteTo(p1, _repeated_WeaponQuality_codec);
		WeaponQualityR_.WriteTo(p1, _repeated_WeaponQualityR_codec);
		WeaponEnhanceList_.WriteTo(p1, _repeated_WeaponEnhanceList_codec);
		EquipLevel_.WriteTo(p1, _repeated_EquipLevel_codec);
		SoulLevel_.WriteTo(p1, _repeated_SoulLevel_codec);
		DestinyLevel_.WriteTo(p1, _repeated_DestinyLevel_codec);
		Star_.WriteTo(p1, _repeated_Star_codec);
		SSRPower_.WriteTo(p1, _repeated_SSRPower_codec);
		SRPower_.WriteTo(p1, _repeated_SRPower_codec);
		RPower_.WriteTo(p1, _repeated_RPower_codec);
		InnerMainBranch_.WriteTo(p1, _repeated_InnerMainBranch_codec);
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
		if (CharMinLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharMinLevel);
		}
		if (CharMaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharMaxLevel);
		}
		num += WeaponQuality_.CalculateSize(_repeated_WeaponQuality_codec);
		num += WeaponQualityR_.CalculateSize(_repeated_WeaponQualityR_codec);
		num += WeaponEnhanceList_.CalculateSize(_repeated_WeaponEnhanceList_codec);
		num += EquipLevel_.CalculateSize(_repeated_EquipLevel_codec);
		num += SoulLevel_.CalculateSize(_repeated_SoulLevel_codec);
		num += DestinyLevel_.CalculateSize(_repeated_DestinyLevel_codec);
		num += Star_.CalculateSize(_repeated_Star_codec);
		num += SSRPower_.CalculateSize(_repeated_SSRPower_codec);
		num += SRPower_.CalculateSize(_repeated_SRPower_codec);
		num += RPower_.CalculateSize(_repeated_RPower_codec);
		num += InnerMainBranch_.CalculateSize(_repeated_InnerMainBranch_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterEvaluateInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharMinLevel != 0)
		{
			CharMinLevel = p1.CharMinLevel;
		}
		if (p1.CharMaxLevel != 0)
		{
			CharMaxLevel = p1.CharMaxLevel;
		}
		if (WeaponQuality_ == CommonFields.DefaultInts)
		{
			WeaponQuality_ = CommonFields.TempInts;
			WeaponQuality_.Add(p1.WeaponQuality_);
			if (WeaponQuality_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WeaponQuality_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WeaponQuality_.Add(p1.WeaponQuality_);
		}
		if (WeaponQualityR_ == CommonFields.DefaultInts)
		{
			WeaponQualityR_ = CommonFields.TempInts;
			WeaponQualityR_.Add(p1.WeaponQualityR_);
			if (WeaponQualityR_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WeaponQualityR_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WeaponQualityR_.Add(p1.WeaponQualityR_);
		}
		if (WeaponEnhanceList_ == CommonFields.DefaultInts)
		{
			WeaponEnhanceList_ = CommonFields.TempInts;
			WeaponEnhanceList_.Add(p1.WeaponEnhanceList_);
			if (WeaponEnhanceList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				WeaponEnhanceList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			WeaponEnhanceList_.Add(p1.WeaponEnhanceList_);
		}
		if (EquipLevel_ == CommonFields.DefaultInts)
		{
			EquipLevel_ = CommonFields.TempInts;
			EquipLevel_.Add(p1.EquipLevel_);
			if (EquipLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EquipLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EquipLevel_.Add(p1.EquipLevel_);
		}
		if (SoulLevel_ == CommonFields.DefaultInts)
		{
			SoulLevel_ = CommonFields.TempInts;
			SoulLevel_.Add(p1.SoulLevel_);
			if (SoulLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SoulLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SoulLevel_.Add(p1.SoulLevel_);
		}
		if (DestinyLevel_ == CommonFields.DefaultInts)
		{
			DestinyLevel_ = CommonFields.TempInts;
			DestinyLevel_.Add(p1.DestinyLevel_);
			if (DestinyLevel_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DestinyLevel_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DestinyLevel_.Add(p1.DestinyLevel_);
		}
		if (Star_ == CommonFields.DefaultInts)
		{
			Star_ = CommonFields.TempInts;
			Star_.Add(p1.Star_);
			if (Star_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Star_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Star_.Add(p1.Star_);
		}
		if (SSRPower_ == CommonFields.DefaultInts)
		{
			SSRPower_ = CommonFields.TempInts;
			SSRPower_.Add(p1.SSRPower_);
			if (SSRPower_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SSRPower_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SSRPower_.Add(p1.SSRPower_);
		}
		if (SRPower_ == CommonFields.DefaultInts)
		{
			SRPower_ = CommonFields.TempInts;
			SRPower_.Add(p1.SRPower_);
			if (SRPower_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SRPower_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SRPower_.Add(p1.SRPower_);
		}
		if (RPower_ == CommonFields.DefaultInts)
		{
			RPower_ = CommonFields.TempInts;
			RPower_.Add(p1.RPower_);
			if (RPower_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RPower_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RPower_.Add(p1.RPower_);
		}
		if (InnerMainBranch_ == CommonFields.DefaultInts)
		{
			InnerMainBranch_ = CommonFields.TempInts;
			InnerMainBranch_.Add(p1.InnerMainBranch_);
			if (InnerMainBranch_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InnerMainBranch_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InnerMainBranch_.Add(p1.InnerMainBranch_);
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
				CharMinLevel = p1.ReadInt32();
				break;
			case 32u:
				CharMaxLevel = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (WeaponQuality_ == CommonFields.DefaultInts)
				{
					WeaponQuality_ = CommonFields.TempInts;
					WeaponQuality_.AddEntriesFrom(p1, _repeated_WeaponQuality_codec);
					if (WeaponQuality_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WeaponQuality_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WeaponQuality_.AddEntriesFrom(p1, _repeated_WeaponQuality_codec);
				}
				break;
			case 48u:
			case 50u:
				if (WeaponQualityR_ == CommonFields.DefaultInts)
				{
					WeaponQualityR_ = CommonFields.TempInts;
					WeaponQualityR_.AddEntriesFrom(p1, _repeated_WeaponQualityR_codec);
					if (WeaponQualityR_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WeaponQualityR_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WeaponQualityR_.AddEntriesFrom(p1, _repeated_WeaponQualityR_codec);
				}
				break;
			case 56u:
			case 58u:
				if (WeaponEnhanceList_ == CommonFields.DefaultInts)
				{
					WeaponEnhanceList_ = CommonFields.TempInts;
					WeaponEnhanceList_.AddEntriesFrom(p1, _repeated_WeaponEnhanceList_codec);
					if (WeaponEnhanceList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						WeaponEnhanceList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					WeaponEnhanceList_.AddEntriesFrom(p1, _repeated_WeaponEnhanceList_codec);
				}
				break;
			case 64u:
			case 66u:
				if (EquipLevel_ == CommonFields.DefaultInts)
				{
					EquipLevel_ = CommonFields.TempInts;
					EquipLevel_.AddEntriesFrom(p1, _repeated_EquipLevel_codec);
					if (EquipLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EquipLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EquipLevel_.AddEntriesFrom(p1, _repeated_EquipLevel_codec);
				}
				break;
			case 72u:
			case 74u:
				if (SoulLevel_ == CommonFields.DefaultInts)
				{
					SoulLevel_ = CommonFields.TempInts;
					SoulLevel_.AddEntriesFrom(p1, _repeated_SoulLevel_codec);
					if (SoulLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SoulLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SoulLevel_.AddEntriesFrom(p1, _repeated_SoulLevel_codec);
				}
				break;
			case 80u:
			case 82u:
				if (DestinyLevel_ == CommonFields.DefaultInts)
				{
					DestinyLevel_ = CommonFields.TempInts;
					DestinyLevel_.AddEntriesFrom(p1, _repeated_DestinyLevel_codec);
					if (DestinyLevel_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DestinyLevel_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DestinyLevel_.AddEntriesFrom(p1, _repeated_DestinyLevel_codec);
				}
				break;
			case 88u:
			case 90u:
				if (Star_ == CommonFields.DefaultInts)
				{
					Star_ = CommonFields.TempInts;
					Star_.AddEntriesFrom(p1, _repeated_Star_codec);
					if (Star_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Star_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Star_.AddEntriesFrom(p1, _repeated_Star_codec);
				}
				break;
			case 96u:
			case 98u:
				if (SSRPower_ == CommonFields.DefaultInts)
				{
					SSRPower_ = CommonFields.TempInts;
					SSRPower_.AddEntriesFrom(p1, _repeated_SSRPower_codec);
					if (SSRPower_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SSRPower_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SSRPower_.AddEntriesFrom(p1, _repeated_SSRPower_codec);
				}
				break;
			case 104u:
			case 106u:
				if (SRPower_ == CommonFields.DefaultInts)
				{
					SRPower_ = CommonFields.TempInts;
					SRPower_.AddEntriesFrom(p1, _repeated_SRPower_codec);
					if (SRPower_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SRPower_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SRPower_.AddEntriesFrom(p1, _repeated_SRPower_codec);
				}
				break;
			case 112u:
			case 114u:
				if (RPower_ == CommonFields.DefaultInts)
				{
					RPower_ = CommonFields.TempInts;
					RPower_.AddEntriesFrom(p1, _repeated_RPower_codec);
					if (RPower_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RPower_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RPower_.AddEntriesFrom(p1, _repeated_RPower_codec);
				}
				break;
			case 120u:
			case 122u:
				if (InnerMainBranch_ == CommonFields.DefaultInts)
				{
					InnerMainBranch_ = CommonFields.TempInts;
					InnerMainBranch_.AddEntriesFrom(p1, _repeated_InnerMainBranch_codec);
					if (InnerMainBranch_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InnerMainBranch_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InnerMainBranch_.AddEntriesFrom(p1, _repeated_InnerMainBranch_codec);
				}
				break;
			}
		}
	}
}
