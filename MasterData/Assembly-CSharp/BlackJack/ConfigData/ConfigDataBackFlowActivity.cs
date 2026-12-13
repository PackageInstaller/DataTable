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

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivity()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivity(ConfigDataBackFlowActivity _1)
		: this()
	{
		ID_ = _1.ID_;
		BackFlowID_ = _1.BackFlowID_;
		Order_ = _1.Order_;
		ActivityClientType_ = _1.ActivityClientType_;
		ActivityType_ = _1.ActivityType_;
		OperationalActivityParms_ = _1.OperationalActivityParms_.Clone();
		Reward_ = _1.Reward_.Clone();
		Image_ = _1.Image_;
		TitleStrKey_ = _1.TitleStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowActivity Clone()
	{
		return new ConfigDataBackFlowActivity(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBackFlowActivity);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowActivity _1)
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
		if (BackFlowID != _1.BackFlowID)
		{
			return false;
		}
		if (Order != _1.Order)
		{
			return false;
		}
		if (ActivityClientType != _1.ActivityClientType)
		{
			return false;
		}
		if (ActivityType != _1.ActivityType)
		{
			return false;
		}
		if (!OperationalActivityParms_.Equals(_1.OperationalActivityParms_))
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (Image != _1.Image)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (BackFlowID != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BackFlowID);
		}
		if (Order != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Order);
		}
		if (ActivityClientType != BackFlowClientType.BackFlowClientType_None)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)ActivityClientType);
		}
		if (ActivityType != BackFlowType.BackFlowType_None)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)ActivityType);
		}
		OperationalActivityParms_.WriteTo(_1, _repeated_OperationalActivityParms_codec);
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		if (Image.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(Image);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(TitleStrKey);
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
	public void MergeFrom(ConfigDataBackFlowActivity _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BackFlowID != 0)
		{
			BackFlowID = _1.BackFlowID;
		}
		if (_1.Order != 0)
		{
			Order = _1.Order;
		}
		if (_1.ActivityClientType != BackFlowClientType.BackFlowClientType_None)
		{
			ActivityClientType = _1.ActivityClientType;
		}
		if (_1.ActivityType != BackFlowType.BackFlowType_None)
		{
			ActivityType = _1.ActivityType;
		}
		if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
		{
			OperationalActivityParms_ = CommonFields.TempActivityParams;
			OperationalActivityParms_.Add(_1.OperationalActivityParms_);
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
			OperationalActivityParms_.Add(_1.OperationalActivityParms_);
		}
		if (Reward_ == CommonFields.DefaultInts)
		{
			Reward_ = CommonFields.TempInts;
			Reward_.Add(_1.Reward_);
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
			Reward_.Add(_1.Reward_);
		}
		if (_1.Image.Length != 0)
		{
			Image = _1.Image;
		}
		if (_1.TitleStrKey.Length != 0)
		{
			TitleStrKey = _1.TitleStrKey;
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
				BackFlowID = _1.ReadInt32();
				break;
			case 32u:
				Order = _1.ReadInt32();
				break;
			case 40u:
				ActivityClientType_ = (BackFlowClientType)_1.ReadEnum();
				break;
			case 48u:
				ActivityType_ = (BackFlowType)_1.ReadEnum();
				break;
			case 58u:
				if (OperationalActivityParms_ == CommonFields.DefaultActivityParams)
				{
					OperationalActivityParms_ = CommonFields.TempActivityParams;
					OperationalActivityParms_.AddEntriesFrom(_1, _repeated_OperationalActivityParms_codec);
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
					OperationalActivityParms_.AddEntriesFrom(_1, _repeated_OperationalActivityParms_codec);
				}
				break;
			case 64u:
			case 66u:
				if (Reward_ == CommonFields.DefaultInts)
				{
					Reward_ = CommonFields.TempInts;
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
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
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				}
				break;
			case 74u:
				Image = string.Intern(_1.ReadString());
				break;
			case 82u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
