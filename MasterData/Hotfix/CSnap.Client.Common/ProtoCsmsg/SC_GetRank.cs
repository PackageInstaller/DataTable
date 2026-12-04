using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_GetRank : IMessage<SC_GetRank>, IMessage, IEquatable<SC_GetRank>, IDeepCloneable<SC_GetRank>
{
	private static readonly MessageParser<SC_GetRank> _parser = new MessageParser<SC_GetRank>(() => new SC_GetRank());

	private UnknownFieldSet _unknownFields;

	public const int RankTypeFieldNumber = 1;

	private int rankType_;

	public const int StartFieldNumber = 2;

	private int start_;

	public const int EndFieldNumber = 3;

	private int end_;

	public const int RankDataFieldNumber = 4;

	private static readonly FieldCodec<RankData> _repeated_rankData_codec = FieldCodec.ForMessage(34u, ProtoObject.RankData.Parser);

	private readonly RepeatedField<RankData> rankData_ = new RepeatedField<RankData>();

	public const int SelfRankDataFieldNumber = 5;

	private RankData selfRankData_;

	public const int TotalCountFieldNumber = 6;

	private int totalCount_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetRank> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RankType
	{
		get
		{
			return rankType_;
		}
		set
		{
			rankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Start
	{
		get
		{
			return start_;
		}
		set
		{
			start_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int End
	{
		get
		{
			return end_;
		}
		set
		{
			end_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<RankData> RankData => rankData_;

	[DebuggerNonUserCode]
	public RankData SelfRankData
	{
		get
		{
			return selfRankData_;
		}
		set
		{
			selfRankData_ = value;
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
	public SC_GetRank()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetRank(SC_GetRank other)
		: this()
	{
		rankType_ = other.rankType_;
		start_ = other.start_;
		end_ = other.end_;
		rankData_ = other.rankData_.Clone();
		selfRankData_ = ((other.selfRankData_ != null) ? other.selfRankData_.Clone() : null);
		totalCount_ = other.totalCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetRank Clone()
	{
		return new SC_GetRank(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetRank);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetRank other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RankType != other.RankType)
		{
			return false;
		}
		if (Start != other.Start)
		{
			return false;
		}
		if (End != other.End)
		{
			return false;
		}
		if (!rankData_.Equals(other.rankData_))
		{
			return false;
		}
		if (!object.Equals(SelfRankData, other.SelfRankData))
		{
			return false;
		}
		if (TotalCount != other.TotalCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RankType != 0)
		{
			num ^= RankType.GetHashCode();
		}
		if (Start != 0)
		{
			num ^= Start.GetHashCode();
		}
		if (End != 0)
		{
			num ^= End.GetHashCode();
		}
		num ^= rankData_.GetHashCode();
		if (selfRankData_ != null)
		{
			num ^= SelfRankData.GetHashCode();
		}
		if (TotalCount != 0)
		{
			num ^= TotalCount.GetHashCode();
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
		if (RankType != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(RankType);
		}
		if (Start != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Start);
		}
		if (End != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(End);
		}
		rankData_.WriteTo(output, _repeated_rankData_codec);
		if (selfRankData_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(SelfRankData);
		}
		if (TotalCount != 0)
		{
			output.WriteRawTag(48);
			output.WriteInt32(TotalCount);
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
		if (RankType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankType);
		}
		if (Start != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Start);
		}
		if (End != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(End);
		}
		num += rankData_.CalculateSize(_repeated_rankData_codec);
		if (selfRankData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SelfRankData);
		}
		if (TotalCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetRank other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RankType != 0)
		{
			RankType = other.RankType;
		}
		if (other.Start != 0)
		{
			Start = other.Start;
		}
		if (other.End != 0)
		{
			End = other.End;
		}
		rankData_.Add(other.rankData_);
		if (other.selfRankData_ != null)
		{
			if (selfRankData_ == null)
			{
				SelfRankData = new RankData();
			}
			SelfRankData.MergeFrom(other.SelfRankData);
		}
		if (other.TotalCount != 0)
		{
			TotalCount = other.TotalCount;
		}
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
				RankType = input.ReadInt32();
				break;
			case 16u:
				Start = input.ReadInt32();
				break;
			case 24u:
				End = input.ReadInt32();
				break;
			case 34u:
				rankData_.AddEntriesFrom(input, _repeated_rankData_codec);
				break;
			case 42u:
				if (selfRankData_ == null)
				{
					SelfRankData = new RankData();
				}
				input.ReadMessage(SelfRankData);
				break;
			case 48u:
				TotalCount = input.ReadInt32();
				break;
			}
		}
	}
}
