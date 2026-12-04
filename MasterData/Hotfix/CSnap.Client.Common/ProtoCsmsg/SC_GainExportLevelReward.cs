using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainExportLevelReward : IMessage<SC_GainExportLevelReward>, IMessage, IEquatable<SC_GainExportLevelReward>, IDeepCloneable<SC_GainExportLevelReward>
{
	private static readonly MessageParser<SC_GainExportLevelReward> _parser = new MessageParser<SC_GainExportLevelReward>(() => new SC_GainExportLevelReward());

	private UnknownFieldSet _unknownFields;

	public const int ExportLevelFieldNumber = 1;

	private int exportLevel_;

	public const int RewardFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 3;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainExportLevelReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleInfinitePoiReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public MapField<int, long> Reward => reward_;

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
	public SC_GainExportLevelReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainExportLevelReward(SC_GainExportLevelReward other)
		: this()
	{
		exportLevel_ = other.exportLevel_;
		reward_ = other.reward_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainExportLevelReward Clone()
	{
		return new SC_GainExportLevelReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainExportLevelReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainExportLevelReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ExportLevel != other.ExportLevel)
		{
			return false;
		}
		if (!Reward.Equals(other.Reward))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ExportLevel != 0)
		{
			num ^= ExportLevel.GetHashCode();
		}
		num ^= Reward.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ExportLevel != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ExportLevel);
		}
		reward_.WriteTo(output, _map_reward_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ErrorCode);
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
		if (ExportLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExportLevel);
		}
		num += reward_.CalculateSize(_map_reward_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GainExportLevelReward other)
	{
		if (other != null)
		{
			if (other.ExportLevel != 0)
			{
				ExportLevel = other.ExportLevel;
			}
			reward_.Add(other.reward_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
				ExportLevel = input.ReadInt32();
				break;
			case 18u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			case 24u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
