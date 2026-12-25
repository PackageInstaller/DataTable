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

	public string Desc => ConfigDataUtils._0024Shb(BuddhaAffixInfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixInfo(ConfigDataBuddhaAffixInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EffectTarget_ = p1.EffectTarget_;
		DifficultyScore_ = p1.DifficultyScore_;
		Type_ = p1.Type_;
		ParamList_ = p1.ParamList_.Clone();
		Price_ = p1.Price_;
		UnlockScore_ = p1.UnlockScore_;
		Icon_ = p1.Icon_;
		Order_ = p1.Order_;
		BuddhaAffixInfoStrKey_ = p1.BuddhaAffixInfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBuddhaAffixInfo Clone()
	{
		return new ConfigDataBuddhaAffixInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBuddhaAffixInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBuddhaAffixInfo p1)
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
		if (EffectTarget != p1.EffectTarget)
		{
			return false;
		}
		if (DifficultyScore != p1.DifficultyScore)
		{
			return false;
		}
		if (Type != p1.Type)
		{
			return false;
		}
		if (!ParamList_.Equals(p1.ParamList_))
		{
			return false;
		}
		if (Price != p1.Price)
		{
			return false;
		}
		if (UnlockScore != p1.UnlockScore)
		{
			return false;
		}
		if (Icon != p1.Icon)
		{
			return false;
		}
		if (Order != p1.Order)
		{
			return false;
		}
		if (BuddhaAffixInfoStrKey != p1.BuddhaAffixInfoStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)EffectTarget);
		}
		if (DifficultyScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(DifficultyScore);
		}
		if (Type != BuddhaAffixType.BuddhaAffixType_Unknow)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)Type);
		}
		ParamList_.WriteTo(p1, _repeated_ParamList_codec);
		if (Price != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Price);
		}
		if (UnlockScore != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(UnlockScore);
		}
		if (Icon.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Icon);
		}
		if (Order != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Order);
		}
		if (BuddhaAffixInfoStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(BuddhaAffixInfoStrKey);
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
	public void MergeFrom(ConfigDataBuddhaAffixInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.EffectTarget != BuddhaAffixEffectTarget.BuddhaAffixEffectTarget_None)
		{
			EffectTarget = p1.EffectTarget;
		}
		if (p1.DifficultyScore != 0)
		{
			DifficultyScore = p1.DifficultyScore;
		}
		if (p1.Type != BuddhaAffixType.BuddhaAffixType_Unknow)
		{
			Type = p1.Type;
		}
		if (ParamList_ == CommonFields.DefaultInts)
		{
			ParamList_ = CommonFields.TempInts;
			ParamList_.Add(p1.ParamList_);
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
			ParamList_.Add(p1.ParamList_);
		}
		if (p1.Price != 0)
		{
			Price = p1.Price;
		}
		if (p1.UnlockScore != 0)
		{
			UnlockScore = p1.UnlockScore;
		}
		if (p1.Icon.Length != 0)
		{
			Icon = p1.Icon;
		}
		if (p1.Order != 0)
		{
			Order = p1.Order;
		}
		if (p1.BuddhaAffixInfoStrKey.Length != 0)
		{
			BuddhaAffixInfoStrKey = p1.BuddhaAffixInfoStrKey;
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
				EffectTarget_ = (BuddhaAffixEffectTarget)p1.ReadEnum();
				break;
			case 32u:
				DifficultyScore = p1.ReadInt32();
				break;
			case 40u:
				Type_ = (BuddhaAffixType)p1.ReadEnum();
				break;
			case 48u:
			case 50u:
				if (ParamList_ == CommonFields.DefaultInts)
				{
					ParamList_ = CommonFields.TempInts;
					ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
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
					ParamList_.AddEntriesFrom(p1, _repeated_ParamList_codec);
				}
				break;
			case 56u:
				Price = p1.ReadInt32();
				break;
			case 64u:
				UnlockScore = p1.ReadInt32();
				break;
			case 74u:
				Icon = string.Intern(p1.ReadString());
				break;
			case 80u:
				Order = p1.ReadInt32();
				break;
			case 90u:
				BuddhaAffixInfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
