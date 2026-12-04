using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_BattleBanPickRoom : IMessage<SC_BattleBanPickRoom>, IMessage, IEquatable<SC_BattleBanPickRoom>, IDeepCloneable<SC_BattleBanPickRoom>
{
	private static readonly MessageParser<SC_BattleBanPickRoom> _parser = new MessageParser<SC_BattleBanPickRoom>(() => new SC_BattleBanPickRoom());

	private UnknownFieldSet _unknownFields;

	public const int BpBattleInfoFieldNumber = 1;

	private static readonly FieldCodec<UserBpBattleShowInfo> _repeated_bpBattleInfo_codec = FieldCodec.ForMessage(10u, UserBpBattleShowInfo.Parser);

	private readonly RepeatedField<UserBpBattleShowInfo> bpBattleInfo_ = new RepeatedField<UserBpBattleShowInfo>();

	public const int BanPickEndTimeFieldNumber = 2;

	private long banPickEndTime_;

	public const int MapIdFieldNumber = 3;

	private int mapId_;

	public const int BanPickIdFieldNumber = 4;

	private int banPickId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_BattleBanPickRoom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleBanPickReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserBpBattleShowInfo> BpBattleInfo => bpBattleInfo_;

	[DebuggerNonUserCode]
	public long BanPickEndTime
	{
		get
		{
			return banPickEndTime_;
		}
		set
		{
			banPickEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MapId
	{
		get
		{
			return mapId_;
		}
		set
		{
			mapId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BanPickId
	{
		get
		{
			return banPickId_;
		}
		set
		{
			banPickId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_BattleBanPickRoom()
	{
	}

	[DebuggerNonUserCode]
	public SC_BattleBanPickRoom(SC_BattleBanPickRoom other)
		: this()
	{
		bpBattleInfo_ = other.bpBattleInfo_.Clone();
		banPickEndTime_ = other.banPickEndTime_;
		mapId_ = other.mapId_;
		banPickId_ = other.banPickId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_BattleBanPickRoom Clone()
	{
		return new SC_BattleBanPickRoom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_BattleBanPickRoom);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_BattleBanPickRoom other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!bpBattleInfo_.Equals(other.bpBattleInfo_))
		{
			return false;
		}
		if (BanPickEndTime != other.BanPickEndTime)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (BanPickId != other.BanPickId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= bpBattleInfo_.GetHashCode();
		if (BanPickEndTime != 0L)
		{
			num ^= BanPickEndTime.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (BanPickId != 0)
		{
			num ^= BanPickId.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		bpBattleInfo_.WriteTo(output, _repeated_bpBattleInfo_codec);
		if (BanPickEndTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(BanPickEndTime);
		}
		if (MapId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(MapId);
		}
		if (BanPickId != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(BanPickId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += bpBattleInfo_.CalculateSize(_repeated_bpBattleInfo_codec);
		if (BanPickEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BanPickEndTime);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (BanPickId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BanPickId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_BattleBanPickRoom other)
	{
		if (other != null)
		{
			bpBattleInfo_.Add(other.bpBattleInfo_);
			if (other.BanPickEndTime != 0L)
			{
				BanPickEndTime = other.BanPickEndTime;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.BanPickId != 0)
			{
				BanPickId = other.BanPickId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				bpBattleInfo_.AddEntriesFrom(input, _repeated_bpBattleInfo_codec);
				break;
			case 16u:
				BanPickEndTime = input.ReadInt64();
				break;
			case 24u:
				MapId = input.ReadInt32();
				break;
			case 32u:
				BanPickId = input.ReadInt32();
				break;
			}
		}
	}
}
