using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerLostRewardRetrievalInfo : IMessage<ProPlayerLostRewardRetrievalInfo>, IMessage, IEquatable<ProPlayerLostRewardRetrievalInfo>, IDeepCloneable<ProPlayerLostRewardRetrievalInfo>
{
	private static readonly MessageParser<ProPlayerLostRewardRetrievalInfo> _parser = new MessageParser<ProPlayerLostRewardRetrievalInfo>(() => new ProPlayerLostRewardRetrievalInfo());

	private UnknownFieldSet _unknownFields;

	public const int TriggerTimeFieldNumber = 1;

	private long TriggerTime_;

	public const int LostDayCountFieldNumber = 2;

	private int LostDayCount_;

	public const int CommonRetrievalFieldNumber = 3;

	private bool CommonRetrieval_;

	public const int PaidRetrievalFieldNumber = 4;

	private bool PaidRetrieval_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerLostRewardRetrievalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(327);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long TriggerTime
	{
		get
		{
			return TriggerTime_;
		}
		set
		{
			TriggerTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LostDayCount
	{
		get
		{
			return LostDayCount_;
		}
		set
		{
			LostDayCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CommonRetrieval
	{
		get
		{
			return CommonRetrieval_;
		}
		set
		{
			CommonRetrieval_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PaidRetrieval
	{
		get
		{
			return PaidRetrieval_;
		}
		set
		{
			PaidRetrieval_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerLostRewardRetrievalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerLostRewardRetrievalInfo(ProPlayerLostRewardRetrievalInfo p1)
		: this()
	{
		TriggerTime_ = p1.TriggerTime_;
		LostDayCount_ = p1.LostDayCount_;
		CommonRetrieval_ = p1.CommonRetrieval_;
		PaidRetrieval_ = p1.PaidRetrieval_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerLostRewardRetrievalInfo Clone()
	{
		return new ProPlayerLostRewardRetrievalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerLostRewardRetrievalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerLostRewardRetrievalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TriggerTime != p1.TriggerTime)
		{
			return false;
		}
		if (LostDayCount != p1.LostDayCount)
		{
			return false;
		}
		if (CommonRetrieval != p1.CommonRetrieval)
		{
			return false;
		}
		if (PaidRetrieval != p1.PaidRetrieval)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TriggerTime != 0L)
		{
			num ^= TriggerTime.GetHashCode();
		}
		if (LostDayCount != 0)
		{
			num ^= LostDayCount.GetHashCode();
		}
		if (CommonRetrieval)
		{
			num ^= CommonRetrieval.GetHashCode();
		}
		if (PaidRetrieval)
		{
			num ^= PaidRetrieval.GetHashCode();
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
		if (TriggerTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(TriggerTime);
		}
		if (LostDayCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LostDayCount);
		}
		if (CommonRetrieval)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(CommonRetrieval);
		}
		if (PaidRetrieval)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(PaidRetrieval);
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
		if (TriggerTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TriggerTime);
		}
		if (LostDayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LostDayCount);
		}
		if (CommonRetrieval)
		{
			num += 2;
		}
		if (PaidRetrieval)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerLostRewardRetrievalInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TriggerTime != 0L)
			{
				TriggerTime = p1.TriggerTime;
			}
			if (p1.LostDayCount != 0)
			{
				LostDayCount = p1.LostDayCount;
			}
			if (p1.CommonRetrieval)
			{
				CommonRetrieval = p1.CommonRetrieval;
			}
			if (p1.PaidRetrieval)
			{
				PaidRetrieval = p1.PaidRetrieval;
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
				TriggerTime = p1.ReadInt64();
				break;
			case 16u:
				LostDayCount = p1.ReadInt32();
				break;
			case 24u:
				CommonRetrieval = p1.ReadBool();
				break;
			case 32u:
				PaidRetrieval = p1.ReadBool();
				break;
			}
		}
	}
}
