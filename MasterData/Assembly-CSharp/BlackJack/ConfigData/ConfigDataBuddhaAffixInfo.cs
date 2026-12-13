using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBuddhaAffixInfo : IMessage<ConfigDataBuddhaAffixInfo>, IMessage, IEquatable<ConfigDataBuddhaAffixInfo>, IDeepCloneable<ConfigDataBuddhaAffixInfo>
{
	private static readonly MessageParser<ConfigDataBuddhaAffixInfo> _parser = new MessageParser<ConfigDataBuddhaAffixInfo>(() => new ConfigDataBuddhaAffixInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EffectTargetFieldNumber = 3;

	private BuddhaAffixEffectTarget EffectTarget_;

	public const int DifficultyScoreFieldNumber = 4;

	private int DifficultyScore_;

	public const int TypeFieldNumber = 5;

	private BuddhaAffixType Type_;

	public const int ParamListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ParamList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ParamList_ = CommonFields.DefaultInts;

	public const int PriceFieldNumber = 7;

	private int Price_;

	public const int UnlockScoreFieldNumber = 8;

	private int UnlockScore_;

	public const int IconFieldNumber = 9;

	private string Icon_ = "";

	public const int OrderFieldNumber = 10;

	private int Order_;

	public const int BuddhaAffixInfoStrKeyFieldNumber = 11;

	private string BuddhaAffixInfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBuddhaAffixInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBuddhaAffixInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BuddhaAffixEffectTarget EffectTarget
	{
		get
		{
			return EffectTarget_;
		}
		set
		{
			EffectTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DifficultyScore
	{
		get
		{
			return DifficultyScore_;
		}
		set
		{
			DifficultyScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuddhaAffixType Type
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
	public RepeatedField<int> ParamList => ParamList_;

	[DebuggerNonUserCode]
	public int Price
	{
		get
		{
			return Price_;
		}
		set
		{
			Price_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockScore
	{
		get
		{
			return UnlockScore_;
		}
		set
		{
			UnlockScore_ = value;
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
	public int Order
	{
		get
		{
			return Order_;
		}
		set
		{
			Order_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BuddhaAffixInfoStrKey
	{
		get
		{
			return BuddhaAffixInfoStrKey_;
		}
		set
		{
			BuddhaAffixInfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(BuddhaAffixInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixInfo(ConfigDataBuddhaAffixInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EffectTarget_ = _1.EffectTarget_;
		DifficultyScore_ = _1.DifficultyScore_;
		Type_ = _1.Type_;
		ParamList_ = _1.ParamList_.Clone();
		Price_ = _1.Price_;
		UnlockScore_ = _1.UnlockScore_;
		Icon_ = _1.Icon_;
		Order_ = _1.Order_;
		BuddhaAffixInfoStrKey_ = _1.BuddhaAffixInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixInfo Clone()
	{
		return new ConfigDataBuddhaAffixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBuddhaAffixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaAffixInfo _1)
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
		if (EffectTarget != _1.EffectTarget)
		{
			return false;
		}
		if (DifficultyScore != _1.DifficultyScore)
		{
			return false;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (!ParamList_.Equals(_1.ParamList_))
		{
			return false;
		}
		if (Price != _1.Price)
		{
			return false;
		}
		if (UnlockScore != _1.UnlockScore)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (Order != _1.Order)
		{
			return false;
		}
		if (BuddhaAffixInfoStrKey != _1.BuddhaAffixInfoStrKey)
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
		if (EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_None)
		{
			num ^= EffectTarget.GetHashCode();
		}
		if (DifficultyScore != 0)
		{
			num ^= DifficultyScore.GetHashCode();
		}
		if (Type != BuddhaAffixType.BuddhaAffixType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		num ^= ParamList_.GetHashCode();
		if (Price != 0)
		{
			num ^= Price.GetHashCode();
		}
		if (UnlockScore != 0)
		{
			num ^= UnlockScore.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (Order != 0)
		{
			num ^= Order.GetHashCode();
		}
		if (BuddhaAffixInfoStrKey.Length != 0)
		{
			num ^= BuddhaAffixInfoStrKey.GetHashCode();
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
		if (EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)EffectTarget);
		}
		if (DifficultyScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DifficultyScore);
		}
		if (Type != BuddhaAffixType.BuddhaAffixType_Unknow)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)Type);
		}
		ParamList_.WriteTo(_1, _repeated_ParamList_codec);
		if (Price != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Price);
		}
		if (UnlockScore != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(UnlockScore);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Icon);
		}
		if (Order != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(Order);
		}
		if (BuddhaAffixInfoStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(BuddhaAffixInfoStrKey);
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
		if (EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectTarget);
		}
		if (DifficultyScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyScore);
		}
		if (Type != BuddhaAffixType.BuddhaAffixType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += ParamList_.CalculateSize(_repeated_ParamList_codec);
		if (Price != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Price);
		}
		if (UnlockScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockScore);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (Order != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Order);
		}
		if (BuddhaAffixInfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BuddhaAffixInfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBuddhaAffixInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_None)
		{
			EffectTarget = _1.EffectTarget;
		}
		if (_1.DifficultyScore != 0)
		{
			DifficultyScore = _1.DifficultyScore;
		}
		if (_1.Type != BuddhaAffixType.BuddhaAffixType_Unknow)
		{
			Type = _1.Type;
		}
		if (ParamList_ == CommonFields.DefaultInts)
		{
			ParamList_ = CommonFields.TempInts;
			ParamList_.Add(_1.ParamList_);
			if (ParamList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ParamList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ParamList_.Add(_1.ParamList_);
		}
		if (_1.Price != 0)
		{
			Price = _1.Price;
		}
		if (_1.UnlockScore != 0)
		{
			UnlockScore = _1.UnlockScore;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (_1.Order != 0)
		{
			Order = _1.Order;
		}
		if (_1.BuddhaAffixInfoStrKey.Length != 0)
		{
			BuddhaAffixInfoStrKey = _1.BuddhaAffixInfoStrKey;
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
				EffectTarget_ = (BuddhaAffixEffectTarget)_1.ReadEnum();
				break;
			case 32u:
				DifficultyScore = _1.ReadInt32();
				break;
			case 40u:
				Type_ = (BuddhaAffixType)_1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (ParamList_ == CommonFields.DefaultInts)
				{
					ParamList_ = CommonFields.TempInts;
					ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
					if (ParamList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ParamList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ParamList_.AddEntriesFrom(_1, _repeated_ParamList_codec);
				}
				break;
			case 56u:
				Price = _1.ReadInt32();
				break;
			case 64u:
				UnlockScore = _1.ReadInt32();
				break;
			case 74u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 80u:
				Order = _1.ReadInt32();
				break;
			case 90u:
				BuddhaAffixInfoStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
