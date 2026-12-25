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
	public ConfigDataHomeTravelEventPoolChooseInfo(ConfigDataHomeTravelEventPoolChooseInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MinTime_ = p1.MinTime_;
		MaxTime_ = p1.MaxTime_;
		EventPoolProbability_ = p1.EventPoolProbability_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelEventPoolChooseInfo Clone()
	{
		return new ConfigDataHomeTravelEventPoolChooseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelEventPoolChooseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelEventPoolChooseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (MinTime != p1.MinTime)
		{
			return false;
		}
		if (MaxTime != p1.MaxTime)
		{
			return false;
		}
		if (!EventPoolProbability_.Equals(p1.EventPoolProbability_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (MinTime != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(MinTime);
		}
		if (MaxTime != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MaxTime);
		}
		EventPoolProbability_.WriteTo(p1, _repeated_EventPoolProbability_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataHomeTravelEventPoolChooseInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.MinTime != 0)
		{
			MinTime = p1.MinTime;
		}
		if (p1.MaxTime != 0)
		{
			MaxTime = p1.MaxTime;
		}
		if (EventPoolProbability_ == CommonFields.DefaultEventPoolProbabilityInfos)
		{
			EventPoolProbability_ = CommonFields.TempEventPoolProbabilityInfos;
			EventPoolProbability_.Add(p1.EventPoolProbability_);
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
			EventPoolProbability_.Add(p1.EventPoolProbability_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				MinTime = p1.ReadInt32();
				break;
			case 32u:
				MaxTime = p1.ReadInt32();
				break;
			case 42u:
				if (EventPoolProbability_ == CommonFields.DefaultEventPoolProbabilityInfos)
				{
					EventPoolProbability_ = CommonFields.TempEventPoolProbabilityInfos;
					EventPoolProbability_.AddEntriesFrom(p1, _repeated_EventPoolProbability_codec);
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
					EventPoolProbability_.AddEntriesFrom(p1, _repeated_EventPoolProbability_codec);
				}
				break;
			}
		}
	}
}
