using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateEventGroupInfo : IMessage<ConfigDataTearlessGateEventGroupInfo>, IMessage, IEquatable<ConfigDataTearlessGateEventGroupInfo>, IDeepCloneable<ConfigDataTearlessGateEventGroupInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateEventGroupInfo> _parser = new MessageParser<ConfigDataTearlessGateEventGroupInfo>(() => new ConfigDataTearlessGateEventGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventRandomInfoListFieldNumber = 3;

	private static readonly FieldCodec<EventRandomInfo> _repeated_EventRandomInfoList_codec = FieldCodec.ForMessage(26u, EventRandomInfo.Parser);

	private RepeatedField<EventRandomInfo> EventRandomInfoList_ = CommonFields.DefaultEventRandomInfos;

	public const int MinCountFieldNumber = 4;

	private int MinCount_;

	public const int MaxCountFieldNumber = 5;

	private int MaxCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateEventGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateEventGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<EventRandomInfo> EventRandomInfoList => EventRandomInfoList_;

	[DebuggerNonUserCode]
	public int MinCount
	{
		get
		{
			return MinCount_;
		}
		set
		{
			MinCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MaxCount
	{
		get
		{
			return MaxCount_;
		}
		set
		{
			MaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventGroupInfo(ConfigDataTearlessGateEventGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventRandomInfoList_ = _1.EventRandomInfoList_.Clone();
		MinCount_ = _1.MinCount_;
		MaxCount_ = _1.MaxCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventGroupInfo Clone()
	{
		return new ConfigDataTearlessGateEventGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateEventGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateEventGroupInfo _1)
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
		if (!EventRandomInfoList_.Equals(_1.EventRandomInfoList_))
		{
			return false;
		}
		if (MinCount != _1.MinCount)
		{
			return false;
		}
		if (MaxCount != _1.MaxCount)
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
		num ^= EventRandomInfoList_.GetHashCode();
		if (MinCount != 0)
		{
			num ^= MinCount.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		EventRandomInfoList_.WriteTo(_1, _repeated_EventRandomInfoList_codec);
		if (MinCount != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MinCount);
		}
		if (MaxCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MaxCount);
		}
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
		num += EventRandomInfoList_.CalculateSize(_repeated_EventRandomInfoList_codec);
		if (MinCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinCount);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateEventGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (EventRandomInfoList_ == CommonFields.DefaultEventRandomInfos)
		{
			EventRandomInfoList_ = CommonFields.TempEventRandomInfos;
			EventRandomInfoList_.Add(_1.EventRandomInfoList_);
			if (EventRandomInfoList_.Count != 0)
			{
				CommonFields.TempEventRandomInfos = new RepeatedField<EventRandomInfo>();
			}
			else
			{
				EventRandomInfoList_ = CommonFields.DefaultEventRandomInfos;
			}
		}
		else
		{
			EventRandomInfoList_.Add(_1.EventRandomInfoList_);
		}
		if (_1.MinCount != 0)
		{
			MinCount = _1.MinCount;
		}
		if (_1.MaxCount != 0)
		{
			MaxCount = _1.MaxCount;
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
				if (EventRandomInfoList_ == CommonFields.DefaultEventRandomInfos)
				{
					EventRandomInfoList_ = CommonFields.TempEventRandomInfos;
					EventRandomInfoList_.AddEntriesFrom(_1, _repeated_EventRandomInfoList_codec);
					if (EventRandomInfoList_.Count != 0)
					{
						CommonFields.TempEventRandomInfos = new RepeatedField<EventRandomInfo>();
					}
					else
					{
						EventRandomInfoList_ = CommonFields.DefaultEventRandomInfos;
					}
				}
				else
				{
					EventRandomInfoList_.AddEntriesFrom(_1, _repeated_EventRandomInfoList_codec);
				}
				break;
			case 32u:
				MinCount = _1.ReadInt32();
				break;
			case 40u:
				MaxCount = _1.ReadInt32();
				break;
			}
		}
	}
}
