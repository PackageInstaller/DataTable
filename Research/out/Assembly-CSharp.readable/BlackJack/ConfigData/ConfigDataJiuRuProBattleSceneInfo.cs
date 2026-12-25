using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataJiuRuProBattleSceneInfo : IMessage<ConfigDataJiuRuProBattleSceneInfo>, IMessage, IEquatable<ConfigDataJiuRuProBattleSceneInfo>, IDeepCloneable<ConfigDataJiuRuProBattleSceneInfo>
{
	private static readonly MessageParser<ConfigDataJiuRuProBattleSceneInfo> _parser = new MessageParser<ConfigDataJiuRuProBattleSceneInfo>(() => new ConfigDataJiuRuProBattleSceneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupIdFieldNumber = 3;

	private int GroupId_;

	public const int RandomAreaParam1FieldNumber = 4;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaParam1_codec = FieldCodec.ForMessage(34u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaParam1_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaParam2FieldNumber = 5;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaParam2_codec = FieldCodec.ForMessage(42u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaParam2_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaParam3FieldNumber = 6;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaParam3_codec = FieldCodec.ForMessage(50u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaParam3_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaParam4FieldNumber = 7;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaParam4_codec = FieldCodec.ForMessage(58u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaParam4_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaParam5FieldNumber = 8;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaParam5_codec = FieldCodec.ForMessage(66u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaParam5_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaParam6FieldNumber = 9;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaParam6_codec = FieldCodec.ForMessage(74u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaParam6_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaForHeroFieldNumber = 10;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaForHero_codec = FieldCodec.ForMessage(82u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaForHero_ = CommonFields.DefaultConfActorPoses;

	public const int RandomAreaForFacilitieFieldNumber = 11;

	private static readonly FieldCodec<ConfActorPose> _repeated_RandomAreaForFacilitie_codec = FieldCodec.ForMessage(90u, ConfActorPose.Parser);

	private RepeatedField<ConfActorPose> RandomAreaForFacilitie_ = CommonFields.DefaultConfActorPoses;

	public const int RandomSummonNormalGroupFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_RandomSummonNormalGroup_codec = FieldCodec.ForInt32(98u);

	private RepeatedField<int> RandomSummonNormalGroup_ = CommonFields.DefaultInts;

	public const int RandomSummonRareGroupFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_RandomSummonRareGroup_codec = FieldCodec.ForInt32(106u);

	private RepeatedField<int> RandomSummonRareGroup_ = CommonFields.DefaultInts;

	public const int RandomSummonHeroGroupFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_RandomSummonHeroGroup_codec = FieldCodec.ForInt32(114u);

	private RepeatedField<int> RandomSummonHeroGroup_ = CommonFields.DefaultInts;

	public const int RandomSummonFacilitieGroupFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_RandomSummonFacilitieGroup_codec = FieldCodec.ForInt32(122u);

	private RepeatedField<int> RandomSummonFacilitieGroup_ = CommonFields.DefaultInts;

	public const int GroupRefreshRuleFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_GroupRefreshRule_codec = FieldCodec.ForInt32(130u);

	private RepeatedField<int> GroupRefreshRule_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataJiuRuProBattleSceneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataJiuRuProBattleSceneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaParam1 => RandomAreaParam1_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaParam2 => RandomAreaParam2_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaParam3 => RandomAreaParam3_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaParam4 => RandomAreaParam4_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaParam5 => RandomAreaParam5_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaParam6 => RandomAreaParam6_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaForHero => RandomAreaForHero_;

	[DebuggerNonUserCode]
	public RepeatedField<ConfActorPose> RandomAreaForFacilitie => RandomAreaForFacilitie_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomSummonNormalGroup => RandomSummonNormalGroup_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomSummonRareGroup => RandomSummonRareGroup_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomSummonHeroGroup => RandomSummonHeroGroup_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RandomSummonFacilitieGroup => RandomSummonFacilitieGroup_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GroupRefreshRule => GroupRefreshRule_;

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProBattleSceneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProBattleSceneInfo(ConfigDataJiuRuProBattleSceneInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GroupId_ = p1.GroupId_;
		RandomAreaParam1_ = p1.RandomAreaParam1_.Clone();
		RandomAreaParam2_ = p1.RandomAreaParam2_.Clone();
		RandomAreaParam3_ = p1.RandomAreaParam3_.Clone();
		RandomAreaParam4_ = p1.RandomAreaParam4_.Clone();
		RandomAreaParam5_ = p1.RandomAreaParam5_.Clone();
		RandomAreaParam6_ = p1.RandomAreaParam6_.Clone();
		RandomAreaForHero_ = p1.RandomAreaForHero_.Clone();
		RandomAreaForFacilitie_ = p1.RandomAreaForFacilitie_.Clone();
		RandomSummonNormalGroup_ = p1.RandomSummonNormalGroup_.Clone();
		RandomSummonRareGroup_ = p1.RandomSummonRareGroup_.Clone();
		RandomSummonHeroGroup_ = p1.RandomSummonHeroGroup_.Clone();
		RandomSummonFacilitieGroup_ = p1.RandomSummonFacilitieGroup_.Clone();
		GroupRefreshRule_ = p1.GroupRefreshRule_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataJiuRuProBattleSceneInfo Clone()
	{
		return new ConfigDataJiuRuProBattleSceneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataJiuRuProBattleSceneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataJiuRuProBattleSceneInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (!RandomAreaParam1_.Equals(p1.RandomAreaParam1_))
		{
			return false;
		}
		if (!RandomAreaParam2_.Equals(p1.RandomAreaParam2_))
		{
			return false;
		}
		if (!RandomAreaParam3_.Equals(p1.RandomAreaParam3_))
		{
			return false;
		}
		if (!RandomAreaParam4_.Equals(p1.RandomAreaParam4_))
		{
			return false;
		}
		if (!RandomAreaParam5_.Equals(p1.RandomAreaParam5_))
		{
			return false;
		}
		if (!RandomAreaParam6_.Equals(p1.RandomAreaParam6_))
		{
			return false;
		}
		if (!RandomAreaForHero_.Equals(p1.RandomAreaForHero_))
		{
			return false;
		}
		if (!RandomAreaForFacilitie_.Equals(p1.RandomAreaForFacilitie_))
		{
			return false;
		}
		if (!RandomSummonNormalGroup_.Equals(p1.RandomSummonNormalGroup_))
		{
			return false;
		}
		if (!RandomSummonRareGroup_.Equals(p1.RandomSummonRareGroup_))
		{
			return false;
		}
		if (!RandomSummonHeroGroup_.Equals(p1.RandomSummonHeroGroup_))
		{
			return false;
		}
		if (!RandomSummonFacilitieGroup_.Equals(p1.RandomSummonFacilitieGroup_))
		{
			return false;
		}
		if (!GroupRefreshRule_.Equals(p1.GroupRefreshRule_))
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		num ^= RandomAreaParam1_.GetHashCode();
		num ^= RandomAreaParam2_.GetHashCode();
		num ^= RandomAreaParam3_.GetHashCode();
		num ^= RandomAreaParam4_.GetHashCode();
		num ^= RandomAreaParam5_.GetHashCode();
		num ^= RandomAreaParam6_.GetHashCode();
		num ^= RandomAreaForHero_.GetHashCode();
		num ^= RandomAreaForFacilitie_.GetHashCode();
		num ^= RandomSummonNormalGroup_.GetHashCode();
		num ^= RandomSummonRareGroup_.GetHashCode();
		num ^= RandomSummonHeroGroup_.GetHashCode();
		num ^= RandomSummonFacilitieGroup_.GetHashCode();
		num ^= GroupRefreshRule_.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GroupId);
		}
		RandomAreaParam1_.WriteTo(p1, _repeated_RandomAreaParam1_codec);
		RandomAreaParam2_.WriteTo(p1, _repeated_RandomAreaParam2_codec);
		RandomAreaParam3_.WriteTo(p1, _repeated_RandomAreaParam3_codec);
		RandomAreaParam4_.WriteTo(p1, _repeated_RandomAreaParam4_codec);
		RandomAreaParam5_.WriteTo(p1, _repeated_RandomAreaParam5_codec);
		RandomAreaParam6_.WriteTo(p1, _repeated_RandomAreaParam6_codec);
		RandomAreaForHero_.WriteTo(p1, _repeated_RandomAreaForHero_codec);
		RandomAreaForFacilitie_.WriteTo(p1, _repeated_RandomAreaForFacilitie_codec);
		RandomSummonNormalGroup_.WriteTo(p1, _repeated_RandomSummonNormalGroup_codec);
		RandomSummonRareGroup_.WriteTo(p1, _repeated_RandomSummonRareGroup_codec);
		RandomSummonHeroGroup_.WriteTo(p1, _repeated_RandomSummonHeroGroup_codec);
		RandomSummonFacilitieGroup_.WriteTo(p1, _repeated_RandomSummonFacilitieGroup_codec);
		GroupRefreshRule_.WriteTo(p1, _repeated_GroupRefreshRule_codec);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		num += RandomAreaParam1_.CalculateSize(_repeated_RandomAreaParam1_codec);
		num += RandomAreaParam2_.CalculateSize(_repeated_RandomAreaParam2_codec);
		num += RandomAreaParam3_.CalculateSize(_repeated_RandomAreaParam3_codec);
		num += RandomAreaParam4_.CalculateSize(_repeated_RandomAreaParam4_codec);
		num += RandomAreaParam5_.CalculateSize(_repeated_RandomAreaParam5_codec);
		num += RandomAreaParam6_.CalculateSize(_repeated_RandomAreaParam6_codec);
		num += RandomAreaForHero_.CalculateSize(_repeated_RandomAreaForHero_codec);
		num += RandomAreaForFacilitie_.CalculateSize(_repeated_RandomAreaForFacilitie_codec);
		num += RandomSummonNormalGroup_.CalculateSize(_repeated_RandomSummonNormalGroup_codec);
		num += RandomSummonRareGroup_.CalculateSize(_repeated_RandomSummonRareGroup_codec);
		num += RandomSummonHeroGroup_.CalculateSize(_repeated_RandomSummonHeroGroup_codec);
		num += RandomSummonFacilitieGroup_.CalculateSize(_repeated_RandomSummonFacilitieGroup_codec);
		num += GroupRefreshRule_.CalculateSize(_repeated_GroupRefreshRule_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataJiuRuProBattleSceneInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GroupId != 0)
		{
			GroupId = p1.GroupId;
		}
		if (RandomAreaParam1_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaParam1_ = CommonFields.TempConfActorPoses;
			RandomAreaParam1_.Add(p1.RandomAreaParam1_);
			if (RandomAreaParam1_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaParam1_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaParam1_.Add(p1.RandomAreaParam1_);
		}
		if (RandomAreaParam2_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaParam2_ = CommonFields.TempConfActorPoses;
			RandomAreaParam2_.Add(p1.RandomAreaParam2_);
			if (RandomAreaParam2_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaParam2_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaParam2_.Add(p1.RandomAreaParam2_);
		}
		if (RandomAreaParam3_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaParam3_ = CommonFields.TempConfActorPoses;
			RandomAreaParam3_.Add(p1.RandomAreaParam3_);
			if (RandomAreaParam3_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaParam3_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaParam3_.Add(p1.RandomAreaParam3_);
		}
		if (RandomAreaParam4_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaParam4_ = CommonFields.TempConfActorPoses;
			RandomAreaParam4_.Add(p1.RandomAreaParam4_);
			if (RandomAreaParam4_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaParam4_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaParam4_.Add(p1.RandomAreaParam4_);
		}
		if (RandomAreaParam5_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaParam5_ = CommonFields.TempConfActorPoses;
			RandomAreaParam5_.Add(p1.RandomAreaParam5_);
			if (RandomAreaParam5_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaParam5_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaParam5_.Add(p1.RandomAreaParam5_);
		}
		if (RandomAreaParam6_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaParam6_ = CommonFields.TempConfActorPoses;
			RandomAreaParam6_.Add(p1.RandomAreaParam6_);
			if (RandomAreaParam6_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaParam6_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaParam6_.Add(p1.RandomAreaParam6_);
		}
		if (RandomAreaForHero_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaForHero_ = CommonFields.TempConfActorPoses;
			RandomAreaForHero_.Add(p1.RandomAreaForHero_);
			if (RandomAreaForHero_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaForHero_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaForHero_.Add(p1.RandomAreaForHero_);
		}
		if (RandomAreaForFacilitie_ == CommonFields.DefaultConfActorPoses)
		{
			RandomAreaForFacilitie_ = CommonFields.TempConfActorPoses;
			RandomAreaForFacilitie_.Add(p1.RandomAreaForFacilitie_);
			if (RandomAreaForFacilitie_.Count != 0)
			{
				CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
			}
			else
			{
				RandomAreaForFacilitie_ = CommonFields.DefaultConfActorPoses;
			}
		}
		else
		{
			RandomAreaForFacilitie_.Add(p1.RandomAreaForFacilitie_);
		}
		if (RandomSummonNormalGroup_ == CommonFields.DefaultInts)
		{
			RandomSummonNormalGroup_ = CommonFields.TempInts;
			RandomSummonNormalGroup_.Add(p1.RandomSummonNormalGroup_);
			if (RandomSummonNormalGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomSummonNormalGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomSummonNormalGroup_.Add(p1.RandomSummonNormalGroup_);
		}
		if (RandomSummonRareGroup_ == CommonFields.DefaultInts)
		{
			RandomSummonRareGroup_ = CommonFields.TempInts;
			RandomSummonRareGroup_.Add(p1.RandomSummonRareGroup_);
			if (RandomSummonRareGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomSummonRareGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomSummonRareGroup_.Add(p1.RandomSummonRareGroup_);
		}
		if (RandomSummonHeroGroup_ == CommonFields.DefaultInts)
		{
			RandomSummonHeroGroup_ = CommonFields.TempInts;
			RandomSummonHeroGroup_.Add(p1.RandomSummonHeroGroup_);
			if (RandomSummonHeroGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomSummonHeroGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomSummonHeroGroup_.Add(p1.RandomSummonHeroGroup_);
		}
		if (RandomSummonFacilitieGroup_ == CommonFields.DefaultInts)
		{
			RandomSummonFacilitieGroup_ = CommonFields.TempInts;
			RandomSummonFacilitieGroup_.Add(p1.RandomSummonFacilitieGroup_);
			if (RandomSummonFacilitieGroup_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomSummonFacilitieGroup_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomSummonFacilitieGroup_.Add(p1.RandomSummonFacilitieGroup_);
		}
		if (GroupRefreshRule_ == CommonFields.DefaultInts)
		{
			GroupRefreshRule_ = CommonFields.TempInts;
			GroupRefreshRule_.Add(p1.GroupRefreshRule_);
			if (GroupRefreshRule_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GroupRefreshRule_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GroupRefreshRule_.Add(p1.GroupRefreshRule_);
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
				GroupId = p1.ReadInt32();
				break;
			case 34u:
				if (RandomAreaParam1_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaParam1_ = CommonFields.TempConfActorPoses;
					RandomAreaParam1_.AddEntriesFrom(p1, _repeated_RandomAreaParam1_codec);
					if (RandomAreaParam1_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaParam1_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaParam1_.AddEntriesFrom(p1, _repeated_RandomAreaParam1_codec);
				}
				break;
			case 42u:
				if (RandomAreaParam2_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaParam2_ = CommonFields.TempConfActorPoses;
					RandomAreaParam2_.AddEntriesFrom(p1, _repeated_RandomAreaParam2_codec);
					if (RandomAreaParam2_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaParam2_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaParam2_.AddEntriesFrom(p1, _repeated_RandomAreaParam2_codec);
				}
				break;
			case 50u:
				if (RandomAreaParam3_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaParam3_ = CommonFields.TempConfActorPoses;
					RandomAreaParam3_.AddEntriesFrom(p1, _repeated_RandomAreaParam3_codec);
					if (RandomAreaParam3_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaParam3_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaParam3_.AddEntriesFrom(p1, _repeated_RandomAreaParam3_codec);
				}
				break;
			case 58u:
				if (RandomAreaParam4_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaParam4_ = CommonFields.TempConfActorPoses;
					RandomAreaParam4_.AddEntriesFrom(p1, _repeated_RandomAreaParam4_codec);
					if (RandomAreaParam4_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaParam4_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaParam4_.AddEntriesFrom(p1, _repeated_RandomAreaParam4_codec);
				}
				break;
			case 66u:
				if (RandomAreaParam5_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaParam5_ = CommonFields.TempConfActorPoses;
					RandomAreaParam5_.AddEntriesFrom(p1, _repeated_RandomAreaParam5_codec);
					if (RandomAreaParam5_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaParam5_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaParam5_.AddEntriesFrom(p1, _repeated_RandomAreaParam5_codec);
				}
				break;
			case 74u:
				if (RandomAreaParam6_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaParam6_ = CommonFields.TempConfActorPoses;
					RandomAreaParam6_.AddEntriesFrom(p1, _repeated_RandomAreaParam6_codec);
					if (RandomAreaParam6_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaParam6_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaParam6_.AddEntriesFrom(p1, _repeated_RandomAreaParam6_codec);
				}
				break;
			case 82u:
				if (RandomAreaForHero_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaForHero_ = CommonFields.TempConfActorPoses;
					RandomAreaForHero_.AddEntriesFrom(p1, _repeated_RandomAreaForHero_codec);
					if (RandomAreaForHero_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaForHero_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaForHero_.AddEntriesFrom(p1, _repeated_RandomAreaForHero_codec);
				}
				break;
			case 90u:
				if (RandomAreaForFacilitie_ == CommonFields.DefaultConfActorPoses)
				{
					RandomAreaForFacilitie_ = CommonFields.TempConfActorPoses;
					RandomAreaForFacilitie_.AddEntriesFrom(p1, _repeated_RandomAreaForFacilitie_codec);
					if (RandomAreaForFacilitie_.Count != 0)
					{
						CommonFields.TempConfActorPoses = new RepeatedField<ConfActorPose>();
					}
					else
					{
						RandomAreaForFacilitie_ = CommonFields.DefaultConfActorPoses;
					}
				}
				else
				{
					RandomAreaForFacilitie_.AddEntriesFrom(p1, _repeated_RandomAreaForFacilitie_codec);
				}
				break;
			case 96u:
			case 98u:
				if (RandomSummonNormalGroup_ == CommonFields.DefaultInts)
				{
					RandomSummonNormalGroup_ = CommonFields.TempInts;
					RandomSummonNormalGroup_.AddEntriesFrom(p1, _repeated_RandomSummonNormalGroup_codec);
					if (RandomSummonNormalGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomSummonNormalGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomSummonNormalGroup_.AddEntriesFrom(p1, _repeated_RandomSummonNormalGroup_codec);
				}
				break;
			case 104u:
			case 106u:
				if (RandomSummonRareGroup_ == CommonFields.DefaultInts)
				{
					RandomSummonRareGroup_ = CommonFields.TempInts;
					RandomSummonRareGroup_.AddEntriesFrom(p1, _repeated_RandomSummonRareGroup_codec);
					if (RandomSummonRareGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomSummonRareGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomSummonRareGroup_.AddEntriesFrom(p1, _repeated_RandomSummonRareGroup_codec);
				}
				break;
			case 112u:
			case 114u:
				if (RandomSummonHeroGroup_ == CommonFields.DefaultInts)
				{
					RandomSummonHeroGroup_ = CommonFields.TempInts;
					RandomSummonHeroGroup_.AddEntriesFrom(p1, _repeated_RandomSummonHeroGroup_codec);
					if (RandomSummonHeroGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomSummonHeroGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomSummonHeroGroup_.AddEntriesFrom(p1, _repeated_RandomSummonHeroGroup_codec);
				}
				break;
			case 120u:
			case 122u:
				if (RandomSummonFacilitieGroup_ == CommonFields.DefaultInts)
				{
					RandomSummonFacilitieGroup_ = CommonFields.TempInts;
					RandomSummonFacilitieGroup_.AddEntriesFrom(p1, _repeated_RandomSummonFacilitieGroup_codec);
					if (RandomSummonFacilitieGroup_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomSummonFacilitieGroup_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomSummonFacilitieGroup_.AddEntriesFrom(p1, _repeated_RandomSummonFacilitieGroup_codec);
				}
				break;
			case 128u:
			case 130u:
				if (GroupRefreshRule_ == CommonFields.DefaultInts)
				{
					GroupRefreshRule_ = CommonFields.TempInts;
					GroupRefreshRule_.AddEntriesFrom(p1, _repeated_GroupRefreshRule_codec);
					if (GroupRefreshRule_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GroupRefreshRule_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GroupRefreshRule_.AddEntriesFrom(p1, _repeated_GroupRefreshRule_codec);
				}
				break;
			}
		}
	}
}
