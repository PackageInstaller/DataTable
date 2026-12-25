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
	public ConfigDataTearlessGateEventGroupInfo(ConfigDataTearlessGateEventGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EventRandomInfoList_ = p1.EventRandomInfoList_.Clone();
		MinCount_ = p1.MinCount_;
		MaxCount_ = p1.MaxCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateEventGroupInfo Clone()
	{
		return new ConfigDataTearlessGateEventGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTearlessGateEventGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateEventGroupInfo p1)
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
		if (!EventRandomInfoList_.Equals(p1.EventRandomInfoList_))
		{
			return false;
		}
		if (MinCount != p1.MinCount)
		{
			return false;
		}
		if (MaxCount != p1.MaxCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		EventRandomInfoList_.WriteTo(p1, _repeated_EventRandomInfoList_codec);
		if (MinCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MinCount);
		}
		if (MaxCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MaxCount);
		}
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
	public void MergeFrom(ConfigDataTearlessGateEventGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (EventRandomInfoList_ == CommonFields.DefaultEventRandomInfos)
		{
			EventRandomInfoList_ = CommonFields.TempEventRandomInfos;
			EventRandomInfoList_.Add(p1.EventRandomInfoList_);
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
			EventRandomInfoList_.Add(p1.EventRandomInfoList_);
		}
		if (p1.MinCount != 0)
		{
			MinCount = p1.MinCount;
		}
		if (p1.MaxCount != 0)
		{
			MaxCount = p1.MaxCount;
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
			case 26u:
				if (EventRandomInfoList_ == CommonFields.DefaultEventRandomInfos)
				{
					EventRandomInfoList_ = CommonFields.TempEventRandomInfos;
					EventRandomInfoList_.AddEntriesFrom(p1, _repeated_EventRandomInfoList_codec);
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
					EventRandomInfoList_.AddEntriesFrom(p1, _repeated_EventRandomInfoList_codec);
				}
				break;
			case 32u:
				MinCount = p1.ReadInt32();
				break;
			case 40u:
				MaxCount = p1.ReadInt32();
				break;
			}
		}
	}
}
