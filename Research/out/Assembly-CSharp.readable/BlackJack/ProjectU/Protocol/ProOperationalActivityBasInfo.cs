using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProOperationalActivityBasInfo : IMessage<ProOperationalActivityBasInfo>, IMessage, IEquatable<ProOperationalActivityBasInfo>, IDeepCloneable<ProOperationalActivityBasInfo>
{
	private static readonly MessageParser<ProOperationalActivityBasInfo> _parser = new MessageParser<ProOperationalActivityBasInfo>(() => new ProOperationalActivityBasInfo());

	private UnknownFieldSet _unknownFields;

	public const int OperationShowTimeFieldNumber = 1;

	private long OperationShowTime_;

	public const int OperationStartTimeFieldNumber = 2;

	private long OperationStartTime_;

	public const int OperationEndTimeFieldNumber = 3;

	private long OperationEndTime_;

	public const int GainRewardEndTimeFieldNumber = 4;

	private long GainRewardEndTime_;

	public const int InstanceIdFieldNumber = 5;

	private ulong InstanceId_;

	public const int ActivityIdFieldNumber = 6;

	private int ActivityId_;

	public const int IsGMTLockFieldNumber = 7;

	private bool IsGMTLock_;

	public const int IsOpenFieldNumber = 8;

	private bool IsOpen_;

	public const int TriggerStatusFieldNumber = 9;

	private int TriggerStatus_;

	[DebuggerNonUserCode]
	public static MessageParser<ProOperationalActivityBasInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(172);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long OperationShowTime
	{
		get
		{
			return OperationShowTime_;
		}
		set
		{
			OperationShowTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OperationStartTime
	{
		get
		{
			return OperationStartTime_;
		}
		set
		{
			OperationStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OperationEndTime
	{
		get
		{
			return OperationEndTime_;
		}
		set
		{
			OperationEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long GainRewardEndTime
	{
		get
		{
			return GainRewardEndTime_;
		}
		set
		{
			GainRewardEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsGMTLock
	{
		get
		{
			return IsGMTLock_;
		}
		set
		{
			IsGMTLock_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOpen
	{
		get
		{
			return IsOpen_;
		}
		set
		{
			IsOpen_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TriggerStatus
	{
		get
		{
			return TriggerStatus_;
		}
		set
		{
			TriggerStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityBasInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityBasInfo(ProOperationalActivityBasInfo p1)
		: this()
	{
		OperationShowTime_ = p1.OperationShowTime_;
		OperationStartTime_ = p1.OperationStartTime_;
		OperationEndTime_ = p1.OperationEndTime_;
		GainRewardEndTime_ = p1.GainRewardEndTime_;
		InstanceId_ = p1.InstanceId_;
		ActivityId_ = p1.ActivityId_;
		IsGMTLock_ = p1.IsGMTLock_;
		IsOpen_ = p1.IsOpen_;
		TriggerStatus_ = p1.TriggerStatus_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProOperationalActivityBasInfo Clone()
	{
		return new ProOperationalActivityBasInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProOperationalActivityBasInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProOperationalActivityBasInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (OperationShowTime != p1.OperationShowTime)
		{
			return false;
		}
		if (OperationStartTime != p1.OperationStartTime)
		{
			return false;
		}
		if (OperationEndTime != p1.OperationEndTime)
		{
			return false;
		}
		if (GainRewardEndTime != p1.GainRewardEndTime)
		{
			return false;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (IsGMTLock != p1.IsGMTLock)
		{
			return false;
		}
		if (IsOpen != p1.IsOpen)
		{
			return false;
		}
		if (TriggerStatus != p1.TriggerStatus)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OperationShowTime != 0L)
		{
			num ^= OperationShowTime.GetHashCode();
		}
		if (OperationStartTime != 0L)
		{
			num ^= OperationStartTime.GetHashCode();
		}
		if (OperationEndTime != 0L)
		{
			num ^= OperationEndTime.GetHashCode();
		}
		if (GainRewardEndTime != 0L)
		{
			num ^= GainRewardEndTime.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (IsGMTLock)
		{
			num ^= IsGMTLock.GetHashCode();
		}
		if (IsOpen)
		{
			num ^= IsOpen.GetHashCode();
		}
		if (TriggerStatus != 0)
		{
			num ^= TriggerStatus.GetHashCode();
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
		if (OperationShowTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(OperationShowTime);
		}
		if (OperationStartTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(OperationStartTime);
		}
		if (OperationEndTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(OperationEndTime);
		}
		if (GainRewardEndTime != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteInt64(GainRewardEndTime);
		}
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteUInt64(InstanceId);
		}
		if (ActivityId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ActivityId);
		}
		if (IsGMTLock)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsGMTLock);
		}
		if (IsOpen)
		{
			p1.WriteRawTag(64);
			p1.WriteBool(IsOpen);
		}
		if (TriggerStatus != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TriggerStatus);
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
		if (OperationShowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OperationShowTime);
		}
		if (OperationStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OperationStartTime);
		}
		if (OperationEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OperationEndTime);
		}
		if (GainRewardEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GainRewardEndTime);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (IsGMTLock)
		{
			num += 2;
		}
		if (IsOpen)
		{
			num += 2;
		}
		if (TriggerStatus != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProOperationalActivityBasInfo p1)
	{
		if (p1 != null)
		{
			if (p1.OperationShowTime != 0L)
			{
				OperationShowTime = p1.OperationShowTime;
			}
			if (p1.OperationStartTime != 0L)
			{
				OperationStartTime = p1.OperationStartTime;
			}
			if (p1.OperationEndTime != 0L)
			{
				OperationEndTime = p1.OperationEndTime;
			}
			if (p1.GainRewardEndTime != 0L)
			{
				GainRewardEndTime = p1.GainRewardEndTime;
			}
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.IsGMTLock)
			{
				IsGMTLock = p1.IsGMTLock;
			}
			if (p1.IsOpen)
			{
				IsOpen = p1.IsOpen;
			}
			if (p1.TriggerStatus != 0)
			{
				TriggerStatus = p1.TriggerStatus;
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
				OperationShowTime = p1.ReadInt64();
				break;
			case 16u:
				OperationStartTime = p1.ReadInt64();
				break;
			case 24u:
				OperationEndTime = p1.ReadInt64();
				break;
			case 32u:
				GainRewardEndTime = p1.ReadInt64();
				break;
			case 40u:
				InstanceId = p1.ReadUInt64();
				break;
			case 48u:
				ActivityId = p1.ReadInt32();
				break;
			case 56u:
				IsGMTLock = p1.ReadBool();
				break;
			case 64u:
				IsOpen = p1.ReadBool();
				break;
			case 72u:
				TriggerStatus = p1.ReadInt32();
				break;
			}
		}
	}
}
