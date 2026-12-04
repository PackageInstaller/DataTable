using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GetHistoryRank : IMessage<CS_GetHistoryRank>, IMessage, IEquatable<CS_GetHistoryRank>, IDeepCloneable<CS_GetHistoryRank>
{
	private static readonly MessageParser<CS_GetHistoryRank> _parser = new MessageParser<CS_GetHistoryRank>(() => new CS_GetHistoryRank());

	private UnknownFieldSet _unknownFields;

	public const int RankTypeFieldNumber = 1;

	private int rankType_;

	public const int StartFieldNumber = 2;

	private int start_;

	public const int EndFieldNumber = 3;

	private int end_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_GetHistoryRank> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(2);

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
	public CS_GetHistoryRank()
	{
	}

	[DebuggerNonUserCode]
	public CS_GetHistoryRank(CS_GetHistoryRank other)
		: this()
	{
		rankType_ = other.rankType_;
		start_ = other.start_;
		end_ = other.end_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GetHistoryRank Clone()
	{
		return new CS_GetHistoryRank(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GetHistoryRank);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GetHistoryRank other)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GetHistoryRank other)
	{
		if (other != null)
		{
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
				RankType = input.ReadInt32();
				break;
			case 16u:
				Start = input.ReadInt32();
				break;
			case 24u:
				End = input.ReadInt32();
				break;
			}
		}
	}
}
