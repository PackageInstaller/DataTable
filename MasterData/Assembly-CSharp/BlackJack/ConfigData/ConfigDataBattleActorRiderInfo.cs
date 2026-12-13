using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleActorRiderInfo : IMessage<ConfigDataBattleActorRiderInfo>, IMessage, IEquatable<ConfigDataBattleActorRiderInfo>, IDeepCloneable<ConfigDataBattleActorRiderInfo>
{
	private static readonly MessageParser<ConfigDataBattleActorRiderInfo> _parser = new MessageParser<ConfigDataBattleActorRiderInfo>(() => new ConfigDataBattleActorRiderInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RiderBufIdFieldNumber = 3;

	private int RiderBufId_;

	public const int ShiBufIdFieldNumber = 4;

	private int ShiBufId_;

	public const int InitShiLevelFieldNumber = 5;

	private int InitShiLevel_;

	public const int MaxShiLevelFieldNumber = 6;

	private int MaxShiLevel_;

	public const int MoveLengthToGetShiInRiderFieldNumber = 7;

	private int MoveLengthToGetShiInRider_;

	public const int RemoveShiInRiderWhenAttackedFieldNumber = 8;

	private int RemoveShiInRiderWhenAttacked_;

	public const int MoveLengthToGetShiInNoRiderFieldNumber = 9;

	private int MoveLengthToGetShiInNoRider_;

	public const int GetOnRiderAttachBufListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_GetOnRiderAttachBufList_codec = FieldCodec.ForInt32(82u);

	private RepeatedField<int> GetOnRiderAttachBufList_ = CommonFields.DefaultInts;

	public const int GetOffRiderAttachBufListFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_GetOffRiderAttachBufList_codec = FieldCodec.ForInt32(90u);

	private RepeatedField<int> GetOffRiderAttachBufList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleActorRiderInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleActorRiderInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RiderBufId
	{
		get
		{
			return RiderBufId_;
		}
		set
		{
			RiderBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ShiBufId
	{
		get
		{
			return ShiBufId_;
		}
		set
		{
			ShiBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int InitShiLevel
	{
		get
		{
			return InitShiLevel_;
		}
		set
		{
			InitShiLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxShiLevel
	{
		get
		{
			return MaxShiLevel_;
		}
		set
		{
			MaxShiLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MoveLengthToGetShiInRider
	{
		get
		{
			return MoveLengthToGetShiInRider_;
		}
		set
		{
			MoveLengthToGetShiInRider_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RemoveShiInRiderWhenAttacked
	{
		get
		{
			return RemoveShiInRiderWhenAttacked_;
		}
		set
		{
			RemoveShiInRiderWhenAttacked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MoveLengthToGetShiInNoRider
	{
		get
		{
			return MoveLengthToGetShiInNoRider_;
		}
		set
		{
			MoveLengthToGetShiInNoRider_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GetOnRiderAttachBufList => GetOnRiderAttachBufList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GetOffRiderAttachBufList => GetOffRiderAttachBufList_;

	public static ConfigDataBattleActorRiderInfo GetCharacterBattleActorRiderInfo(int _1)
	{
		ConfigDataCharacterRiderInfo configDataCharacterRiderInfo = ConfigDataLoader.Instance.GetConfigDataCharacterRiderInfo(_1);
		if (configDataCharacterRiderInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataBattleActorRiderInfo(configDataCharacterRiderInfo.RiderId);
	}

	public static int GetCharacterMaxShiLevel(int _1)
	{
		return GetCharacterBattleActorRiderInfo(_1)?.MaxShiLevel ?? 1;
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorRiderInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorRiderInfo(ConfigDataBattleActorRiderInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RiderBufId_ = _1.RiderBufId_;
		ShiBufId_ = _1.ShiBufId_;
		InitShiLevel_ = _1.InitShiLevel_;
		MaxShiLevel_ = _1.MaxShiLevel_;
		MoveLengthToGetShiInRider_ = _1.MoveLengthToGetShiInRider_;
		RemoveShiInRiderWhenAttacked_ = _1.RemoveShiInRiderWhenAttacked_;
		MoveLengthToGetShiInNoRider_ = _1.MoveLengthToGetShiInNoRider_;
		GetOnRiderAttachBufList_ = _1.GetOnRiderAttachBufList_.Clone();
		GetOffRiderAttachBufList_ = _1.GetOffRiderAttachBufList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleActorRiderInfo Clone()
	{
		return new ConfigDataBattleActorRiderInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleActorRiderInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleActorRiderInfo _1)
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
		if (RiderBufId != _1.RiderBufId)
		{
			return false;
		}
		if (ShiBufId != _1.ShiBufId)
		{
			return false;
		}
		if (InitShiLevel != _1.InitShiLevel)
		{
			return false;
		}
		if (MaxShiLevel != _1.MaxShiLevel)
		{
			return false;
		}
		if (MoveLengthToGetShiInRider != _1.MoveLengthToGetShiInRider)
		{
			return false;
		}
		if (RemoveShiInRiderWhenAttacked != _1.RemoveShiInRiderWhenAttacked)
		{
			return false;
		}
		if (MoveLengthToGetShiInNoRider != _1.MoveLengthToGetShiInNoRider)
		{
			return false;
		}
		if (!GetOnRiderAttachBufList_.Equals(_1.GetOnRiderAttachBufList_))
		{
			return false;
		}
		if (!GetOffRiderAttachBufList_.Equals(_1.GetOffRiderAttachBufList_))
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
		if (RiderBufId != 0)
		{
			num ^= RiderBufId.GetHashCode();
		}
		if (ShiBufId != 0)
		{
			num ^= ShiBufId.GetHashCode();
		}
		if (InitShiLevel != 0)
		{
			num ^= InitShiLevel.GetHashCode();
		}
		if (MaxShiLevel != 0)
		{
			num ^= MaxShiLevel.GetHashCode();
		}
		if (MoveLengthToGetShiInRider != 0)
		{
			num ^= MoveLengthToGetShiInRider.GetHashCode();
		}
		if (RemoveShiInRiderWhenAttacked != 0)
		{
			num ^= RemoveShiInRiderWhenAttacked.GetHashCode();
		}
		if (MoveLengthToGetShiInNoRider != 0)
		{
			num ^= MoveLengthToGetShiInNoRider.GetHashCode();
		}
		num ^= GetOnRiderAttachBufList_.GetHashCode();
		num ^= GetOffRiderAttachBufList_.GetHashCode();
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
		if (RiderBufId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RiderBufId);
		}
		if (ShiBufId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ShiBufId);
		}
		if (InitShiLevel != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(InitShiLevel);
		}
		if (MaxShiLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(MaxShiLevel);
		}
		if (MoveLengthToGetShiInRider != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(MoveLengthToGetShiInRider);
		}
		if (RemoveShiInRiderWhenAttacked != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(RemoveShiInRiderWhenAttacked);
		}
		if (MoveLengthToGetShiInNoRider != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(MoveLengthToGetShiInNoRider);
		}
		GetOnRiderAttachBufList_.WriteTo(_1, _repeated_GetOnRiderAttachBufList_codec);
		GetOffRiderAttachBufList_.WriteTo(_1, _repeated_GetOffRiderAttachBufList_codec);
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
		if (RiderBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiderBufId);
		}
		if (ShiBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShiBufId);
		}
		if (InitShiLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InitShiLevel);
		}
		if (MaxShiLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxShiLevel);
		}
		if (MoveLengthToGetShiInRider != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveLengthToGetShiInRider);
		}
		if (RemoveShiInRiderWhenAttacked != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemoveShiInRiderWhenAttacked);
		}
		if (MoveLengthToGetShiInNoRider != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveLengthToGetShiInNoRider);
		}
		num += GetOnRiderAttachBufList_.CalculateSize(_repeated_GetOnRiderAttachBufList_codec);
		num += GetOffRiderAttachBufList_.CalculateSize(_repeated_GetOffRiderAttachBufList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleActorRiderInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.RiderBufId != 0)
		{
			RiderBufId = _1.RiderBufId;
		}
		if (_1.ShiBufId != 0)
		{
			ShiBufId = _1.ShiBufId;
		}
		if (_1.InitShiLevel != 0)
		{
			InitShiLevel = _1.InitShiLevel;
		}
		if (_1.MaxShiLevel != 0)
		{
			MaxShiLevel = _1.MaxShiLevel;
		}
		if (_1.MoveLengthToGetShiInRider != 0)
		{
			MoveLengthToGetShiInRider = _1.MoveLengthToGetShiInRider;
		}
		if (_1.RemoveShiInRiderWhenAttacked != 0)
		{
			RemoveShiInRiderWhenAttacked = _1.RemoveShiInRiderWhenAttacked;
		}
		if (_1.MoveLengthToGetShiInNoRider != 0)
		{
			MoveLengthToGetShiInNoRider = _1.MoveLengthToGetShiInNoRider;
		}
		if (GetOnRiderAttachBufList_ == CommonFields.DefaultInts)
		{
			GetOnRiderAttachBufList_ = CommonFields.TempInts;
			GetOnRiderAttachBufList_.Add(_1.GetOnRiderAttachBufList_);
			if (GetOnRiderAttachBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GetOnRiderAttachBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GetOnRiderAttachBufList_.Add(_1.GetOnRiderAttachBufList_);
		}
		if (GetOffRiderAttachBufList_ == CommonFields.DefaultInts)
		{
			GetOffRiderAttachBufList_ = CommonFields.TempInts;
			GetOffRiderAttachBufList_.Add(_1.GetOffRiderAttachBufList_);
			if (GetOffRiderAttachBufList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GetOffRiderAttachBufList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GetOffRiderAttachBufList_.Add(_1.GetOffRiderAttachBufList_);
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
				RiderBufId = _1.ReadInt32();
				break;
			case 32u:
				ShiBufId = _1.ReadInt32();
				break;
			case 40u:
				InitShiLevel = _1.ReadInt32();
				break;
			case 48u:
				MaxShiLevel = _1.ReadInt32();
				break;
			case 56u:
				MoveLengthToGetShiInRider = _1.ReadInt32();
				break;
			case 64u:
				RemoveShiInRiderWhenAttacked = _1.ReadInt32();
				break;
			case 72u:
				MoveLengthToGetShiInNoRider = _1.ReadInt32();
				break;
			case 80u:
			case 82u:
				if (GetOnRiderAttachBufList_ == CommonFields.DefaultInts)
				{
					GetOnRiderAttachBufList_ = CommonFields.TempInts;
					GetOnRiderAttachBufList_.AddEntriesFrom(_1, _repeated_GetOnRiderAttachBufList_codec);
					if (GetOnRiderAttachBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GetOnRiderAttachBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GetOnRiderAttachBufList_.AddEntriesFrom(_1, _repeated_GetOnRiderAttachBufList_codec);
				}
				break;
			case 88u:
			case 90u:
				if (GetOffRiderAttachBufList_ == CommonFields.DefaultInts)
				{
					GetOffRiderAttachBufList_ = CommonFields.TempInts;
					GetOffRiderAttachBufList_.AddEntriesFrom(_1, _repeated_GetOffRiderAttachBufList_codec);
					if (GetOffRiderAttachBufList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GetOffRiderAttachBufList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GetOffRiderAttachBufList_.AddEntriesFrom(_1, _repeated_GetOffRiderAttachBufList_codec);
				}
				break;
			}
		}
	}
}
