using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEverydaySignRewardInfo : IMessage<ConfigDataEverydaySignRewardInfo>, IMessage, IEquatable<ConfigDataEverydaySignRewardInfo>, IDeepCloneable<ConfigDataEverydaySignRewardInfo>
{
	private static readonly MessageParser<ConfigDataEverydaySignRewardInfo> _parser = new MessageParser<ConfigDataEverydaySignRewardInfo>(() => new ConfigDataEverydaySignRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MonthTypeFieldNumber = 3;

	private MonthType MonthType_;

	public const int SignDaysFieldNumber = 4;

	private int SignDays_;

	public const int RewardFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Reward_ = CommonFields.DefaultItemInfos;

	public const int SpecialMarkFieldNumber = 6;

	private bool SpecialMark_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEverydaySignRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEverydaySignRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MonthType MonthType
	{
		get
		{
			return MonthType_;
		}
		set
		{
			MonthType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignDays
	{
		get
		{
			return SignDays_;
		}
		set
		{
			SignDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public bool SpecialMark
	{
		get
		{
			return SpecialMark_;
		}
		set
		{
			SpecialMark_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataEverydaySignRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEverydaySignRewardInfo(ConfigDataEverydaySignRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MonthType_ = _1.MonthType_;
		SignDays_ = _1.SignDays_;
		Reward_ = _1.Reward_.Clone();
		SpecialMark_ = _1.SpecialMark_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEverydaySignRewardInfo Clone()
	{
		return new ConfigDataEverydaySignRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEverydaySignRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEverydaySignRewardInfo _1)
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
		if (MonthType != _1.MonthType)
		{
			return false;
		}
		if (SignDays != _1.SignDays)
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (SpecialMark != _1.SpecialMark)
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
		if (MonthType != MonthType.MonthType_None)
		{
			num ^= MonthType.GetHashCode();
		}
		if (SignDays != 0)
		{
			num ^= SignDays.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
		if (SpecialMark)
		{
			num ^= SpecialMark.GetHashCode();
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
		if (MonthType != MonthType.MonthType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)MonthType);
		}
		if (SignDays != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SignDays);
		}
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		if (SpecialMark)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(SpecialMark);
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
		if (MonthType != MonthType.MonthType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MonthType);
		}
		if (SignDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignDays);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (SpecialMark)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEverydaySignRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MonthType != MonthType.MonthType_None)
		{
			MonthType = _1.MonthType;
		}
		if (_1.SignDays != 0)
		{
			SignDays = _1.SignDays;
		}
		if (Reward_ == CommonFields.DefaultItemInfos)
		{
			Reward_ = CommonFields.TempItemInfos;
			Reward_.Add(_1.Reward_);
			if (Reward_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Reward_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Reward_.Add(_1.Reward_);
		}
		if (_1.SpecialMark)
		{
			SpecialMark = _1.SpecialMark;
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
				MonthType_ = (MonthType)_1.ReadEnum();
				break;
			case 32u:
				SignDays = _1.ReadInt32();
				break;
			case 42u:
				if (Reward_ == CommonFields.DefaultItemInfos)
				{
					Reward_ = CommonFields.TempItemInfos;
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
					if (Reward_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Reward_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				}
				break;
			case 48u:
				SpecialMark = _1.ReadBool();
				break;
			}
		}
	}
}
