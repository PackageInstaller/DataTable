using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_QueryPerformanceHistory : IMessage<SC_QueryPerformanceHistory>, IMessage, IEquatable<SC_QueryPerformanceHistory>, IDeepCloneable<SC_QueryPerformanceHistory>
{
	private static readonly MessageParser<SC_QueryPerformanceHistory> _parser = new MessageParser<SC_QueryPerformanceHistory>(() => new SC_QueryPerformanceHistory());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 1;

	private uint userId_;

	public const int ModeIdFieldNumber = 2;

	private int modeId_;

	public const int StartIndexFieldNumber = 3;

	private int startIndex_;

	public const int EndIndexFieldNumber = 4;

	private int endIndex_;

	public const int TotalCountFieldNumber = 5;

	private int totalCount_;

	public const int HistoryFieldNumber = 6;

	private static readonly FieldCodec<SettlementBaseShow> _repeated_history_codec = FieldCodec.ForMessage(50u, SettlementBaseShow.Parser);

	private readonly RepeatedField<SettlementBaseShow> history_ = new RepeatedField<SettlementBaseShow>();

	public const int ErrorCodeFieldNumber = 7;

	private int errorCode_;

	public const int GameModeLobbyGroupIdFieldNumber = 8;

	private int gameModeLobbyGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_QueryPerformanceHistory> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReflection.Descriptor.MessageTypes.get_Item(38);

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
	public int ModeId
	{
		get
		{
			return modeId_;
		}
		set
		{
			modeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndIndex
	{
		get
		{
			return endIndex_;
		}
		set
		{
			endIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalCount
	{
		get
		{
			return totalCount_;
		}
		set
		{
			totalCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SettlementBaseShow> History => history_;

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
	public int GameModeLobbyGroupId
	{
		get
		{
			return gameModeLobbyGroupId_;
		}
		set
		{
			gameModeLobbyGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_QueryPerformanceHistory()
	{
	}

	[DebuggerNonUserCode]
	public SC_QueryPerformanceHistory(SC_QueryPerformanceHistory other)
		: this()
	{
		userId_ = other.userId_;
		modeId_ = other.modeId_;
		startIndex_ = other.startIndex_;
		endIndex_ = other.endIndex_;
		totalCount_ = other.totalCount_;
		history_ = other.history_.Clone();
		errorCode_ = other.errorCode_;
		gameModeLobbyGroupId_ = other.gameModeLobbyGroupId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_QueryPerformanceHistory Clone()
	{
		return new SC_QueryPerformanceHistory(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_QueryPerformanceHistory);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_QueryPerformanceHistory other)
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
		if (ModeId != other.ModeId)
		{
			return false;
		}
		if (StartIndex != other.StartIndex)
		{
			return false;
		}
		if (EndIndex != other.EndIndex)
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		if (!history_.Equals(other.history_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (GameModeLobbyGroupId != other.GameModeLobbyGroupId)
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
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
		}
		if (EndIndex != 0)
		{
			num ^= EndIndex.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
		}
		num ^= history_.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (GameModeLobbyGroupId != 0)
		{
			num ^= GameModeLobbyGroupId.GetHashCode();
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
		if (UserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(UserId);
		}
		if (ModeId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ModeId);
		}
		if (StartIndex != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(StartIndex);
		}
		if (EndIndex != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(EndIndex);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(TotalCount);
		}
		history_.WriteTo(output, _repeated_history_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(56);
			output.WriteInt32(ErrorCode);
		}
		if (GameModeLobbyGroupId != 0)
		{
			output.WriteRawTag(64);
			output.WriteInt32(GameModeLobbyGroupId);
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
		if (UserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UserId);
		}
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (EndIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndIndex);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		num += history_.CalculateSize(_repeated_history_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (GameModeLobbyGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameModeLobbyGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_QueryPerformanceHistory other)
	{
		if (other != null)
		{
			if (other.UserId != 0)
			{
				UserId = other.UserId;
			}
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
			}
			if (other.EndIndex != 0)
			{
				EndIndex = other.EndIndex;
			}
			if (other.TotalCount != 0)
			{
				TotalCount = other.TotalCount;
			}
			history_.Add(other.history_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.GameModeLobbyGroupId != 0)
			{
				GameModeLobbyGroupId = other.GameModeLobbyGroupId;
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
				UserId = input.ReadUInt32();
				break;
			case 16u:
				ModeId = input.ReadInt32();
				break;
			case 24u:
				StartIndex = input.ReadInt32();
				break;
			case 32u:
				EndIndex = input.ReadInt32();
				break;
			case 40u:
				TotalCount = input.ReadInt32();
				break;
			case 50u:
				history_.AddEntriesFrom(input, _repeated_history_codec);
				break;
			case 56u:
				ErrorCode = input.ReadInt32();
				break;
			case 64u:
				GameModeLobbyGroupId = input.ReadInt32();
				break;
			}
		}
	}
}
