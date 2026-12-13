using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneItemInfo : IMessage<ProTianDiJourneyMilestoneItemInfo>, IMessage, IEquatable<ProTianDiJourneyMilestoneItemInfo>, IDeepCloneable<ProTianDiJourneyMilestoneItemInfo>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneItemInfo> _parser = new MessageParser<ProTianDiJourneyMilestoneItemInfo>(() => new ProTianDiJourneyMilestoneItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int MilestoneItemTypeFieldNumber = 1;

	private int MilestoneItemType_;

	public const int ReachTimeFieldNumber = 2;

	private long ReachTime_;

	public const int KeyIdFieldNumber = 3;

	private int KeyId_;

	public const int ExtraInfoFieldNumber = 4;

	private ByteString ExtraInfo_ = ByteString.Empty;

	public const int ValueFieldNumber = 5;

	private int Value_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MilestoneItemType
	{
		get
		{
			return MilestoneItemType_;
		}
		set
		{
			MilestoneItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ReachTime
	{
		get
		{
			return ReachTime_;
		}
		set
		{
			ReachTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KeyId
	{
		get
		{
			return KeyId_;
		}
		set
		{
			KeyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ByteString ExtraInfo
	{
		get
		{
			return ExtraInfo_;
		}
		set
		{
			ExtraInfo_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int Value
	{
		get
		{
			return Value_;
		}
		set
		{
			Value_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneItemInfo(ProTianDiJourneyMilestoneItemInfo _1)
		: this()
	{
		MilestoneItemType_ = _1.MilestoneItemType_;
		ReachTime_ = _1.ReachTime_;
		KeyId_ = _1.KeyId_;
		ExtraInfo_ = _1.ExtraInfo_;
		Value_ = _1.Value_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneItemInfo Clone()
	{
		return new ProTianDiJourneyMilestoneItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneItemInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MilestoneItemType != _1.MilestoneItemType)
		{
			return false;
		}
		if (ReachTime != _1.ReachTime)
		{
			return false;
		}
		if (KeyId != _1.KeyId)
		{
			return false;
		}
		if (ExtraInfo != _1.ExtraInfo)
		{
			return false;
		}
		if (Value != _1.Value)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MilestoneItemType != 0)
		{
			num ^= MilestoneItemType.GetHashCode();
		}
		if (ReachTime != 0L)
		{
			num ^= ReachTime.GetHashCode();
		}
		if (KeyId != 0)
		{
			num ^= KeyId.GetHashCode();
		}
		if (ExtraInfo.Length != 0)
		{
			num ^= ExtraInfo.GetHashCode();
		}
		if (Value != 0)
		{
			num ^= Value.GetHashCode();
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
		if (MilestoneItemType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MilestoneItemType);
		}
		if (ReachTime != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(ReachTime);
		}
		if (KeyId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(KeyId);
		}
		if (ExtraInfo.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteBytes(ExtraInfo);
		}
		if (Value != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Value);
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
		if (MilestoneItemType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MilestoneItemType);
		}
		if (ReachTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReachTime);
		}
		if (KeyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeyId);
		}
		if (ExtraInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(ExtraInfo);
		}
		if (Value != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneItemInfo _1)
	{
		if (_1 != null)
		{
			if (_1.MilestoneItemType != 0)
			{
				MilestoneItemType = _1.MilestoneItemType;
			}
			if (_1.ReachTime != 0L)
			{
				ReachTime = _1.ReachTime;
			}
			if (_1.KeyId != 0)
			{
				KeyId = _1.KeyId;
			}
			if (_1.ExtraInfo.Length != 0)
			{
				ExtraInfo = _1.ExtraInfo;
			}
			if (_1.Value != 0)
			{
				Value = _1.Value;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				MilestoneItemType = _1.ReadInt32();
				break;
			case 16u:
				ReachTime = _1.ReadInt64();
				break;
			case 24u:
				KeyId = _1.ReadInt32();
				break;
			case 34u:
				ExtraInfo = _1.ReadBytes();
				break;
			case 40u:
				Value = _1.ReadInt32();
				break;
			}
		}
	}
}
