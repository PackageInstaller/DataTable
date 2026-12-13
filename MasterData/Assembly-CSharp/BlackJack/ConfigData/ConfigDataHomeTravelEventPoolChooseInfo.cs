using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelEventPoolChooseInfo : IMessage<ConfigDataHomeTravelEventPoolChooseInfo>, IMessage, IEquatable<ConfigDataHomeTravelEventPoolChooseInfo>, IDeepCloneable<ConfigDataHomeTravelEventPoolChooseInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelEventPoolChooseInfo> _parser = new MessageParser<ConfigDataHomeTravelEventPoolChooseInfo>(() => new ConfigDataHomeTravelEventPoolChooseInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MinTimeFieldNumber = 3;

	private int MinTime_;

	public const int MaxTimeFieldNumber = 4;

	private int MaxTime_;

	public const int EventPoolProbabilityFieldNumber = 5;

	private static readonly FieldCodec<EventPoolProbabilityInfo> _repeated_EventPoolProbability_codec = FieldCodec.ForMessage(42u, EventPoolProbabilityInfo.Parser);

	private RepeatedField<EventPoolProbabilityInfo> EventPoolProbability_ = CommonFields.DefaultEventPoolProbabilityInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelEventPoolChooseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelEventPoolChooseInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int MinTime
	{
		get
		{
			return MinTime_;
		}
		set
		{
			MinTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxTime
	{
		get
		{
			return MaxTime_;
		}
		set
		{
			MaxTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<EventPoolProbabilityInfo> EventPoolProbability => EventPoolProbability_;

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolChooseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolChooseInfo(ConfigDataHomeTravelEventPoolChooseInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MinTime_ = _1.MinTime_;
		MaxTime_ = _1.MaxTime_;
		EventPoolProbability_ = _1.EventPoolProbability_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolChooseInfo Clone()
	{
		return new ConfigDataHomeTravelEventPoolChooseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelEventPoolChooseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelEventPoolChooseInfo _1)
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
		if (MinTime != _1.MinTime)
		{
			return false;
		}
		if (MaxTime != _1.MaxTime)
		{
			return false;
		}
		if (!EventPoolProbability_.Equals(_1.EventPoolProbability_))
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
		if (MinTime != 0)
		{
			num ^= MinTime.GetHashCode();
		}
		if (MaxTime != 0)
		{
			num ^= MaxTime.GetHashCode();
		}
		num ^= EventPoolProbability_.GetHashCode();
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
		if (MinTime != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(MinTime);
		}
		if (MaxTime != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MaxTime);
		}
		EventPoolProbability_.WriteTo(_1, _repeated_EventPoolProbability_codec);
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
		if (MinTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinTime);
		}
		if (MaxTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxTime);
		}
		num += EventPoolProbability_.CalculateSize(_repeated_EventPoolProbability_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelEventPoolChooseInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.MinTime != 0)
		{
			MinTime = _1.MinTime;
		}
		if (_1.MaxTime != 0)
		{
			MaxTime = _1.MaxTime;
		}
		if (EventPoolProbability_ == CommonFields.DefaultEventPoolProbabilityInfos)
		{
			EventPoolProbability_ = CommonFields.TempEventPoolProbabilityInfos;
			EventPoolProbability_.Add(_1.EventPoolProbability_);
			if (EventPoolProbability_.Count != 0)
			{
				CommonFields.TempEventPoolProbabilityInfos = new RepeatedField<EventPoolProbabilityInfo>();
			}
			else
			{
				EventPoolProbability_ = CommonFields.DefaultEventPoolProbabilityInfos;
			}
		}
		else
		{
			EventPoolProbability_.Add(_1.EventPoolProbability_);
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
			case 24u:
				MinTime = _1.ReadInt32();
				break;
			case 32u:
				MaxTime = _1.ReadInt32();
				break;
			case 42u:
				if (EventPoolProbability_ == CommonFields.DefaultEventPoolProbabilityInfos)
				{
					EventPoolProbability_ = CommonFields.TempEventPoolProbabilityInfos;
					EventPoolProbability_.AddEntriesFrom(_1, _repeated_EventPoolProbability_codec);
					if (EventPoolProbability_.Count != 0)
					{
						CommonFields.TempEventPoolProbabilityInfos = new RepeatedField<EventPoolProbabilityInfo>();
					}
					else
					{
						EventPoolProbability_ = CommonFields.DefaultEventPoolProbabilityInfos;
					}
				}
				else
				{
					EventPoolProbability_.AddEntriesFrom(_1, _repeated_EventPoolProbability_codec);
				}
				break;
			}
		}
	}
}
