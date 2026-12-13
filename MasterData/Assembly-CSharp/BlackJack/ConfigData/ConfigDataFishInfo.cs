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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFishInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishInfo(ConfigDataFishInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		MoveSpeed_ = _1.MoveSpeed_;
		AddSpeed_ = _1.AddSpeed_;
		ProgessSpeed_ = _1.ProgessSpeed_;
		OriginMinus_ = _1.OriginMinus_;
		Rarity_ = _1.Rarity_;
		Energy_ = _1.Energy_;
		Score_ = _1.Score_;
		MinusSpeed_ = _1.MinusSpeed_;
		ActionWeightList_ = _1.ActionWeightList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishInfo Clone()
	{
		return new ConfigDataFishInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFishInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishInfo _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (MoveSpeed != _1.MoveSpeed)
		{
			return false;
		}
		if (AddSpeed != _1.AddSpeed)
		{
			return false;
		}
		if (ProgessSpeed != _1.ProgessSpeed)
		{
			return false;
		}
		if (OriginMinus != _1.OriginMinus)
		{
			return false;
		}
		if (Rarity != _1.Rarity)
		{
			return false;
		}
		if (Energy != _1.Energy)
		{
			return false;
		}
		if (Score != _1.Score)
		{
			return false;
		}
		if (MinusSpeed != _1.MinusSpeed)
		{
			return false;
		}
		if (!ActionWeightList_.Equals(_1.ActionWeightList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		if (MoveSpeed != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MoveSpeed);
		}
		if (AddSpeed != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(AddSpeed);
		}
		if (ProgessSpeed != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ProgessSpeed);
		}
		if (OriginMinus != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(OriginMinus);
		}
		if (Rarity != Rarity.Rarity_None)
		{
			_1.WriteRawTag(64);
			_1.WriteEnum((int)Rarity);
		}
		if (Energy != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(Energy);
		}
		if (Score != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Score);
		}
		if (MinusSpeed != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(MinusSpeed);
		}
		ActionWeightList_.WriteTo(_1, _repeated_ActionWeightList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataFishInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.MoveSpeed != 0)
		{
			MoveSpeed = _1.MoveSpeed;
		}
		if (_1.AddSpeed != 0)
		{
			AddSpeed = _1.AddSpeed;
		}
		if (_1.ProgessSpeed != 0)
		{
			ProgessSpeed = _1.ProgessSpeed;
		}
		if (_1.OriginMinus != 0)
		{
			OriginMinus = _1.OriginMinus;
		}
		if (_1.Rarity != Rarity.Rarity_None)
		{
			Rarity = _1.Rarity;
		}
		if (_1.Energy != 0)
		{
			Energy = _1.Energy;
		}
		if (_1.Score != 0)
		{
			Score = _1.Score;
		}
		if (_1.MinusSpeed != 0)
		{
			MinusSpeed = _1.MinusSpeed;
		}
		if (ActionWeightList_ == CommonFields.DefaultFishBehaviors)
		{
			ActionWeightList_ = CommonFields.TempFishBehaviors;
			ActionWeightList_.Add(_1.ActionWeightList_);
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
			ActionWeightList_.Add(_1.ActionWeightList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
			case 26u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 32u:
				MoveSpeed = _1.ReadInt32();
				break;
			case 40u:
				AddSpeed = _1.ReadInt32();
				break;
			case 48u:
				ProgessSpeed = _1.ReadInt32();
				break;
			case 56u:
				OriginMinus = _1.ReadInt32();
				break;
			case 64u:
				Rarity_ = (Rarity)_1.ReadEnum();
				break;
			case 72u:
				Energy = _1.ReadInt32();
				break;
			case 80u:
				Score = _1.ReadInt32();
				break;
			case 88u:
				MinusSpeed = _1.ReadInt32();
				break;
			case 98u:
				if (ActionWeightList_ == CommonFields.DefaultFishBehaviors)
				{
					ActionWeightList_ = CommonFields.TempFishBehaviors;
					ActionWeightList_.AddEntriesFrom(_1, _repeated_ActionWeightList_codec);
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
					ActionWeightList_.AddEntriesFrom(_1, _repeated_ActionWeightList_codec);
				}
				break;
			case 106u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
