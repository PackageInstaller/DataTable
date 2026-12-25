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
	public ProTianDiJourneyMilestoneItemInfo(ProTianDiJourneyMilestoneItemInfo p1)
		: this()
	{
		MilestoneItemType_ = p1.MilestoneItemType_;
		ReachTime_ = p1.ReachTime_;
		KeyId_ = p1.KeyId_;
		ExtraInfo_ = p1.ExtraInfo_;
		Value_ = p1.Value_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneItemInfo Clone()
	{
		return new ProTianDiJourneyMilestoneItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneItemInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MilestoneItemType != p1.MilestoneItemType)
		{
			return false;
		}
		if (ReachTime != p1.ReachTime)
		{
			return false;
		}
		if (KeyId != p1.KeyId)
		{
			return false;
		}
		if (ExtraInfo != p1.ExtraInfo)
		{
			return false;
		}
		if (Value != p1.Value)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (MilestoneItemType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MilestoneItemType);
		}
		if (ReachTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(ReachTime);
		}
		if (KeyId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(KeyId);
		}
		if (ExtraInfo.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteBytes(ExtraInfo);
		}
		if (Value != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Value);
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
	public void MergeFrom(ProTianDiJourneyMilestoneItemInfo p1)
	{
		if (p1 != null)
		{
			if (p1.MilestoneItemType != 0)
			{
				MilestoneItemType = p1.MilestoneItemType;
			}
			if (p1.ReachTime != 0L)
			{
				ReachTime = p1.ReachTime;
			}
			if (p1.KeyId != 0)
			{
				KeyId = p1.KeyId;
			}
			if (p1.ExtraInfo.Length != 0)
			{
				ExtraInfo = p1.ExtraInfo;
			}
			if (p1.Value != 0)
			{
				Value = p1.Value;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				MilestoneItemType = p1.ReadInt32();
				break;
			case 16u:
				ReachTime = p1.ReadInt64();
				break;
			case 24u:
				KeyId = p1.ReadInt32();
				break;
			case 34u:
				ExtraInfo = p1.ReadBytes();
				break;
			case 40u:
				Value = p1.ReadInt32();
				break;
			}
		}
	}
}
