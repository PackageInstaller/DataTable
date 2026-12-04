using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class RankData : IMessage<RankData>, IMessage, IEquatable<RankData>, IDeepCloneable<RankData>
{
	private static readonly MessageParser<RankData> _parser = new MessageParser<RankData>(() => new RankData());

	private UnknownFieldSet _unknownFields;

	public const int RankTypeFieldNumber = 1;

	private int rankType_;

	public const int DataIdFieldNumber = 2;

	private long dataId_;

	public const int ScoreFieldNumber = 3;

	private long score_;

	public const int DataEntityFieldNumber = 4;

	private RankDataEntity dataEntity_;

	public const int RankIndexFieldNumber = 5;

	private int rankIndex_;

	public const int IsRobotFieldNumber = 11;

	private bool isRobot_;

	[DebuggerNonUserCode]
	public static MessageParser<RankData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long DataId
	{
		get
		{
			return dataId_;
		}
		set
		{
			dataId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankDataEntity DataEntity
	{
		get
		{
			return dataEntity_;
		}
		set
		{
			dataEntity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RankIndex
	{
		get
		{
			return rankIndex_;
		}
		set
		{
			rankIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRobot
	{
		get
		{
			return isRobot_;
		}
		set
		{
			isRobot_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankData()
	{
	}

	[DebuggerNonUserCode]
	public RankData(RankData other)
		: this()
	{
		rankType_ = other.rankType_;
		dataId_ = other.dataId_;
		score_ = other.score_;
		dataEntity_ = ((other.dataEntity_ != null) ? other.dataEntity_.Clone() : null);
		rankIndex_ = other.rankIndex_;
		isRobot_ = other.isRobot_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankData Clone()
	{
		return new RankData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as RankData);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankData other)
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
		if (DataId != other.DataId)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (!object.Equals(DataEntity, other.DataEntity))
		{
			return false;
		}
		if (RankIndex != other.RankIndex)
		{
			return false;
		}
		if (IsRobot != other.IsRobot)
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
		if (DataId != 0L)
		{
			num ^= DataId.GetHashCode();
		}
		if (Score != 0L)
		{
			num ^= Score.GetHashCode();
		}
		if (dataEntity_ != null)
		{
			num ^= DataEntity.GetHashCode();
		}
		if (RankIndex != 0)
		{
			num ^= RankIndex.GetHashCode();
		}
		if (IsRobot)
		{
			num ^= IsRobot.GetHashCode();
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
		if (DataId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(DataId);
		}
		if (Score != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(Score);
		}
		if (dataEntity_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(DataEntity);
		}
		if (RankIndex != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(RankIndex);
		}
		if (IsRobot)
		{
			output.WriteRawTag(88);
			output.WriteBool(IsRobot);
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
		if (DataId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DataId);
		}
		if (Score != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Score);
		}
		if (dataEntity_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DataEntity);
		}
		if (RankIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankIndex);
		}
		if (IsRobot)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.RankType != 0)
		{
			RankType = other.RankType;
		}
		if (other.DataId != 0L)
		{
			DataId = other.DataId;
		}
		if (other.Score != 0L)
		{
			Score = other.Score;
		}
		if (other.dataEntity_ != null)
		{
			if (dataEntity_ == null)
			{
				DataEntity = new RankDataEntity();
			}
			DataEntity.MergeFrom(other.DataEntity);
		}
		if (other.RankIndex != 0)
		{
			RankIndex = other.RankIndex;
		}
		if (other.IsRobot)
		{
			IsRobot = other.IsRobot;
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
				DataId = input.ReadInt64();
				break;
			case 24u:
				Score = input.ReadInt64();
				break;
			case 34u:
				if (dataEntity_ == null)
				{
					DataEntity = new RankDataEntity();
				}
				input.ReadMessage(DataEntity);
				break;
			case 40u:
				RankIndex = input.ReadInt32();
				break;
			case 88u:
				IsRobot = input.ReadBool();
				break;
			}
		}
	}
}
