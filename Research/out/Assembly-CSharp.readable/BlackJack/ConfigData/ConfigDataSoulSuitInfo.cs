using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuitInfo : IMessage<ConfigDataSoulSuitInfo>, IMessage, IEquatable<ConfigDataSoulSuitInfo>, IDeepCloneable<ConfigDataSoulSuitInfo>
{
	private static readonly MessageParser<ConfigDataSoulSuitInfo> _parser = new MessageParser<ConfigDataSoulSuitInfo>(() => new ConfigDataSoulSuitInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int RarityFieldNumber = 4;

	private Rarity Rarity_;

	public const int SoulIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_SoulIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> SoulIds_ = CommonFields.DefaultInts;

	public const int TwoBuffIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_TwoBuffIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> TwoBuffIds_ = CommonFields.DefaultInts;

	public const int TwoPropertiesFieldNumber = 7;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_TwoProperties_codec = FieldCodec.ForMessage(58u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> TwoProperties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int TwoBattlePowerFieldNumber = 8;

	private int TwoBattlePower_;

	public const int ThreeBuffIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ThreeBuffIds_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> ThreeBuffIds_ = CommonFields.DefaultInts;

	public const int ThreePropertiesFieldNumber = 10;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_ThreeProperties_codec = FieldCodec.ForMessage(82u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> ThreeProperties_ = CommonFields.DefaultCommonPropertyInfos;

	public const int ThreeBattlePowerFieldNumber = 11;

	private int ThreeBattlePower_;

	public const int SortPriorityFieldNumber = 12;

	private int SortPriority_;

	public const int CategoryFieldNumber = 13;

	private int Category_;

	public const int IconFieldNumber = 14;

	private string Icon_ = "";

	public const int IsHideFieldNumber = 15;

	private bool IsHide_;

	public const int SmallIconFieldNumber = 16;

	private string SmallIcon_ = "";

	public const int NameStrKeyFieldNumber = 17;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 18;

	private string DescStrKey_ = "";

	public const int TweDesStrKeyFieldNumber = 19;

	private string TweDesStrKey_ = "";

	public const int ThreeDesStrKeyFieldNumber = 20;

	private string ThreeDesStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSuitInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuitInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public Rarity Rarity
	{
		get
		{
			return Rarity_;
		}
		set
		{
			Rarity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SoulIds => SoulIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> TwoBuffIds => TwoBuffIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> TwoProperties => TwoProperties_;

	[DebuggerNonUserCode]
	public int TwoBattlePower
	{
		get
		{
			return TwoBattlePower_;
		}
		set
		{
			TwoBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ThreeBuffIds => ThreeBuffIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> ThreeProperties => ThreeProperties_;

	[DebuggerNonUserCode]
	public int ThreeBattlePower
	{
		get
		{
			return ThreeBattlePower_;
		}
		set
		{
			ThreeBattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SortPriority
	{
		get
		{
			return SortPriority_;
		}
		set
		{
			SortPriority_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Category
	{
		get
		{
			return Category_;
		}
		set
		{
			Category_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IsHide
	{
		get
		{
			return IsHide_;
		}
		set
		{
			IsHide_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string SmallIcon
	{
		get
		{
			return SmallIcon_;
		}
		set
		{
			SmallIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string TweDesStrKey
	{
		get
		{
			return TweDesStrKey_;
		}
		set
		{
			TweDesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string TwoDes => ConfigDataUtils._0024Shb(TweDesStrKey);

	[DebuggerNonUserCode]
	public string ThreeDesStrKey
	{
		get
		{
			return ThreeDesStrKey_;
		}
		set
		{
			ThreeDesStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string ThreeDes => ConfigDataUtils._0024Shb(ThreeDesStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitInfo(ConfigDataSoulSuitInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		Rarity_ = p1.Rarity_;
		SoulIds_ = p1.SoulIds_.Clone();
		TwoBuffIds_ = p1.TwoBuffIds_.Clone();
		TwoProperties_ = p1.TwoProperties_.Clone();
		TwoBattlePower_ = p1.TwoBattlePower_;
		ThreeBuffIds_ = p1.ThreeBuffIds_.Clone();
		ThreeProperties_ = p1.ThreeProperties_.Clone();
		ThreeBattlePower_ = p1.ThreeBattlePower_;
		SortPriority_ = p1.SortPriority_;
		Category_ = p1.Category_;
		Icon_ = p1.Icon_;
		IsHide_ = p1.IsHide_;
		SmallIcon_ = p1.SmallIcon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		TweDesStrKey_ = p1.TweDesStrKey_;
		ThreeDesStrKey_ = p1.ThreeDesStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitInfo Clone()
	{
		return new ConfigDataSoulSuitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulSuitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuitInfo p1)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (!SoulIds_.Equals(p1.SoulIds_))
		{
			return false;
		}
		if (!TwoBuffIds_.Equals(p1.TwoBuffIds_))
		{
			return false;
		}
		if (!TwoProperties_.Equals(p1.TwoProperties_))
		{
			return false;
		}
		if (TwoBattlePower != p1.TwoBattlePower)
		{
			return false;
		}
		if (!ThreeBuffIds_.Equals(p1.ThreeBuffIds_))
		{
			return false;
		}
		if (!ThreeProperties_.Equals(p1.ThreeProperties_))
		{
			return false;
		}
		if (ThreeBattlePower != p1.ThreeBattlePower)
		{
			return false;
		}
		if (SortPriority != p1.SortPriority)
		{
			return false;
		}
		if (Category != p1.Category)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (IsHide != p1.IsHide)
		{
			return false;
		}
		if (SmallIcon != p1.SmallIcon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (TweDesStrKey != p1.TweDesStrKey)
		{
			return false;
		}
		if (ThreeDesStrKey != p1.ThreeDesStrKey)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		num ^= SoulIds_.GetHashCode();
		num ^= TwoBuffIds_.GetHashCode();
		num ^= TwoProperties_.GetHashCode();
		if (TwoBattlePower != 0)
		{
			num ^= TwoBattlePower.GetHashCode();
		}
		num ^= ThreeBuffIds_.GetHashCode();
		num ^= ThreeProperties_.GetHashCode();
		if (ThreeBattlePower != 0)
		{
			num ^= ThreeBattlePower.GetHashCode();
		}
		if (SortPriority != 0)
		{
			num ^= SortPriority.GetHashCode();
		}
		if (Category != 0)
		{
			num ^= Category.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (IsHide)
		{
			num ^= IsHide.GetHashCode();
		}
		if (SmallIcon.Length != 0)
		{
			num ^= SmallIcon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (TweDesStrKey.Length != 0)
		{
			num ^= TweDesStrKey.GetHashCode();
		}
		if (ThreeDesStrKey.Length != 0)
		{
			num ^= ThreeDesStrKey.GetHashCode();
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
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Rarity);
		}
		SoulIds_.WriteTo(p1, _repeated_SoulIds_codec);
		TwoBuffIds_.WriteTo(p1, _repeated_TwoBuffIds_codec);
		TwoProperties_.WriteTo(p1, _repeated_TwoProperties_codec);
		if (TwoBattlePower != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(TwoBattlePower);
		}
		ThreeBuffIds_.WriteTo(p1, _repeated_ThreeBuffIds_codec);
		ThreeProperties_.WriteTo(p1, _repeated_ThreeProperties_codec);
		if (ThreeBattlePower != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(ThreeBattlePower);
		}
		if (SortPriority != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(SortPriority);
		}
		if (Category != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(Category);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(114);
			p1.WriteString(Icon);
		}
		if (IsHide)
		{
			p1.WriteRawTag(120);
			p1.WriteBool(IsHide);
		}
		if (SmallIcon.Length != 0)
		{
			p1.WriteRawTag(130, 1);
			p1.WriteString(SmallIcon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(138, 1);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(146, 1);
			p1.WriteString(DescStrKey);
		}
		if (TweDesStrKey.Length != 0)
		{
			p1.WriteRawTag(154, 1);
			p1.WriteString(TweDesStrKey);
		}
		if (ThreeDesStrKey.Length != 0)
		{
			p1.WriteRawTag(162, 1);
			p1.WriteString(ThreeDesStrKey);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		num += SoulIds_.CalculateSize(_repeated_SoulIds_codec);
		num += TwoBuffIds_.CalculateSize(_repeated_TwoBuffIds_codec);
		num += TwoProperties_.CalculateSize(_repeated_TwoProperties_codec);
		if (TwoBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TwoBattlePower);
		}
		num += ThreeBuffIds_.CalculateSize(_repeated_ThreeBuffIds_codec);
		num += ThreeProperties_.CalculateSize(_repeated_ThreeProperties_codec);
		if (ThreeBattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ThreeBattlePower);
		}
		if (SortPriority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortPriority);
		}
		if (Category != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Category);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (IsHide)
		{
			num += 2;
		}
		if (SmallIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(SmallIcon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (TweDesStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(TweDesStrKey);
		}
		if (ThreeDesStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ThreeDesStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSuitInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (SoulIds_ == CommonFields.DefaultInts)
		{
			SoulIds_ = CommonFields.TempInts;
			SoulIds_.Add(p1.SoulIds_);
			if (SoulIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SoulIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SoulIds_.Add(p1.SoulIds_);
		}
		if (TwoBuffIds_ == CommonFields.DefaultInts)
		{
			TwoBuffIds_ = CommonFields.TempInts;
			TwoBuffIds_.Add(p1.TwoBuffIds_);
			if (TwoBuffIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TwoBuffIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TwoBuffIds_.Add(p1.TwoBuffIds_);
		}
		if (TwoProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			TwoProperties_ = CommonFields.TempCommonPropertyInfos;
			TwoProperties_.Add(p1.TwoProperties_);
			if (TwoProperties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				TwoProperties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			TwoProperties_.Add(p1.TwoProperties_);
		}
		if (p1.TwoBattlePower != 0)
		{
			TwoBattlePower = p1.TwoBattlePower;
		}
		if (ThreeBuffIds_ == CommonFields.DefaultInts)
		{
			ThreeBuffIds_ = CommonFields.TempInts;
			ThreeBuffIds_.Add(p1.ThreeBuffIds_);
			if (ThreeBuffIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ThreeBuffIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ThreeBuffIds_.Add(p1.ThreeBuffIds_);
		}
		if (ThreeProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			ThreeProperties_ = CommonFields.TempCommonPropertyInfos;
			ThreeProperties_.Add(p1.ThreeProperties_);
			if (ThreeProperties_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				ThreeProperties_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			ThreeProperties_.Add(p1.ThreeProperties_);
		}
		if (p1.ThreeBattlePower != 0)
		{
			ThreeBattlePower = p1.ThreeBattlePower;
		}
		if (p1.SortPriority != 0)
		{
			SortPriority = p1.SortPriority;
		}
		if (p1.Category != 0)
		{
			Category = p1.Category;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.IsHide)
		{
			IsHide = p1.IsHide;
		}
		if (p1.SmallIcon.Length != 0)
		{
			SmallIcon = p1.SmallIcon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.TweDesStrKey.Length != 0)
		{
			TweDesStrKey = p1.TweDesStrKey;
		}
		if (p1.ThreeDesStrKey.Length != 0)
		{
			ThreeDesStrKey = p1.ThreeDesStrKey;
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
				Group = p1.ReadInt32();
				break;
			case 32u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (SoulIds_ == CommonFields.DefaultInts)
				{
					SoulIds_ = CommonFields.TempInts;
					SoulIds_.AddEntriesFrom(p1, _repeated_SoulIds_codec);
					if (SoulIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SoulIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SoulIds_.AddEntriesFrom(p1, _repeated_SoulIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (TwoBuffIds_ == CommonFields.DefaultInts)
				{
					TwoBuffIds_ = CommonFields.TempInts;
					TwoBuffIds_.AddEntriesFrom(p1, _repeated_TwoBuffIds_codec);
					if (TwoBuffIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TwoBuffIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TwoBuffIds_.AddEntriesFrom(p1, _repeated_TwoBuffIds_codec);
				}
				break;
			case 58u:
				if (TwoProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					TwoProperties_ = CommonFields.TempCommonPropertyInfos;
					TwoProperties_.AddEntriesFrom(p1, _repeated_TwoProperties_codec);
					if (TwoProperties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						TwoProperties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					TwoProperties_.AddEntriesFrom(p1, _repeated_TwoProperties_codec);
				}
				break;
			case 64u:
				TwoBattlePower = p1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (ThreeBuffIds_ == CommonFields.DefaultInts)
				{
					ThreeBuffIds_ = CommonFields.TempInts;
					ThreeBuffIds_.AddEntriesFrom(p1, _repeated_ThreeBuffIds_codec);
					if (ThreeBuffIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ThreeBuffIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ThreeBuffIds_.AddEntriesFrom(p1, _repeated_ThreeBuffIds_codec);
				}
				break;
			case 82u:
				if (ThreeProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					ThreeProperties_ = CommonFields.TempCommonPropertyInfos;
					ThreeProperties_.AddEntriesFrom(p1, _repeated_ThreeProperties_codec);
					if (ThreeProperties_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						ThreeProperties_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					ThreeProperties_.AddEntriesFrom(p1, _repeated_ThreeProperties_codec);
				}
				break;
			case 88u:
				ThreeBattlePower = p1.ReadInt32();
				break;
			case 96u:
				SortPriority = p1.ReadInt32();
				break;
			case 104u:
				Category = p1.ReadInt32();
				break;
			case 114u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 120u:
				IsHide = p1.ReadBool();
				break;
			case 130u:
				SmallIcon = string.Intern(p1.ReadString());
				break;
			case 138u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 146u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 154u:
				TweDesStrKey = string.Intern(p1.ReadString());
				break;
			case 162u:
				ThreeDesStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
