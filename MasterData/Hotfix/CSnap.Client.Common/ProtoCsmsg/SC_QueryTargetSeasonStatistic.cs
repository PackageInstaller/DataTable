using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_QueryTargetSeasonStatistic : IMessage<SC_QueryTargetSeasonStatistic>, IMessage, IEquatable<SC_QueryTargetSeasonStatistic>, IDeepCloneable<SC_QueryTargetSeasonStatistic>
{
	private static readonly MessageParser<SC_QueryTargetSeasonStatistic> _parser = new MessageParser<SC_QueryTargetSeasonStatistic>(() => new SC_QueryTargetSeasonStatistic());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int SeasonIdFieldNumber = 2;

	private int seasonId_;

	public const int LobbyModeIdFieldNumber = 3;

	private int lobbyModeId_;

	public const int SeasonStatisticsFieldNumber = 4;

	private SeasonStatisticsInfo seasonStatistics_;

	public const int SeasonRoleStatisticsFieldNumber = 5;

	private static readonly FieldCodec<SeasonStatisticsInfo> _repeated_seasonRoleStatistics_codec = FieldCodec.ForMessage(42u, SeasonStatisticsInfo.Parser);

	private readonly RepeatedField<SeasonStatisticsInfo> seasonRoleStatistics_ = new RepeatedField<SeasonStatisticsInfo>();

	public const int ErrorCodeFieldNumber = 6;

	private int errorCode_;

	public const int SeasonRolesStatisticsFieldNumber = 7;

	private static readonly MapField<int, SeasonStatisticsInfo>.Codec _map_seasonRolesStatistics_codec = new MapField<int, SeasonStatisticsInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, SeasonStatisticsInfo.Parser), 58u);

	private readonly MapField<int, SeasonStatisticsInfo> seasonRolesStatistics_ = new MapField<int, SeasonStatisticsInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_QueryTargetSeasonStatistic> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint UserId
	{
		get
		{
			return userId_;
		}
		set
		{
			userId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SeasonStatisticsInfo SeasonStatistics
	{
		get
		{
			return seasonStatistics_;
		}
		set
		{
			seasonStatistics_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SeasonStatisticsInfo> SeasonRoleStatistics => seasonRoleStatistics_;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, SeasonStatisticsInfo> SeasonRolesStatistics => seasonRolesStatistics_;

	[DebuggerNonUserCode]
	public SC_QueryTargetSeasonStatistic()
	{
	}

	[DebuggerNonUserCode]
	public SC_QueryTargetSeasonStatistic(SC_QueryTargetSeasonStatistic other)
		: this()
	{
		userId_ = other.userId_;
		seasonId_ = other.seasonId_;
		lobbyModeId_ = other.lobbyModeId_;
		seasonStatistics_ = ((other.seasonStatistics_ != null) ? other.seasonStatistics_.Clone() : null);
		seasonRoleStatistics_ = other.seasonRoleStatistics_.Clone();
		errorCode_ = other.errorCode_;
		seasonRolesStatistics_ = other.seasonRolesStatistics_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_QueryTargetSeasonStatistic Clone()
	{
		return new SC_QueryTargetSeasonStatistic(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_QueryTargetSeasonStatistic);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_QueryTargetSeasonStatistic other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UserId != other.UserId)
		{
			return false;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (!object.Equals(SeasonStatistics, other.SeasonStatistics))
		{
			return false;
		}
		if (!seasonRoleStatistics_.Equals(other.seasonRoleStatistics_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!SeasonRolesStatistics.Equals(other.SeasonRolesStatistics))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UserId != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (seasonStatistics_ != null)
		{
			num ^= SeasonStatistics.GetHashCode();
		}
		num ^= seasonRoleStatistics_.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= SeasonRolesStatistics.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (SeasonId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SeasonId);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(LobbyModeId);
		}
		if (seasonStatistics_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(SeasonStatistics);
		}
		seasonRoleStatistics_.WriteTo(output, _repeated_seasonRoleStatistics_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(ErrorCode);
		}
		seasonRolesStatistics_.WriteTo(output, _map_seasonRolesStatistics_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (seasonStatistics_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SeasonStatistics);
		}
		num += seasonRoleStatistics_.CalculateSize(_repeated_seasonRoleStatistics_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		num += seasonRolesStatistics_.CalculateSize(_map_seasonRolesStatistics_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_QueryTargetSeasonStatistic other)
	{
		if (other == null)
		{
			return;
		}
		if (other.UserId != 0)
		{
			UserId = other.UserId;
		}
		if (other.SeasonId != 0)
		{
			SeasonId = other.SeasonId;
		}
		if (other.LobbyModeId != 0)
		{
			LobbyModeId = other.LobbyModeId;
		}
		if (other.seasonStatistics_ != null)
		{
			if (seasonStatistics_ == null)
			{
				SeasonStatistics = new SeasonStatisticsInfo();
			}
			SeasonStatistics.MergeFrom(other.SeasonStatistics);
		}
		seasonRoleStatistics_.Add(other.seasonRoleStatistics_);
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
		}
		seasonRolesStatistics_.Add(other.seasonRolesStatistics_);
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
			case 8u:
				UserId = input.ReadUInt32();
				break;
			case 16u:
				SeasonId = input.ReadInt32();
				break;
			case 24u:
				LobbyModeId = input.ReadInt32();
				break;
			case 34u:
				if (seasonStatistics_ == null)
				{
					SeasonStatistics = new SeasonStatisticsInfo();
				}
				input.ReadMessage(SeasonStatistics);
				break;
			case 42u:
				seasonRoleStatistics_.AddEntriesFrom(input, _repeated_seasonRoleStatistics_codec);
				break;
			case 48u:
				ErrorCode = input.ReadInt32();
				break;
			case 58u:
				seasonRolesStatistics_.AddEntriesFrom(input, _map_seasonRolesStatistics_codec);
				break;
			}
		}
	}
}
