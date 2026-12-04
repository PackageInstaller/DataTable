using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserInfinitePoiInfo : IMessage<UserInfinitePoiInfo>, IMessage, IEquatable<UserInfinitePoiInfo>, IDeepCloneable<UserInfinitePoiInfo>
{
	private static readonly MessageParser<UserInfinitePoiInfo> _parser = new MessageParser<UserInfinitePoiInfo>(() => new UserInfinitePoiInfo());

	private UnknownFieldSet _unknownFields;

	public const int InfinitePoiInfoFieldNumber = 1;

	private static readonly FieldCodec<UserInfinitePoiStageInfo> _repeated_infinitePoiInfo_codec = FieldCodec.ForMessage(10u, UserInfinitePoiStageInfo.Parser);

	private readonly RepeatedField<UserInfinitePoiStageInfo> infinitePoiInfo_ = new RepeatedField<UserInfinitePoiStageInfo>();

	public const int DailyRewardCountFieldNumber = 2;

	private int dailyRewardCount_;

	public const int GainCBT1PassRewardTimeFieldNumber = 3;

	private long gainCBT1PassRewardTime_;

	public const int ExportExpFieldNumber = 4;

	private int exportExp_;

	public const int ExportLevelFieldNumber = 5;

	private int exportLevel_;

	public const int HasGainedLevelFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_hasGainedLevel_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> hasGainedLevel_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserInfinitePoiInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserInfinitePoiStageInfo> InfinitePoiInfo => infinitePoiInfo_;

	[DebuggerNonUserCode]
	public int DailyRewardCount
	{
		get
		{
			return dailyRewardCount_;
		}
		set
		{
			dailyRewardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GainCBT1PassRewardTime
	{
		get
		{
			return gainCBT1PassRewardTime_;
		}
		set
		{
			gainCBT1PassRewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExportExp
	{
		get
		{
			return exportExp_;
		}
		set
		{
			exportExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExportLevel
	{
		get
		{
			return exportLevel_;
		}
		set
		{
			exportLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> HasGainedLevel => hasGainedLevel_;

	[DebuggerNonUserCode]
	public UserInfinitePoiInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiInfo(UserInfinitePoiInfo other)
		: this()
	{
		infinitePoiInfo_ = other.infinitePoiInfo_.Clone();
		dailyRewardCount_ = other.dailyRewardCount_;
		gainCBT1PassRewardTime_ = other.gainCBT1PassRewardTime_;
		exportExp_ = other.exportExp_;
		exportLevel_ = other.exportLevel_;
		hasGainedLevel_ = other.hasGainedLevel_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserInfinitePoiInfo Clone()
	{
		return new UserInfinitePoiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserInfinitePoiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserInfinitePoiInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infinitePoiInfo_.Equals(other.infinitePoiInfo_))
		{
			return false;
		}
		if (DailyRewardCount != other.DailyRewardCount)
		{
			return false;
		}
		if (GainCBT1PassRewardTime != other.GainCBT1PassRewardTime)
		{
			return false;
		}
		if (ExportExp != other.ExportExp)
		{
			return false;
		}
		if (ExportLevel != other.ExportLevel)
		{
			return false;
		}
		if (!hasGainedLevel_.Equals(other.hasGainedLevel_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= infinitePoiInfo_.GetHashCode();
		if (DailyRewardCount != 0)
		{
			num ^= DailyRewardCount.GetHashCode();
		}
		if (GainCBT1PassRewardTime != 0L)
		{
			num ^= GainCBT1PassRewardTime.GetHashCode();
		}
		if (ExportExp != 0)
		{
			num ^= ExportExp.GetHashCode();
		}
		if (ExportLevel != 0)
		{
			num ^= ExportLevel.GetHashCode();
		}
		num ^= hasGainedLevel_.GetHashCode();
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
		infinitePoiInfo_.WriteTo(output, _repeated_infinitePoiInfo_codec);
		if (DailyRewardCount != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(DailyRewardCount);
		}
		if (GainCBT1PassRewardTime != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(GainCBT1PassRewardTime);
		}
		if (ExportExp != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ExportExp);
		}
		if (ExportLevel != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ExportLevel);
		}
		hasGainedLevel_.WriteTo(output, _repeated_hasGainedLevel_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += infinitePoiInfo_.CalculateSize(_repeated_infinitePoiInfo_codec);
		if (DailyRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRewardCount);
		}
		if (GainCBT1PassRewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GainCBT1PassRewardTime);
		}
		if (ExportExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExportExp);
		}
		if (ExportLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExportLevel);
		}
		num += hasGainedLevel_.CalculateSize(_repeated_hasGainedLevel_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserInfinitePoiInfo other)
	{
		if (other != null)
		{
			infinitePoiInfo_.Add(other.infinitePoiInfo_);
			if (other.DailyRewardCount != 0)
			{
				DailyRewardCount = other.DailyRewardCount;
			}
			if (other.GainCBT1PassRewardTime != 0L)
			{
				GainCBT1PassRewardTime = other.GainCBT1PassRewardTime;
			}
			if (other.ExportExp != 0)
			{
				ExportExp = other.ExportExp;
			}
			if (other.ExportLevel != 0)
			{
				ExportLevel = other.ExportLevel;
			}
			hasGainedLevel_.Add(other.hasGainedLevel_);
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
				infinitePoiInfo_.AddEntriesFrom(input, _repeated_infinitePoiInfo_codec);
				break;
			case 16u:
				DailyRewardCount = input.ReadInt32();
				break;
			case 24u:
				GainCBT1PassRewardTime = input.ReadInt64();
				break;
			case 32u:
				ExportExp = input.ReadInt32();
				break;
			case 40u:
				ExportLevel = input.ReadInt32();
				break;
			case 48u:
			case 50u:
				hasGainedLevel_.AddEntriesFrom(input, _repeated_hasGainedLevel_codec);
				break;
			}
		}
	}
}
