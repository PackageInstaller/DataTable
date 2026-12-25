using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFishMapInfo : IMessage<ConfigDataFishMapInfo>, IMessage, IEquatable<ConfigDataFishMapInfo>, IDeepCloneable<ConfigDataFishMapInfo>
{
	private static readonly MessageParser<ConfigDataFishMapInfo> _parser = new MessageParser<ConfigDataFishMapInfo>(() => new ConfigDataFishMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MapWidthFieldNumber = 3;

	private int MapWidth_;

	public const int MapHeightFieldNumber = 4;

	private int MapHeight_;

	public const int RefreshTimeFieldNumber = 5;

	private int RefreshTime_;

	public const int FishPointWeightListFieldNumber = 6;

	private static readonly FieldCodec<FishPointRandomInfo> _repeated_FishPointWeightList_codec = FieldCodec.ForMessage(50u, FishPointRandomInfo.Parser);

	private RepeatedField<FishPointRandomInfo> FishPointWeightList_ = CommonFields.DefaultFishPointRandomInfos;

	public const int FishPointSpecialWeightListFieldNumber = 7;

	private static readonly FieldCodec<FishPointRandomInfo> _repeated_FishPointSpecialWeightList_codec = FieldCodec.ForMessage(58u, FishPointRandomInfo.Parser);

	private RepeatedField<FishPointRandomInfo> FishPointSpecialWeightList_ = CommonFields.DefaultFishPointRandomInfos;

	public const int MaxFishPointFieldNumber = 8;

	private int MaxFishPoint_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFishMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFishMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MapWidth
	{
		get
		{
			return MapWidth_;
		}
		set
		{
			MapWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapHeight
	{
		get
		{
			return MapHeight_;
		}
		set
		{
			MapHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RefreshTime
	{
		get
		{
			return RefreshTime_;
		}
		set
		{
			RefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FishPointRandomInfo> FishPointWeightList => FishPointWeightList_;

	[DebuggerNonUserCode]
	public RepeatedField<FishPointRandomInfo> FishPointSpecialWeightList => FishPointSpecialWeightList_;

	[DebuggerNonUserCode]
	public int MaxFishPoint
	{
		get
		{
			return MaxFishPoint_;
		}
		set
		{
			MaxFishPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMapInfo(ConfigDataFishMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MapWidth_ = p1.MapWidth_;
		MapHeight_ = p1.MapHeight_;
		RefreshTime_ = p1.RefreshTime_;
		FishPointWeightList_ = p1.FishPointWeightList_.Clone();
		FishPointSpecialWeightList_ = p1.FishPointSpecialWeightList_.Clone();
		MaxFishPoint_ = p1.MaxFishPoint_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMapInfo Clone()
	{
		return new ConfigDataFishMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFishMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishMapInfo p1)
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
		if (MapWidth != p1.MapWidth)
		{
			return false;
		}
		if (MapHeight != p1.MapHeight)
		{
			return false;
		}
		if (RefreshTime != p1.RefreshTime)
		{
			return false;
		}
		if (!FishPointWeightList_.Equals(p1.FishPointWeightList_))
		{
			return false;
		}
		if (!FishPointSpecialWeightList_.Equals(p1.FishPointSpecialWeightList_))
		{
			return false;
		}
		if (MaxFishPoint != p1.MaxFishPoint)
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
		if (MapWidth != 0)
		{
			num ^= MapWidth.GetHashCode();
		}
		if (MapHeight != 0)
		{
			num ^= MapHeight.GetHashCode();
		}
		if (RefreshTime != 0)
		{
			num ^= RefreshTime.GetHashCode();
		}
		num ^= FishPointWeightList_.GetHashCode();
		num ^= FishPointSpecialWeightList_.GetHashCode();
		if (MaxFishPoint != 0)
		{
			num ^= MaxFishPoint.GetHashCode();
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
		if (MapWidth != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MapWidth);
		}
		if (MapHeight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MapHeight);
		}
		if (RefreshTime != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RefreshTime);
		}
		FishPointWeightList_.WriteTo(p1, _repeated_FishPointWeightList_codec);
		FishPointSpecialWeightList_.WriteTo(p1, _repeated_FishPointSpecialWeightList_codec);
		if (MaxFishPoint != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(MaxFishPoint);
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
		if (MapWidth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapWidth);
		}
		if (MapHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapHeight);
		}
		if (RefreshTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RefreshTime);
		}
		num += FishPointWeightList_.CalculateSize(_repeated_FishPointWeightList_codec);
		num += FishPointSpecialWeightList_.CalculateSize(_repeated_FishPointSpecialWeightList_codec);
		if (MaxFishPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxFishPoint);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFishMapInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MapWidth != 0)
		{
			MapWidth = p1.MapWidth;
		}
		if (p1.MapHeight != 0)
		{
			MapHeight = p1.MapHeight;
		}
		if (p1.RefreshTime != 0)
		{
			RefreshTime = p1.RefreshTime;
		}
		if (FishPointWeightList_ == CommonFields.DefaultFishPointRandomInfos)
		{
			FishPointWeightList_ = CommonFields.TempFishPointRandomInfos;
			FishPointWeightList_.Add(p1.FishPointWeightList_);
			if (FishPointWeightList_.Count != 0)
			{
				CommonFields.TempFishPointRandomInfos = new RepeatedField<FishPointRandomInfo>();
			}
			else
			{
				FishPointWeightList_ = CommonFields.DefaultFishPointRandomInfos;
			}
		}
		else
		{
			FishPointWeightList_.Add(p1.FishPointWeightList_);
		}
		if (FishPointSpecialWeightList_ == CommonFields.DefaultFishPointRandomInfos)
		{
			FishPointSpecialWeightList_ = CommonFields.TempFishPointRandomInfos;
			FishPointSpecialWeightList_.Add(p1.FishPointSpecialWeightList_);
			if (FishPointSpecialWeightList_.Count != 0)
			{
				CommonFields.TempFishPointRandomInfos = new RepeatedField<FishPointRandomInfo>();
			}
			else
			{
				FishPointSpecialWeightList_ = CommonFields.DefaultFishPointRandomInfos;
			}
		}
		else
		{
			FishPointSpecialWeightList_.Add(p1.FishPointSpecialWeightList_);
		}
		if (p1.MaxFishPoint != 0)
		{
			MaxFishPoint = p1.MaxFishPoint;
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
				MapWidth = p1.ReadInt32();
				break;
			case 32u:
				MapHeight = p1.ReadInt32();
				break;
			case 40u:
				RefreshTime = p1.ReadInt32();
				break;
			case 50u:
				if (FishPointWeightList_ == CommonFields.DefaultFishPointRandomInfos)
				{
					FishPointWeightList_ = CommonFields.TempFishPointRandomInfos;
					FishPointWeightList_.AddEntriesFrom(p1, _repeated_FishPointWeightList_codec);
					if (FishPointWeightList_.Count != 0)
					{
						CommonFields.TempFishPointRandomInfos = new RepeatedField<FishPointRandomInfo>();
					}
					else
					{
						FishPointWeightList_ = CommonFields.DefaultFishPointRandomInfos;
					}
				}
				else
				{
					FishPointWeightList_.AddEntriesFrom(p1, _repeated_FishPointWeightList_codec);
				}
				break;
			case 58u:
				if (FishPointSpecialWeightList_ == CommonFields.DefaultFishPointRandomInfos)
				{
					FishPointSpecialWeightList_ = CommonFields.TempFishPointRandomInfos;
					FishPointSpecialWeightList_.AddEntriesFrom(p1, _repeated_FishPointSpecialWeightList_codec);
					if (FishPointSpecialWeightList_.Count != 0)
					{
						CommonFields.TempFishPointRandomInfos = new RepeatedField<FishPointRandomInfo>();
					}
					else
					{
						FishPointSpecialWeightList_ = CommonFields.DefaultFishPointRandomInfos;
					}
				}
				else
				{
					FishPointSpecialWeightList_.AddEntriesFrom(p1, _repeated_FishPointSpecialWeightList_codec);
				}
				break;
			case 64u:
				MaxFishPoint = p1.ReadInt32();
				break;
			}
		}
	}
}
