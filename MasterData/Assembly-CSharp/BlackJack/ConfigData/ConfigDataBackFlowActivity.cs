using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowActivity : IMessage<ConfigDataBackFlowActivity>, IMessage, IEquatable<ConfigDataBackFlowActivity>, IDeepCloneable<ConfigDataBackFlowActivity>
{
	private static readonly MessageParser<ConfigDataBackFlowActivity> _parser = new MessageParser<ConfigDataBackFlowActivity>(() => new ConfigDataBackFlowActivity());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BackFlowIDFieldNumber = 3;

	private int BackFlowID_;

	public const int OrderFieldNumber = 4;

	private int Order_;

	public const int ActivityClientTypeFieldNumber = 5;

	private BackFlowClientType ActivityClientType_;

	public const int ActivityTypeFieldNumber = 6;

	private BackFlowType ActivityType_;

	public const int OperationalActivityParmsFieldNumber = 7;

	private static readonly FieldCodec<ActivityParam> _repeated_OperationalActivityParms_codec = FieldCodec.ForMessage(58u, ActivityParam.Parser);

	private RepeatedField<ActivityParam> OperationalActivityParms_ = CommonFields.DefaultActivityParams;

	public const int RewardFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_Reward_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> Reward_ = CommonFields.DefaultInts;

	public const int ImageFieldNumber = 9;

	private string Image_ = "";

	public const int TitleStrKeyFieldNumber = 10;

	private string TitleStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowActivity> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowActivityReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BackFlowID
	{
		get
		{
			return BackFlowID_;
		}
		set
		{
			BackFlowID_ = value;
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
	public BackFlowClientType ActivityClientType
	{
		get
		{
			return ActivityClientType_;
		}
		set
		{
			ActivityClientType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BackFlowType ActivityType
	{
		get
		{
			return ActivityType_;
		}
		set
		{
			ActivityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActivityParam> OperationalActivityParms => OperationalActivityParms_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Reward => Reward_;

	[DebuggerNonUserCode]
	public string Image
	{
		get
		{
			return Image_;
		}
		set
		{
			Image_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivity()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivity(ConfigDataBackFlowActivity p1)
		: this()
	{
		ID_ = p1.ID_;
		BackFlowID_ = p1.BackFlowID_;
		Order_ = p1.Order_;
		ActivityClientType_ = p1.ActivityClientType_;
		ActivityType_ = p1.ActivityType_;
		OperationalActivityParms_ = p1.OperationalActivityParms_.Clone();
		Reward_ = p1.Reward_.Clone();
		Image_ = p1.Image_;
		TitleStrKey_ = p1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivity Clone()
	{
		return new ConfigDataBackFlowActivity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowActivity);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowActivity p1)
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
		if (BackFlowID != p1.BackFlowID)
		{
			return false;
		}
		if (Order != p1.Order)
		{
			return false;
		}
		if (ActivityClientType != p1.ActivityClientType)
		{
			return false;
		}
		if (ActivityType != p1.ActivityType)
		{
			return false;
		}
		if (!OperationalActivityParms_.Equals(p1.OperationalActivityParms_))
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
		{
			return false;
		}
		if (Image != p1.Image)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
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
		if (BackFlowID != 0)
		{
			num ^= BackFlowID.GetHashCode();
		}
		if (Order != 0)
		{
			num ^= Order.GetHashCode();
		}
		if (ActivityClientType != BackFlowClientType.BackFlowClientType_None)
		{
			num ^= ActivityClientType.GetHashCode();
		}
		if (ActivityType != BackFlowType.BackFlowType_None)
		{
			num ^= ActivityType.GetHashCode();
		}
		num ^= OperationalActivityParms_.GetHashCode();
		num ^= Reward_.GetHashCode();
		if (Image.Length != 0)
		{
			num ^= Image.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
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
		if (BackFlowID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BackFlowID);
		}
		if (Order != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Order);
		}
		if (ActivityClientType != BackFlowClientType.BackFlowClientType_None)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)ActivityClientType);
		}
		if (ActivityType != BackFlowType.BackFlowType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)ActivityType);
		}
		OperationalActivityParms_.WriteTo(p1, _repeated_OperationalActivityParms_codec);
		Reward_.WriteTo(p1, _repeated_Reward_codec);
		if (Image.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(Image);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(TitleStrKey);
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
		if (BackFlowID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackFlowID);
		}
		if (Order != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Order);
		}
		if (ActivityClientType != BackFlowClientType.BackFlowClientType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityClientType);
		}
		if (ActivityType != BackFlowType.BackFlowType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActivityType);
		}
		num += OperationalActivityParms_.CalculateSize(_repeated_OperationalActivityParms_codec);
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (Image.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Image);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowActivity p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.BackFlowID != 0)
		{
			BackFlowID = p1.BackFlowID;
		}
		if (p1.Order != 0)
		{
			Order = p1.Order;
		}
		if (p1.ActivityClientType != BackFlowClientType.BackFlowClientType_None)
		{
			ActivityClientType = p1.ActivityClientType;
		}
		if (p1.ActivityType != BackFlowType.BackFlowType_None)
		{
			ActivityType = p1.ActivityType;
		}
		if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
		{
			OperationalActivityParms_ = CommonFields.TempActivityParams;
			OperationalActivityParms_.Add(p1.OperationalActivityParms_);
			if (OperationalActivityParms_.Count != 0)
			{
				CommonFields.TempActivityParams = new RepeatedField<ActivityParam>();
			}
			else
			{
				OperationalActivityParms_ = CommonFields.DefaultActivityParams;
			}
		}
		else
		{
			OperationalActivityParms_.Add(p1.OperationalActivityParms_);
		}
		if (Reward_ == CommonFields.DefaultInts)
		{
			Reward_ = CommonFields.TempInts;
			Reward_.Add(p1.Reward_);
			if (Reward_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Reward_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Reward_.Add(p1.Reward_);
		}
		if (p1.Image.Length != 0)
		{
			Image = p1.Image;
		}
		if (p1.TitleStrKey.Length != 0)
		{
			TitleStrKey = p1.TitleStrKey;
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
				BackFlowID = p1.ReadInt32();
				break;
			case 32u:
				Order = p1.ReadInt32();
				break;
			case 40u:
				ActivityClientType_ = (BackFlowClientType)p1.ReadEnum();
				break;
			case 48u:
				ActivityType_ = (BackFlowType)p1.ReadEnum();
				break;
			case 58u:
				if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
				{
					OperationalActivityParms_ = CommonFields.TempActivityParams;
					OperationalActivityParms_.AddEntriesFrom(p1, _repeated_OperationalActivityParms_codec);
					if (OperationalActivityParms_.Count != 0)
					{
						CommonFields.TempActivityParams = new RepeatedField<ActivityParam>();
					}
					else
					{
						OperationalActivityParms_ = CommonFields.DefaultActivityParams;
					}
				}
				else
				{
					OperationalActivityParms_.AddEntriesFrom(p1, _repeated_OperationalActivityParms_codec);
				}
				break;
			case 64u:
			case 66u:
				if (Reward_ == CommonFields.DefaultInts)
				{
					Reward_ = CommonFields.TempInts;
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
					if (Reward_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Reward_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				}
				break;
			case 74u:
				Image = string.Intern(p1.ReadString());
				break;
			case 82u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
