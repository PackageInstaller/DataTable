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
	public ConfigDataFishMapInfo(ConfigDataFishMapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MapWidth_ = _1.MapWidth_;
		MapHeight_ = _1.MapHeight_;
		RefreshTime_ = _1.RefreshTime_;
		FishPointWeightList_ = _1.FishPointWeightList_.Clone();
		FishPointSpecialWeightList_ = _1.FishPointSpecialWeightList_.Clone();
		MaxFishPoint_ = _1.MaxFishPoint_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFishMapInfo Clone()
	{
		return new ConfigDataFishMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFishMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFishMapInfo _1)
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
		if (MapWidth != _1.MapWidth)
		{
			return false;
		}
		if (MapHeight != _1.MapHeight)
		{
			return false;
		}
		if (RefreshTime != _1.RefreshTime)
		{
			return false;
		}
		if (!FishPointWeightList_.Equals(_1.FishPointWeightList_))
		{
			return false;
		}
		if (!FishPointSpecialWeightList_.Equals(_1.FishPointSpecialWeightList_))
		{
			return false;
		}
		if (MaxFishPoint != _1.MaxFishPoint)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (MapWidth != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MapWidth);
		}
		if (MapHeight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MapHeight);
		}
		if (RefreshTime != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RefreshTime);
		}
		FishPointWeightList_.WriteTo(_1, _repeated_FishPointWeightList_codec);
		FishPointSpecialWeightList_.WriteTo(_1, _repeated_FishPointSpecialWeightList_codec);
		if (MaxFishPoint != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(MaxFishPoint);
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
	public void MergeFrom(ConfigDataFishMapInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MapWidth != 0)
		{
			MapWidth = _1.MapWidth;
		}
		if (_1.MapHeight != 0)
		{
			MapHeight = _1.MapHeight;
		}
		if (_1.RefreshTime != 0)
		{
			RefreshTime = _1.RefreshTime;
		}
		if (FishPointWeightList_ == CommonFields.DefaultFishPointRandomInfos)
		{
			FishPointWeightList_ = CommonFields.TempFishPointRandomInfos;
			FishPointWeightList_.Add(_1.FishPointWeightList_);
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
			FishPointWeightList_.Add(_1.FishPointWeightList_);
		}
		if (FishPointSpecialWeightList_ == CommonFields.DefaultFishPointRandomInfos)
		{
			FishPointSpecialWeightList_ = CommonFields.TempFishPointRandomInfos;
			FishPointSpecialWeightList_.Add(_1.FishPointSpecialWeightList_);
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
			FishPointSpecialWeightList_.Add(_1.FishPointSpecialWeightList_);
		}
		if (_1.MaxFishPoint != 0)
		{
			MaxFishPoint = _1.MaxFishPoint;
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
				MapWidth = _1.ReadInt32();
				break;
			case 32u:
				MapHeight = _1.ReadInt32();
				break;
			case 40u:
				RefreshTime = _1.ReadInt32();
				break;
			case 50u:
				if (FishPointWeightList_ == CommonFields.DefaultFishPointRandomInfos)
				{
					FishPointWeightList_ = CommonFields.TempFishPointRandomInfos;
					FishPointWeightList_.AddEntriesFrom(_1, _repeated_FishPointWeightList_codec);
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
					FishPointWeightList_.AddEntriesFrom(_1, _repeated_FishPointWeightList_codec);
				}
				break;
			case 58u:
				if (FishPointSpecialWeightList_ == CommonFields.DefaultFishPointRandomInfos)
				{
					FishPointSpecialWeightList_ = CommonFields.TempFishPointRandomInfos;
					FishPointSpecialWeightList_.AddEntriesFrom(_1, _repeated_FishPointSpecialWeightList_codec);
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
					FishPointSpecialWeightList_.AddEntriesFrom(_1, _repeated_FishPointSpecialWeightList_codec);
				}
				break;
			case 64u:
				MaxFishPoint = _1.ReadInt32();
				break;
			}
		}
	}
}
