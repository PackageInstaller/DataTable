using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFishPointInfo : IMessage<ConfigDataFishPointInfo>, IMessage, IEquatable<ConfigDataFishPointInfo>, IDeepCloneable<ConfigDataFishPointInfo>
{
	private static readonly MessageParser<ConfigDataFishPointInfo> _parser = new MessageParser<ConfigDataFishPointInfo>(() => new ConfigDataFishPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FishPointTypeFieldNumber = 3;

	private FishPointType FishPointType_;

	public const int FishFieldNumber = 4;

	private static readonly FieldCodec<GetFishInfo> _repeated_Fish_codec = FieldCodec.ForMessage(34u, GetFishInfo.Parser);

	private RepeatedField<GetFishInfo> Fish_ = CommonFields.DefaultGetFishInfos;

	public const int FishTimeFieldNumber = 5;

	private int FishTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFishPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFishPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public FishPointType FishPointType
	{
		get
		{
			return FishPointType_;
		}
		set
		{
			FishPointType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<GetFishInfo> Fish => Fish_;

	[DebuggerNonUserCode]
	public int FishTime
	{
		get
		{
			return FishTime_;
		}
		set
		{
			FishTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFishPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishPointInfo(ConfigDataFishPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		FishPointType_ = p1.FishPointType_;
		Fish_ = p1.Fish_.Clone();
		FishTime_ = p1.FishTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishPointInfo Clone()
	{
		return new ConfigDataFishPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFishPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishPointInfo p1)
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
		if (FishPointType != p1.FishPointType)
		{
			return false;
		}
		if (!Fish_.Equals(p1.Fish_))
		{
			return false;
		}
		if (FishTime != p1.FishTime)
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
		if (FishPointType != FishPointType.FishPointType_Invalid)
		{
			num ^= FishPointType.GetHashCode();
		}
		num ^= Fish_.GetHashCode();
		if (FishTime != 0)
		{
			num ^= FishTime.GetHashCode();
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
		if (FishPointType != FishPointType.FishPointType_Invalid)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)FishPointType);
		}
		Fish_.WriteTo(p1, _repeated_Fish_codec);
		if (FishTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(FishTime);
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
		if (FishPointType != FishPointType.FishPointType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FishPointType);
		}
		num += Fish_.CalculateSize(_repeated_Fish_codec);
		if (FishTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FishTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFishPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.FishPointType != FishPointType.FishPointType_Invalid)
		{
			FishPointType = p1.FishPointType;
		}
		if (Fish_ == CommonFields.DefaultGetFishInfos)
		{
			Fish_ = CommonFields.TempGetFishInfos;
			Fish_.Add(p1.Fish_);
			if (Fish_.Count != 0)
			{
				CommonFields.TempGetFishInfos = new RepeatedField<GetFishInfo>();
			}
			else
			{
				Fish_ = CommonFields.DefaultGetFishInfos;
			}
		}
		else
		{
			Fish_.Add(p1.Fish_);
		}
		if (p1.FishTime != 0)
		{
			FishTime = p1.FishTime;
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
				FishPointType_ = (FishPointType)p1.ReadEnum();
				break;
			case 34u:
				if (Fish_ == CommonFields.DefaultGetFishInfos)
				{
					Fish_ = CommonFields.TempGetFishInfos;
					Fish_.AddEntriesFrom(p1, _repeated_Fish_codec);
					if (Fish_.Count != 0)
					{
						CommonFields.TempGetFishInfos = new RepeatedField<GetFishInfo>();
					}
					else
					{
						Fish_ = CommonFields.DefaultGetFishInfos;
					}
				}
				else
				{
					Fish_.AddEntriesFrom(p1, _repeated_Fish_codec);
				}
				break;
			case 40u:
				FishTime = p1.ReadInt32();
				break;
			}
		}
	}
}
