using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserBattleInfo : IMessage<UserBattleInfo>, IMessage, IEquatable<UserBattleInfo>, IDeepCloneable<UserBattleInfo>
{
	private static readonly MessageParser<UserBattleInfo> _parser = new MessageParser<UserBattleInfo>(() => new UserBattleInfo());

	private UnknownFieldSet _unknownFields;

	public const int TroopFieldNumber = 1;

	private UserTroop troop_;

	public const int UserParamInDsFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_userParamInDs_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> userParamInDs_ = new MapField<int, long>();

	public const int DsVersionFieldNumber = 4;

	private int dsVersion_;

	public const int CountryFieldNumber = 5;

	private string country_ = "";

	public const int DanFieldNumber = 6;

	private int dan_;

	public const int AnimIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_animIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> animIds_ = new RepeatedField<int>();

	public const int UserPowerLevelFieldNumber = 8;

	private int userPowerLevel_;

	public const int WaitingDownloadMapFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_waitingDownloadMap_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> waitingDownloadMap_ = new RepeatedField<int>();

	public const int DanProtectWayFieldNumber = 10;

	private int danProtectWay_;

	public const int OpenBattleFunctionFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_openBattleFunction_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> openBattleFunction_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserBattleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserTroop Troop
	{
		get
		{
			return troop_;
		}
		set
		{
			troop_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> UserParamInDs => userParamInDs_;

	[DebuggerNonUserCode]
	public int DsVersion
	{
		get
		{
			return dsVersion_;
		}
		set
		{
			dsVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Country
	{
		get
		{
			return country_;
		}
		set
		{
			country_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Dan
	{
		get
		{
			return dan_;
		}
		set
		{
			dan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AnimIds => animIds_;

	[DebuggerNonUserCode]
	public int UserPowerLevel
	{
		get
		{
			return userPowerLevel_;
		}
		set
		{
			userPowerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> WaitingDownloadMap => waitingDownloadMap_;

	[DebuggerNonUserCode]
	public int DanProtectWay
	{
		get
		{
			return danProtectWay_;
		}
		set
		{
			danProtectWay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> OpenBattleFunction => openBattleFunction_;

	[DebuggerNonUserCode]
	public UserBattleInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserBattleInfo(UserBattleInfo other)
		: this()
	{
		troop_ = ((other.troop_ != null) ? other.troop_.Clone() : null);
		userParamInDs_ = other.userParamInDs_.Clone();
		dsVersion_ = other.dsVersion_;
		country_ = other.country_;
		dan_ = other.dan_;
		animIds_ = other.animIds_.Clone();
		userPowerLevel_ = other.userPowerLevel_;
		waitingDownloadMap_ = other.waitingDownloadMap_.Clone();
		danProtectWay_ = other.danProtectWay_;
		openBattleFunction_ = other.openBattleFunction_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserBattleInfo Clone()
	{
		return new UserBattleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserBattleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserBattleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Troop, other.Troop))
		{
			return false;
		}
		if (!UserParamInDs.Equals(other.UserParamInDs))
		{
			return false;
		}
		if (DsVersion != other.DsVersion)
		{
			return false;
		}
		if (Country != other.Country)
		{
			return false;
		}
		if (Dan != other.Dan)
		{
			return false;
		}
		if (!animIds_.Equals(other.animIds_))
		{
			return false;
		}
		if (UserPowerLevel != other.UserPowerLevel)
		{
			return false;
		}
		if (!waitingDownloadMap_.Equals(other.waitingDownloadMap_))
		{
			return false;
		}
		if (DanProtectWay != other.DanProtectWay)
		{
			return false;
		}
		if (!openBattleFunction_.Equals(other.openBattleFunction_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (troop_ != null)
		{
			num ^= Troop.GetHashCode();
		}
		num ^= UserParamInDs.GetHashCode();
		if (DsVersion != 0)
		{
			num ^= DsVersion.GetHashCode();
		}
		if (Country.Length != 0)
		{
			num ^= Country.GetHashCode();
		}
		if (Dan != 0)
		{
			num ^= Dan.GetHashCode();
		}
		num ^= animIds_.GetHashCode();
		if (UserPowerLevel != 0)
		{
			num ^= UserPowerLevel.GetHashCode();
		}
		num ^= waitingDownloadMap_.GetHashCode();
		if (DanProtectWay != 0)
		{
			num ^= DanProtectWay.GetHashCode();
		}
		num ^= openBattleFunction_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (troop_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Troop);
		}
		userParamInDs_.WriteTo(output, _map_userParamInDs_codec);
		if (DsVersion != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(DsVersion);
		}
		if (Country.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(Country);
		}
		if (Dan != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(Dan);
		}
		animIds_.WriteTo(output, _repeated_animIds_codec);
		if (UserPowerLevel != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(UserPowerLevel);
		}
		waitingDownloadMap_.WriteTo(output, _repeated_waitingDownloadMap_codec);
		if (DanProtectWay != 0)
		{
			output.WriteRawTag(80);
			output.WriteInt32(DanProtectWay);
		}
		openBattleFunction_.WriteTo(output, _repeated_openBattleFunction_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (troop_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Troop);
		}
		num += userParamInDs_.CalculateSize(_map_userParamInDs_codec);
		if (DsVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DsVersion);
		}
		if (Country.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Country);
		}
		if (Dan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Dan);
		}
		num += animIds_.CalculateSize(_repeated_animIds_codec);
		if (UserPowerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UserPowerLevel);
		}
		num += waitingDownloadMap_.CalculateSize(_repeated_waitingDownloadMap_codec);
		if (DanProtectWay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DanProtectWay);
		}
		num += openBattleFunction_.CalculateSize(_repeated_openBattleFunction_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserBattleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.troop_ != null)
		{
			if (troop_ == null)
			{
				Troop = new UserTroop();
			}
			Troop.MergeFrom(other.Troop);
		}
		userParamInDs_.Add(other.userParamInDs_);
		if (other.DsVersion != 0)
		{
			DsVersion = other.DsVersion;
		}
		if (other.Country.Length != 0)
		{
			Country = other.Country;
		}
		if (other.Dan != 0)
		{
			Dan = other.Dan;
		}
		animIds_.Add(other.animIds_);
		if (other.UserPowerLevel != 0)
		{
			UserPowerLevel = other.UserPowerLevel;
		}
		waitingDownloadMap_.Add(other.waitingDownloadMap_);
		if (other.DanProtectWay != 0)
		{
			DanProtectWay = other.DanProtectWay;
		}
		openBattleFunction_.Add(other.openBattleFunction_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				if (troop_ == null)
				{
					Troop = new UserTroop();
				}
				input.ReadMessage(Troop);
				break;
			case 18u:
				userParamInDs_.AddEntriesFrom(input, _map_userParamInDs_codec);
				break;
			case 32u:
				DsVersion = input.ReadInt32();
				break;
			case 42u:
				Country = input.ReadString();
				break;
			case 48u:
				Dan = input.ReadInt32();
				break;
			case 56u:
			case 58u:
				animIds_.AddEntriesFrom(input, _repeated_animIds_codec);
				break;
			case 64u:
				UserPowerLevel = input.ReadInt32();
				break;
			case 72u:
			case 74u:
				waitingDownloadMap_.AddEntriesFrom(input, _repeated_waitingDownloadMap_codec);
				break;
			case 80u:
				DanProtectWay = input.ReadInt32();
				break;
			case 88u:
			case 90u:
				openBattleFunction_.AddEntriesFrom(input, _repeated_openBattleFunction_codec);
				break;
			}
		}
	}
}
