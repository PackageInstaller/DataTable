using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDropRewardInfo : IMessage<ConfigDataDropRewardInfo>, IMessage, IEquatable<ConfigDataDropRewardInfo>, IDeepCloneable<ConfigDataDropRewardInfo>
{
	private static readonly MessageParser<ConfigDataDropRewardInfo> _parser = new MessageParser<ConfigDataDropRewardInfo>(() => new ConfigDataDropRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DropTypeFieldNumber = 3;

	private DropType DropType_;

	public const int DropRewardsFieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_DropRewards_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> DropRewards_ = CommonFields.DefaultItemInfos;

	public const int IsHideCountFieldNumber = 5;

	private bool IsHideCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDropRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDropRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public DropType DropType
	{
		get
		{
			return DropType_;
		}
		set
		{
			DropType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> DropRewards => DropRewards_;

	[DebuggerNonUserCode]
	public bool IsHideCount
	{
		get
		{
			return IsHideCount_;
		}
		set
		{
			IsHideCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataDropRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDropRewardInfo(ConfigDataDropRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		DropType_ = _1.DropType_;
		DropRewards_ = _1.DropRewards_.Clone();
		IsHideCount_ = _1.IsHideCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDropRewardInfo Clone()
	{
		return new ConfigDataDropRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDropRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDropRewardInfo _1)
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
		if (DropType != _1.DropType)
		{
			return false;
		}
		if (!DropRewards_.Equals(_1.DropRewards_))
		{
			return false;
		}
		if (IsHideCount != _1.IsHideCount)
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
		if (DropType != DropType.DropType_Unknow)
		{
			num ^= DropType.GetHashCode();
		}
		num ^= DropRewards_.GetHashCode();
		if (IsHideCount)
		{
			num ^= IsHideCount.GetHashCode();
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
		if (DropType != DropType.DropType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)DropType);
		}
		DropRewards_.WriteTo(_1, _repeated_DropRewards_codec);
		if (IsHideCount)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsHideCount);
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
		if (DropType != DropType.DropType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DropType);
		}
		num += DropRewards_.CalculateSize(_repeated_DropRewards_codec);
		if (IsHideCount)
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
	public void MergeFrom(ConfigDataDropRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.DropType != DropType.DropType_Unknow)
		{
			DropType = _1.DropType;
		}
		if (DropRewards_ == CommonFields.DefaultItemInfos)
		{
			DropRewards_ = CommonFields.TempItemInfos;
			DropRewards_.Add(_1.DropRewards_);
			if (DropRewards_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				DropRewards_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			DropRewards_.Add(_1.DropRewards_);
		}
		if (_1.IsHideCount)
		{
			IsHideCount = _1.IsHideCount;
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
				DropType_ = (DropType)_1.ReadEnum();
				break;
			case 34u:
				if (DropRewards_ == CommonFields.DefaultItemInfos)
				{
					DropRewards_ = CommonFields.TempItemInfos;
					DropRewards_.AddEntriesFrom(_1, _repeated_DropRewards_codec);
					if (DropRewards_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						DropRewards_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					DropRewards_.AddEntriesFrom(_1, _repeated_DropRewards_codec);
				}
				break;
			case 40u:
				IsHideCount = _1.ReadBool();
				break;
			}
		}
	}
}
