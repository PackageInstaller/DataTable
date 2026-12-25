using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenEffectGroupInfo : IMessage<ConfigDataFengShenEffectGroupInfo>, IMessage, IEquatable<ConfigDataFengShenEffectGroupInfo>, IDeepCloneable<ConfigDataFengShenEffectGroupInfo>
{
	private static readonly MessageParser<ConfigDataFengShenEffectGroupInfo> _parser = new MessageParser<ConfigDataFengShenEffectGroupInfo>(() => new ConfigDataFengShenEffectGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EffectIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> EffectIds_ = CommonFields.DefaultInts;

	public const int IsTrainingEffectGroupFieldNumber = 4;

	private bool IsTrainingEffectGroup_;

	public const int IconFieldNumber = 5;

	private string Icon_ = "";

	public const int RarityFieldNumber = 6;

	private Rarity Rarity_;

	public const int ShowTypeFieldNumber = 7;

	private int ShowType_;

	public const int EffectNameStrKeyFieldNumber = 8;

	private string EffectNameStrKey_ = "";

	public const int EffectDescStrKeyFieldNumber = 9;

	private string EffectDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenEffectGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenEffectGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> EffectIds => EffectIds_;

	[DebuggerNonUserCode]
	public bool IsTrainingEffectGroup
	{
		get
		{
			return IsTrainingEffectGroup_;
		}
		set
		{
			IsTrainingEffectGroup_ = value;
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
	public int ShowType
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
	public string EffectNameStrKey
	{
		get
		{
			return EffectNameStrKey_;
		}
		set
		{
			EffectNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectName => ConfigDataUtils._0024Shb(EffectNameStrKey);

	[DebuggerNonUserCode]
	public string EffectDescStrKey
	{
		get
		{
			return EffectDescStrKey_;
		}
		set
		{
			EffectDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string EffectDesc => ConfigDataUtils._0024Shb(EffectDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenEffectGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEffectGroupInfo(ConfigDataFengShenEffectGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectIds_ = p1.EffectIds_.Clone();
		IsTrainingEffectGroup_ = p1.IsTrainingEffectGroup_;
		Icon_ = p1.Icon_;
		Rarity_ = p1.Rarity_;
		ShowType_ = p1.ShowType_;
		EffectNameStrKey_ = p1.EffectNameStrKey_;
		EffectDescStrKey_ = p1.EffectDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenEffectGroupInfo Clone()
	{
		return new ConfigDataFengShenEffectGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenEffectGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenEffectGroupInfo p1)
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
		if (!EffectIds_.Equals(p1.EffectIds_))
		{
			return false;
		}
		if (IsTrainingEffectGroup != p1.IsTrainingEffectGroup)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (ShowType != p1.ShowType)
		{
			return false;
		}
		if (EffectNameStrKey != p1.EffectNameStrKey)
		{
			return false;
		}
		if (EffectDescStrKey != p1.EffectDescStrKey)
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
		num ^= EffectIds_.GetHashCode();
		if (IsTrainingEffectGroup)
		{
			num ^= IsTrainingEffectGroup.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (ShowType != 0)
		{
			num ^= ShowType.GetHashCode();
		}
		if (EffectNameStrKey.Length != 0)
		{
			num ^= EffectNameStrKey.GetHashCode();
		}
		if (EffectDescStrKey.Length != 0)
		{
			num ^= EffectDescStrKey.GetHashCode();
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
		EffectIds_.WriteTo(p1, _repeated_EffectIds_codec);
		if (IsTrainingEffectGroup)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsTrainingEffectGroup);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(Icon);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)Rarity);
		}
		if (ShowType != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(ShowType);
		}
		if (EffectNameStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(EffectNameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(EffectDescStrKey);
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
		num += EffectIds_.CalculateSize(_repeated_EffectIds_codec);
		if (IsTrainingEffectGroup)
		{
			num += 2;
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (ShowType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShowType);
		}
		if (EffectNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectNameStrKey);
		}
		if (EffectDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EffectDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenEffectGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (EffectIds_ == CommonFields.DefaultInts)
		{
			EffectIds_ = CommonFields.TempInts;
			EffectIds_.Add(p1.EffectIds_);
			if (EffectIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectIds_.Add(p1.EffectIds_);
		}
		if (p1.IsTrainingEffectGroup)
		{
			IsTrainingEffectGroup = p1.IsTrainingEffectGroup;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.ShowType != 0)
		{
			ShowType = p1.ShowType;
		}
		if (p1.EffectNameStrKey.Length != 0)
		{
			EffectNameStrKey = p1.EffectNameStrKey;
		}
		if (p1.EffectDescStrKey.Length != 0)
		{
			EffectDescStrKey = p1.EffectDescStrKey;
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
				if (EffectIds_ == CommonFields.DefaultInts)
				{
					EffectIds_ = CommonFields.TempInts;
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
					if (EffectIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectIds_.AddEntriesFrom(p1, _repeated_EffectIds_codec);
				}
				break;
			case 32u:
				IsTrainingEffectGroup = p1.ReadBool();
				break;
			case 42u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 48u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 56u:
				ShowType = p1.ReadInt32();
				break;
			case 66u:
				EffectNameStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				EffectDescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
