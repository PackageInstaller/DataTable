using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFastMatchingArena : IMessage<ConfigDataFastMatchingArena>, IMessage, IEquatable<ConfigDataFastMatchingArena>, IDeepCloneable<ConfigDataFastMatchingArena>
{
	private static readonly MessageParser<ConfigDataFastMatchingArena> _parser = new MessageParser<ConfigDataFastMatchingArena>(() => new ConfigDataFastMatchingArena());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FastMatchingStartTimeFieldNumber = 3;

	private string FastMatchingStartTime_ = "";

	public const int FastMatchingFinishTimeFieldNumber = 4;

	private string FastMatchingFinishTime_ = "";

	public const int FastMatchingWaitingTimeAdjustmentFieldNumber = 5;

	private static readonly FieldCodec<FastMatchingWaitingTimeInfo> _repeated_FastMatchingWaitingTimeAdjustment_codec = FieldCodec.ForMessage(42u, FastMatchingWaitingTimeInfo.Parser);

	private RepeatedField<FastMatchingWaitingTimeInfo> FastMatchingWaitingTimeAdjustment_ = CommonFields.DefaultFastMatchingWaitingTimeInfos;

	public TimeSpan MatchStartHour { get; set; }

	public TimeSpan MatchFinishHour { get; set; }

	public int LowerMatchingTime { get; set; }

	public int UpperMatchingTime { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFastMatchingArena> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFastMatchingArenaReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string FastMatchingStartTime
	{
		get
		{
			return FastMatchingStartTime_;
		}
		set
		{
			FastMatchingStartTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FastMatchingFinishTime
	{
		get
		{
			return FastMatchingFinishTime_;
		}
		set
		{
			FastMatchingFinishTime_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<FastMatchingWaitingTimeInfo> FastMatchingWaitingTimeAdjustment => FastMatchingWaitingTimeAdjustment_;

	[DebuggerNonUserCode]
	public ConfigDataFastMatchingArena()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFastMatchingArena(ConfigDataFastMatchingArena _1)
		: this()
	{
		ID_ = _1.ID_;
		FastMatchingStartTime_ = _1.FastMatchingStartTime_;
		FastMatchingFinishTime_ = _1.FastMatchingFinishTime_;
		FastMatchingWaitingTimeAdjustment_ = _1.FastMatchingWaitingTimeAdjustment_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFastMatchingArena Clone()
	{
		return new ConfigDataFastMatchingArena(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFastMatchingArena);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFastMatchingArena _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (FastMatchingStartTime != _1.FastMatchingStartTime)
		{
			return false;
		}
		if (FastMatchingFinishTime != _1.FastMatchingFinishTime)
		{
			return false;
		}
		if (!FastMatchingWaitingTimeAdjustment_.Equals(_1.FastMatchingWaitingTimeAdjustment_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (FastMatchingStartTime.Length != 0)
		{
			num ^= FastMatchingStartTime.GetHashCode();
		}
		if (FastMatchingFinishTime.Length != 0)
		{
			num ^= FastMatchingFinishTime.GetHashCode();
		}
		num ^= FastMatchingWaitingTimeAdjustment_.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (FastMatchingStartTime.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(FastMatchingStartTime);
		}
		if (FastMatchingFinishTime.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(FastMatchingFinishTime);
		}
		FastMatchingWaitingTimeAdjustment_.WriteTo(_1, _repeated_FastMatchingWaitingTimeAdjustment_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (FastMatchingStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FastMatchingStartTime);
		}
		if (FastMatchingFinishTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FastMatchingFinishTime);
		}
		num += FastMatchingWaitingTimeAdjustment_.CalculateSize(_repeated_FastMatchingWaitingTimeAdjustment_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFastMatchingArena _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FastMatchingStartTime.Length != 0)
		{
			FastMatchingStartTime = _1.FastMatchingStartTime;
		}
		if (_1.FastMatchingFinishTime.Length != 0)
		{
			FastMatchingFinishTime = _1.FastMatchingFinishTime;
		}
		if (FastMatchingWaitingTimeAdjustment_ == CommonFields.DefaultFastMatchingWaitingTimeInfos)
		{
			FastMatchingWaitingTimeAdjustment_ = CommonFields.TempFastMatchingWaitingTimeInfos;
			FastMatchingWaitingTimeAdjustment_.Add(_1.FastMatchingWaitingTimeAdjustment_);
			if (FastMatchingWaitingTimeAdjustment_.Count != 0)
			{
				CommonFields.TempFastMatchingWaitingTimeInfos = new RepeatedField<FastMatchingWaitingTimeInfo>();
			}
			else
			{
				FastMatchingWaitingTimeAdjustment_ = CommonFields.DefaultFastMatchingWaitingTimeInfos;
			}
		}
		else
		{
			FastMatchingWaitingTimeAdjustment_.Add(_1.FastMatchingWaitingTimeAdjustment_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 26u:
				FastMatchingStartTime = string.Intern(_1.ReadString());
				break;
			case 34u:
				FastMatchingFinishTime = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (FastMatchingWaitingTimeAdjustment_ == CommonFields.DefaultFastMatchingWaitingTimeInfos)
				{
					FastMatchingWaitingTimeAdjustment_ = CommonFields.TempFastMatchingWaitingTimeInfos;
					FastMatchingWaitingTimeAdjustment_.AddEntriesFrom(_1, _repeated_FastMatchingWaitingTimeAdjustment_codec);
					if (FastMatchingWaitingTimeAdjustment_.Count != 0)
					{
						CommonFields.TempFastMatchingWaitingTimeInfos = new RepeatedField<FastMatchingWaitingTimeInfo>();
					}
					else
					{
						FastMatchingWaitingTimeAdjustment_ = CommonFields.DefaultFastMatchingWaitingTimeInfos;
					}
				}
				else
				{
					FastMatchingWaitingTimeAdjustment_.AddEntriesFrom(_1, _repeated_FastMatchingWaitingTimeAdjustment_codec);
				}
				break;
			}
		}
	}
}
