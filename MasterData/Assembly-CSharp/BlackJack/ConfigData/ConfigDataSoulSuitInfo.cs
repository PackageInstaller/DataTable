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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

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

	public string TwoDes => ConfigDataUtils._0024MGb(TweDesStrKey);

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

	public string ThreeDes => ConfigDataUtils._0024MGb(ThreeDesStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitInfo(ConfigDataSoulSuitInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Group_ = _1.Group_;
		Rarity_ = _1.Rarity_;
		SoulIds_ = _1.SoulIds_.Clone();
		TwoBuffIds_ = _1.TwoBuffIds_.Clone();
		TwoProperties_ = _1.TwoProperties_.Clone();
		TwoBattlePower_ = _1.TwoBattlePower_;
		ThreeBuffIds_ = _1.ThreeBuffIds_.Clone();
		ThreeProperties_ = _1.ThreeProperties_.Clone();
		ThreeBattlePower_ = _1.ThreeBattlePower_;
		SortPriority_ = _1.SortPriority_;
		Category_ = _1.Category_;
		Icon_ = _1.Icon_;
		IsHide_ = _1.IsHide_;
		SmallIcon_ = _1.SmallIcon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		TweDesStrKey_ = _1.TweDesStrKey_;
		ThreeDesStrKey_ = _1.ThreeDesStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitInfo Clone()
	{
		return new ConfigDataSoulSuitInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulSuitInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuitInfo _1)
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
		if (Group != _1.Group)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (!SoulIds_.Equals(_1.SoulIds_))
		{
			return false;
		}
		if (!TwoBuffIds_.Equals(_1.TwoBuffIds_))
		{
			return false;
		}
		if (!TwoProperties_.Equals(_1.TwoProperties_))
		{
			return false;
		}
		if (TwoBattlePower != _1.TwoBattlePower)
		{
			return false;
		}
		if (!ThreeBuffIds_.Equals(_1.ThreeBuffIds_))
		{
			return false;
		}
		if (!ThreeProperties_.Equals(_1.ThreeProperties_))
		{
			return false;
		}
		if (ThreeBattlePower != _1.ThreeBattlePower)
		{
			return false;
		}
		if (SortPriority != _1.SortPriority)
		{
			return false;
		}
		if (Category != _1.Category)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (IsHide != _1.IsHide)
		{
			return false;
		}
		if (SmallIcon != _1.SmallIcon)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
		{
			return false;
		}
		if (TweDesStrKey != _1.TweDesStrKey)
		{
			return false;
		}
		if (ThreeDesStrKey != _1.ThreeDesStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Group);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)Rarity);
		}
		SoulIds_.WriteTo(_1, _repeated_SoulIds_codec);
		TwoBuffIds_.WriteTo(_1, _repeated_TwoBuffIds_codec);
		TwoProperties_.WriteTo(_1, _repeated_TwoProperties_codec);
		if (TwoBattlePower != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(TwoBattlePower);
		}
		ThreeBuffIds_.WriteTo(_1, _repeated_ThreeBuffIds_codec);
		ThreeProperties_.WriteTo(_1, _repeated_ThreeProperties_codec);
		if (ThreeBattlePower != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(ThreeBattlePower);
		}
		if (SortPriority != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SortPriority);
		}
		if (Category != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(Category);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(Icon);
		}
		if (IsHide)
		{
			_1.WriteRawTag(120);
			_1.WriteBool(IsHide);
		}
		if (SmallIcon.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(SmallIcon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(146, 1);
			_1.WriteString(DescStrKey);
		}
		if (TweDesStrKey.Length != 0)
		{
			_1.WriteRawTag(154, 1);
			_1.WriteString(TweDesStrKey);
		}
		if (ThreeDesStrKey.Length != 0)
		{
			_1.WriteRawTag(162, 1);
			_1.WriteString(ThreeDesStrKey);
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
	public void MergeFrom(ConfigDataSoulSuitInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (SoulIds_ == CommonFields.DefaultInts)
		{
			SoulIds_ = CommonFields.TempInts;
			SoulIds_.Add(_1.SoulIds_);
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
			SoulIds_.Add(_1.SoulIds_);
		}
		if (TwoBuffIds_ == CommonFields.DefaultInts)
		{
			TwoBuffIds_ = CommonFields.TempInts;
			TwoBuffIds_.Add(_1.TwoBuffIds_);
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
			TwoBuffIds_.Add(_1.TwoBuffIds_);
		}
		if (TwoProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			TwoProperties_ = CommonFields.TempCommonPropertyInfos;
			TwoProperties_.Add(_1.TwoProperties_);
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
			TwoProperties_.Add(_1.TwoProperties_);
		}
		if (_1.TwoBattlePower != 0)
		{
			TwoBattlePower = _1.TwoBattlePower;
		}
		if (ThreeBuffIds_ == CommonFields.DefaultInts)
		{
			ThreeBuffIds_ = CommonFields.TempInts;
			ThreeBuffIds_.Add(_1.ThreeBuffIds_);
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
			ThreeBuffIds_.Add(_1.ThreeBuffIds_);
		}
		if (ThreeProperties_ == CommonFields.DefaultCommonPropertyInfos)
		{
			ThreeProperties_ = CommonFields.TempCommonPropertyInfos;
			ThreeProperties_.Add(_1.ThreeProperties_);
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
			ThreeProperties_.Add(_1.ThreeProperties_);
		}
		if (_1.ThreeBattlePower != 0)
		{
			ThreeBattlePower = _1.ThreeBattlePower;
		}
		if (_1.SortPriority != 0)
		{
			SortPriority = _1.SortPriority;
		}
		if (_1.Category != 0)
		{
			Category = _1.Category;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.IsHide)
		{
			IsHide = _1.IsHide;
		}
		if (_1.SmallIcon.Length != 0)
		{
			SmallIcon = _1.SmallIcon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.TweDesStrKey.Length != 0)
		{
			TweDesStrKey = _1.TweDesStrKey;
		}
		if (_1.ThreeDesStrKey.Length != 0)
		{
			ThreeDesStrKey = _1.ThreeDesStrKey;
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
				Group = _1.ReadInt32();
				break;
			case 32u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (SoulIds_ == CommonFields.DefaultInts)
				{
					SoulIds_ = CommonFields.TempInts;
					SoulIds_.AddEntriesFrom(_1, _repeated_SoulIds_codec);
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
					SoulIds_.AddEntriesFrom(_1, _repeated_SoulIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (TwoBuffIds_ == CommonFields.DefaultInts)
				{
					TwoBuffIds_ = CommonFields.TempInts;
					TwoBuffIds_.AddEntriesFrom(_1, _repeated_TwoBuffIds_codec);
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
					TwoBuffIds_.AddEntriesFrom(_1, _repeated_TwoBuffIds_codec);
				}
				break;
			case 58u:
				if (TwoProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					TwoProperties_ = CommonFields.TempCommonPropertyInfos;
					TwoProperties_.AddEntriesFrom(_1, _repeated_TwoProperties_codec);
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
					TwoProperties_.AddEntriesFrom(_1, _repeated_TwoProperties_codec);
				}
				break;
			case 64u:
				TwoBattlePower = _1.ReadInt32();
				break;
			case 72u:
			case 74u:
				if (ThreeBuffIds_ == CommonFields.DefaultInts)
				{
					ThreeBuffIds_ = CommonFields.TempInts;
					ThreeBuffIds_.AddEntriesFrom(_1, _repeated_ThreeBuffIds_codec);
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
					ThreeBuffIds_.AddEntriesFrom(_1, _repeated_ThreeBuffIds_codec);
				}
				break;
			case 82u:
				if (ThreeProperties_ == CommonFields.DefaultCommonPropertyInfos)
				{
					ThreeProperties_ = CommonFields.TempCommonPropertyInfos;
					ThreeProperties_.AddEntriesFrom(_1, _repeated_ThreeProperties_codec);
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
					ThreeProperties_.AddEntriesFrom(_1, _repeated_ThreeProperties_codec);
				}
				break;
			case 88u:
				ThreeBattlePower = _1.ReadInt32();
				break;
			case 96u:
				SortPriority = _1.ReadInt32();
				break;
			case 104u:
				Category = _1.ReadInt32();
				break;
			case 114u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 120u:
				IsHide = _1.ReadBool();
				break;
			case 130u:
				SmallIcon = string.Intern(_1.ReadString());
				break;
			case 138u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 146u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 154u:
				TweDesStrKey = string.Intern(_1.ReadString());
				break;
			case 162u:
				ThreeDesStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
