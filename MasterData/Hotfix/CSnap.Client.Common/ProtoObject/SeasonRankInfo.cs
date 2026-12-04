using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SeasonRankInfo : IMessage<SeasonRankInfo>, IMessage, IEquatable<SeasonRankInfo>, IDeepCloneable<SeasonRankInfo>
{
	private static readonly MessageParser<SeasonRankInfo> _parser = new MessageParser<SeasonRankInfo>(() => new SeasonRankInfo());

	private UnknownFieldSet _unknownFields;

	public const int SettlementGuidFieldNumber = 1;

	private ulong settlementGuid_;

	public const int OrgScoreFieldNumber = 2;

	private long orgScore_;

	public const int CurScoreFieldNumber = 3;

	private long curScore_;

	public const int OrgDanFieldNumber = 4;

	private int orgDan_;

	public const int CurDanFieldNumber = 5;

	private int curDan_;

	public const int MapIdFieldNumber = 6;

	private int mapId_;

	public const int MvpFieldNumber = 7;

	private bool mvp_;

	public const int ResultFieldNumber = 8;

	private int result_;

	[DebuggerNonUserCode]
	public static MessageParser<SeasonRankInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong SettlementGuid
	{
		get
		{
			return settlementGuid_;
		}
		set
		{
			settlementGuid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OrgScore
	{
		get
		{
			return orgScore_;
		}
		set
		{
			orgScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CurScore
	{
		get
		{
			return curScore_;
		}
		set
		{
			curScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OrgDan
	{
		get
		{
			return orgDan_;
		}
		set
		{
			orgDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurDan
	{
		get
		{
			return curDan_;
		}
		set
		{
			curDan_ = value;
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
	public bool Mvp
	{
		get
		{
			return mvp_;
		}
		set
		{
			mvp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SeasonRankInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonRankInfo(SeasonRankInfo other)
		: this()
	{
		settlementGuid_ = other.settlementGuid_;
		orgScore_ = other.orgScore_;
		curScore_ = other.curScore_;
		orgDan_ = other.orgDan_;
		curDan_ = other.curDan_;
		mapId_ = other.mapId_;
		mvp_ = other.mvp_;
		result_ = other.result_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonRankInfo Clone()
	{
		return new SeasonRankInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonRankInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonRankInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SettlementGuid != other.SettlementGuid)
		{
			return false;
		}
		if (OrgScore != other.OrgScore)
		{
			return false;
		}
		if (CurScore != other.CurScore)
		{
			return false;
		}
		if (OrgDan != other.OrgDan)
		{
			return false;
		}
		if (CurDan != other.CurDan)
		{
			return false;
		}
		if (MapId != other.MapId)
		{
			return false;
		}
		if (Mvp != other.Mvp)
		{
			return false;
		}
		if (Result != other.Result)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SettlementGuid != 0L)
		{
			num ^= SettlementGuid.GetHashCode();
		}
		if (OrgScore != 0L)
		{
			num ^= OrgScore.GetHashCode();
		}
		if (CurScore != 0L)
		{
			num ^= CurScore.GetHashCode();
		}
		if (OrgDan != 0)
		{
			num ^= OrgDan.GetHashCode();
		}
		if (CurDan != 0)
		{
			num ^= CurDan.GetHashCode();
		}
		if (MapId != 0)
		{
			num ^= MapId.GetHashCode();
		}
		if (Mvp)
		{
			num ^= Mvp.GetHashCode();
		}
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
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
		if (SettlementGuid != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(SettlementGuid);
		}
		if (OrgScore != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(OrgScore);
		}
		if (CurScore != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(CurScore);
		}
		if (OrgDan != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(OrgDan);
		}
		if (CurDan != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(CurDan);
		}
		if (MapId != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(MapId);
		}
		if (Mvp)
		{
			output.WriteRawTag(56);
			output.WriteBool(Mvp);
		}
		if (Result != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(Result);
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
		if (SettlementGuid != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(SettlementGuid);
		}
		if (OrgScore != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OrgScore);
		}
		if (CurScore != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurScore);
		}
		if (OrgDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrgDan);
		}
		if (CurDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDan);
		}
		if (MapId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapId);
		}
		if (Mvp)
		{
			num += 2;
		}
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonRankInfo other)
	{
		if (other != null)
		{
			if (other.SettlementGuid != 0L)
			{
				SettlementGuid = other.SettlementGuid;
			}
			if (other.OrgScore != 0L)
			{
				OrgScore = other.OrgScore;
			}
			if (other.CurScore != 0L)
			{
				CurScore = other.CurScore;
			}
			if (other.OrgDan != 0)
			{
				OrgDan = other.OrgDan;
			}
			if (other.CurDan != 0)
			{
				CurDan = other.CurDan;
			}
			if (other.MapId != 0)
			{
				MapId = other.MapId;
			}
			if (other.Mvp)
			{
				Mvp = other.Mvp;
			}
			if (other.Result != 0)
			{
				Result = other.Result;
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
			case 8u:
				SettlementGuid = input.ReadUInt64();
				break;
			case 16u:
				OrgScore = input.ReadInt64();
				break;
			case 24u:
				CurScore = input.ReadInt64();
				break;
			case 32u:
				OrgDan = input.ReadInt32();
				break;
			case 40u:
				CurDan = input.ReadInt32();
				break;
			case 48u:
				MapId = input.ReadInt32();
				break;
			case 56u:
				Mvp = input.ReadBool();
				break;
			case 64u:
				Result = input.ReadInt32();
				break;
			}
		}
	}
}
