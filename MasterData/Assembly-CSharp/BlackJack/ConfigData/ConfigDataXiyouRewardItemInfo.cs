using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouRewardItemInfo : IMessage<ConfigDataXiyouRewardItemInfo>, IMessage, IEquatable<ConfigDataXiyouRewardItemInfo>, IDeepCloneable<ConfigDataXiyouRewardItemInfo>
{
	private static readonly MessageParser<ConfigDataXiyouRewardItemInfo> _parser = new MessageParser<ConfigDataXiyouRewardItemInfo>(() => new ConfigDataXiyouRewardItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardTypeFieldNumber = 3;

	private XiyouRewardType RewardType_;

	public const int ProbabilityFieldNumber = 4;

	private int Probability_;

	public const int P1FieldNumber = 5;

	private int P1_;

	public const int P2FieldNumber = 6;

	private int P2_;

	public const int P3FieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_P3_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> P3_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 8;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouRewardItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouRewardItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public XiyouRewardType RewardType
	{
		get
		{
			return RewardType_;
		}
		set
		{
			RewardType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Probability
	{
		get
		{
			return Probability_;
		}
		set
		{
			Probability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> P3 => P3_;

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouRewardItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRewardItemInfo(ConfigDataXiyouRewardItemInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RewardType_ = _1.RewardType_;
		Probability_ = _1.Probability_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		P3_ = _1.P3_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRewardItemInfo Clone()
	{
		return new ConfigDataXiyouRewardItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouRewardItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouRewardItemInfo _1)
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
		if (RewardType != _1.RewardType)
		{
			return false;
		}
		if (Probability != _1.Probability)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (!P3_.Equals(_1.P3_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (RewardType != XiyouRewardType.XiyouRewardType_None)
		{
			num ^= RewardType.GetHashCode();
		}
		if (Probability != 0)
		{
			num ^= Probability.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		num ^= P3_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (RewardType != XiyouRewardType.XiyouRewardType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)RewardType);
		}
		if (Probability != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Probability);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(P2);
		}
		P3_.WriteTo(_1, _repeated_P3_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescStrKey);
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
		if (RewardType != XiyouRewardType.XiyouRewardType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardType);
		}
		if (Probability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Probability);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		num += P3_.CalculateSize(_repeated_P3_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouRewardItemInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RewardType != XiyouRewardType.XiyouRewardType_None)
		{
			RewardType = _1.RewardType;
		}
		if (_1.Probability != 0)
		{
			Probability = _1.Probability;
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (P3_ == CommonFields.DefaultInts)
		{
			P3_ = CommonFields.TempInts;
			P3_.Add(_1.P3_);
			if (P3_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				P3_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			P3_.Add(_1.P3_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				RewardType_ = (XiyouRewardType)_1.ReadEnum();
				break;
			case 32u:
				Probability = _1.ReadInt32();
				break;
			case 40u:
				P1 = _1.ReadInt32();
				break;
			case 48u:
				P2 = _1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (P3_ == CommonFields.DefaultInts)
				{
					P3_ = CommonFields.TempInts;
					P3_.AddEntriesFrom(_1, _repeated_P3_codec);
					if (P3_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						P3_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					P3_.AddEntriesFrom(_1, _repeated_P3_codec);
				}
				break;
			case 66u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
