using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFishInfo : IMessage<ConfigDataFishInfo>, IMessage, IEquatable<ConfigDataFishInfo>, IDeepCloneable<ConfigDataFishInfo>
{
	private static readonly MessageParser<ConfigDataFishInfo> _parser = new MessageParser<ConfigDataFishInfo>(() => new ConfigDataFishInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int MoveSpeedFieldNumber = 4;

	private int MoveSpeed_;

	public const int AddSpeedFieldNumber = 5;

	private int AddSpeed_;

	public const int ProgessSpeedFieldNumber = 6;

	private int ProgessSpeed_;

	public const int OriginMinusFieldNumber = 7;

	private int OriginMinus_;

	public const int RarityFieldNumber = 8;

	private Rarity Rarity_;

	public const int EnergyFieldNumber = 9;

	private int Energy_;

	public const int ScoreFieldNumber = 10;

	private int Score_;

	public const int MinusSpeedFieldNumber = 11;

	private int MinusSpeed_;

	public const int ActionWeightListFieldNumber = 12;

	private static readonly FieldCodec<FishBehavior> _repeated_ActionWeightList_codec = FieldCodec.ForMessage(98u, FishBehavior.Parser);

	private RepeatedField<FishBehavior> ActionWeightList_ = CommonFields.DefaultFishBehaviors;

	public const int NameStrKeyFieldNumber = 13;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFishInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFishInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MoveSpeed
	{
		get
		{
			return MoveSpeed_;
		}
		set
		{
			MoveSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddSpeed
	{
		get
		{
			return AddSpeed_;
		}
		set
		{
			AddSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ProgessSpeed
	{
		get
		{
			return ProgessSpeed_;
		}
		set
		{
			ProgessSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OriginMinus
	{
		get
		{
			return OriginMinus_;
		}
		set
		{
			OriginMinus_ = value;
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
	public int Energy
	{
		get
		{
			return Energy_;
		}
		set
		{
			Energy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MinusSpeed
	{
		get
		{
			return MinusSpeed_;
		}
		set
		{
			MinusSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FishBehavior> ActionWeightList => ActionWeightList_;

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
	public ConfigDataFishInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishInfo(ConfigDataFishInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Icon_ = p1.Icon_;
		MoveSpeed_ = p1.MoveSpeed_;
		AddSpeed_ = p1.AddSpeed_;
		ProgessSpeed_ = p1.ProgessSpeed_;
		OriginMinus_ = p1.OriginMinus_;
		Rarity_ = p1.Rarity_;
		Energy_ = p1.Energy_;
		Score_ = p1.Score_;
		MinusSpeed_ = p1.MinusSpeed_;
		ActionWeightList_ = p1.ActionWeightList_.Clone();
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishInfo Clone()
	{
		return new ConfigDataFishInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFishInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishInfo p1)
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
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (MoveSpeed != p1.MoveSpeed)
		{
			return false;
		}
		if (AddSpeed != p1.AddSpeed)
		{
			return false;
		}
		if (ProgessSpeed != p1.ProgessSpeed)
		{
			return false;
		}
		if (OriginMinus != p1.OriginMinus)
		{
			return false;
		}
		if (Rarity != p1.Rarity)
		{
			return false;
		}
		if (Energy != p1.Energy)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (MinusSpeed != p1.MinusSpeed)
		{
			return false;
		}
		if (!ActionWeightList_.Equals(p1.ActionWeightList_))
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (MoveSpeed != 0)
		{
			num ^= MoveSpeed.GetHashCode();
		}
		if (AddSpeed != 0)
		{
			num ^= AddSpeed.GetHashCode();
		}
		if (ProgessSpeed != 0)
		{
			num ^= ProgessSpeed.GetHashCode();
		}
		if (OriginMinus != 0)
		{
			num ^= OriginMinus.GetHashCode();
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num ^= Rarity.GetHashCode();
		}
		if (Energy != 0)
		{
			num ^= Energy.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (MinusSpeed != 0)
		{
			num ^= MinusSpeed.GetHashCode();
		}
		num ^= ActionWeightList_.GetHashCode();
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
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Icon);
		}
		if (MoveSpeed != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MoveSpeed);
		}
		if (AddSpeed != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AddSpeed);
		}
		if (ProgessSpeed != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ProgessSpeed);
		}
		if (OriginMinus != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(OriginMinus);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)Rarity);
		}
		if (Energy != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(Energy);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Score);
		}
		if (MinusSpeed != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(MinusSpeed);
		}
		ActionWeightList_.WriteTo(p1, _repeated_ActionWeightList_codec);
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(106);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (MoveSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveSpeed);
		}
		if (AddSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddSpeed);
		}
		if (ProgessSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProgessSpeed);
		}
		if (OriginMinus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OriginMinus);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Rarity);
		}
		if (Energy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Energy);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (MinusSpeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinusSpeed);
		}
		num += ActionWeightList_.CalculateSize(_repeated_ActionWeightList_codec);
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
	public void MergeFrom(ConfigDataFishInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.MoveSpeed != 0)
		{
			MoveSpeed = p1.MoveSpeed;
		}
		if (p1.AddSpeed != 0)
		{
			AddSpeed = p1.AddSpeed;
		}
		if (p1.ProgessSpeed != 0)
		{
			ProgessSpeed = p1.ProgessSpeed;
		}
		if (p1.OriginMinus != 0)
		{
			OriginMinus = p1.OriginMinus;
		}
		if (p1.Rarity != Rarity.Rarity_None)
		{
			Rarity = p1.Rarity;
		}
		if (p1.Energy != 0)
		{
			Energy = p1.Energy;
		}
		if (p1.Score != 0)
		{
			Score = p1.Score;
		}
		if (p1.MinusSpeed != 0)
		{
			MinusSpeed = p1.MinusSpeed;
		}
		if (ActionWeightList_ == CommonFields.DefaultFishBehaviors)
		{
			ActionWeightList_ = CommonFields.TempFishBehaviors;
			ActionWeightList_.Add(p1.ActionWeightList_);
			if (ActionWeightList_.Count != 0)
			{
				CommonFields.TempFishBehaviors = new RepeatedField<FishBehavior>();
			}
			else
			{
				ActionWeightList_ = CommonFields.DefaultFishBehaviors;
			}
		}
		else
		{
			ActionWeightList_.Add(p1.ActionWeightList_);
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
				Icon = string.Intern(p1.ReadString());
				break;
			case 32u:
				MoveSpeed = p1.ReadInt32();
				break;
			case 40u:
				AddSpeed = p1.ReadInt32();
				break;
			case 48u:
				ProgessSpeed = p1.ReadInt32();
				break;
			case 56u:
				OriginMinus = p1.ReadInt32();
				break;
			case 64u:
				Rarity_ = (Rarity)p1.ReadEnum();
				break;
			case 72u:
				Energy = p1.ReadInt32();
				break;
			case 80u:
				Score = p1.ReadInt32();
				break;
			case 88u:
				MinusSpeed = p1.ReadInt32();
				break;
			case 98u:
				if (ActionWeightList_ == CommonFields.DefaultFishBehaviors)
				{
					ActionWeightList_ = CommonFields.TempFishBehaviors;
					ActionWeightList_.AddEntriesFrom(p1, _repeated_ActionWeightList_codec);
					if (ActionWeightList_.Count != 0)
					{
						CommonFields.TempFishBehaviors = new RepeatedField<FishBehavior>();
					}
					else
					{
						ActionWeightList_ = CommonFields.DefaultFishBehaviors;
					}
				}
				else
				{
					ActionWeightList_.AddEntriesFrom(p1, _repeated_ActionWeightList_codec);
				}
				break;
			case 106u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
