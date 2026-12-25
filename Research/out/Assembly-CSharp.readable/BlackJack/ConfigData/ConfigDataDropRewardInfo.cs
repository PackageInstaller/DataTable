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
	public ConfigDataDropRewardInfo(ConfigDataDropRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DropType_ = p1.DropType_;
		DropRewards_ = p1.DropRewards_.Clone();
		IsHideCount_ = p1.IsHideCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDropRewardInfo Clone()
	{
		return new ConfigDataDropRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataDropRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDropRewardInfo p1)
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
		if (DropType != p1.DropType)
		{
			return false;
		}
		if (!DropRewards_.Equals(p1.DropRewards_))
		{
			return false;
		}
		if (IsHideCount != p1.IsHideCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (DropType != DropType.DropType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)DropType);
		}
		DropRewards_.WriteTo(p1, _repeated_DropRewards_codec);
		if (IsHideCount)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsHideCount);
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
	public void MergeFrom(ConfigDataDropRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.DropType != DropType.DropType_Unknow)
		{
			DropType = p1.DropType;
		}
		if (DropRewards_ == CommonFields.DefaultItemInfos)
		{
			DropRewards_ = CommonFields.TempItemInfos;
			DropRewards_.Add(p1.DropRewards_);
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
			DropRewards_.Add(p1.DropRewards_);
		}
		if (p1.IsHideCount)
		{
			IsHideCount = p1.IsHideCount;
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
				DropType_ = (DropType)p1.ReadEnum();
				break;
			case 34u:
				if (DropRewards_ == CommonFields.DefaultItemInfos)
				{
					DropRewards_ = CommonFields.TempItemInfos;
					DropRewards_.AddEntriesFrom(p1, _repeated_DropRewards_codec);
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
					DropRewards_.AddEntriesFrom(p1, _repeated_DropRewards_codec);
				}
				break;
			case 40u:
				IsHideCount = p1.ReadBool();
				break;
			}
		}
	}
}
