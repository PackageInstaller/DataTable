using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UserInfinitePoiInfo : IMessage<SC_UserInfinitePoiInfo>, IMessage, IEquatable<SC_UserInfinitePoiInfo>, IDeepCloneable<SC_UserInfinitePoiInfo>
{
	private static readonly MessageParser<SC_UserInfinitePoiInfo> _parser = new MessageParser<SC_UserInfinitePoiInfo>(() => new SC_UserInfinitePoiInfo());

	private UnknownFieldSet _unknownFields;

	public const int DailyRewardCountFieldNumber = 2;

	private int dailyRewardCount_;

	public const int MainTowerInfoFieldNumber = 3;

	private static readonly MapField<int, InfinitePoiMainTowerInfo>.Codec _map_mainTowerInfo_codec = new MapField<int, InfinitePoiMainTowerInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, InfinitePoiMainTowerInfo.Parser), 26u);

	private readonly MapField<int, InfinitePoiMainTowerInfo> mainTowerInfo_ = new MapField<int, InfinitePoiMainTowerInfo>();

	public const int ExportExpFieldNumber = 4;

	private int exportExp_;

	public const int ExportLevelFieldNumber = 5;

	private int exportLevel_;

	public const int HasGainedLevelFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_hasGainedLevel_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> hasGainedLevel_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_UserInfinitePoiInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public MapField<int, InfinitePoiMainTowerInfo> MainTowerInfo => mainTowerInfo_;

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
	public SC_UserInfinitePoiInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_UserInfinitePoiInfo(SC_UserInfinitePoiInfo other)
		: this()
	{
		dailyRewardCount_ = other.dailyRewardCount_;
		mainTowerInfo_ = other.mainTowerInfo_.Clone();
		exportExp_ = other.exportExp_;
		exportLevel_ = other.exportLevel_;
		hasGainedLevel_ = other.hasGainedLevel_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UserInfinitePoiInfo Clone()
	{
		return new SC_UserInfinitePoiInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UserInfinitePoiInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UserInfinitePoiInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DailyRewardCount != other.DailyRewardCount)
		{
			return false;
		}
		if (!MainTowerInfo.Equals(other.MainTowerInfo))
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
		if (DailyRewardCount != 0)
		{
			num ^= DailyRewardCount.GetHashCode();
		}
		num ^= MainTowerInfo.GetHashCode();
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
		if (DailyRewardCount != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(DailyRewardCount);
		}
		mainTowerInfo_.WriteTo(output, _map_mainTowerInfo_codec);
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
		if (DailyRewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DailyRewardCount);
		}
		num += mainTowerInfo_.CalculateSize(_map_mainTowerInfo_codec);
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
	public void MergeFrom(SC_UserInfinitePoiInfo other)
	{
		if (other != null)
		{
			if (other.DailyRewardCount != 0)
			{
				DailyRewardCount = other.DailyRewardCount;
			}
			mainTowerInfo_.Add(other.mainTowerInfo_);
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
			case 16u:
				DailyRewardCount = input.ReadInt32();
				break;
			case 26u:
				mainTowerInfo_.AddEntriesFrom(input, _map_mainTowerInfo_codec);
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
