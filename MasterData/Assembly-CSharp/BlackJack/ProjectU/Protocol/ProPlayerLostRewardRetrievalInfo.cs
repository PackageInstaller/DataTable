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
	public ProPlayerLostRewardRetrievalInfo(ProPlayerLostRewardRetrievalInfo _1)
		: this()
	{
		TriggerTime_ = _1.TriggerTime_;
		LostDayCount_ = _1.LostDayCount_;
		CommonRetrieval_ = _1.CommonRetrieval_;
		PaidRetrieval_ = _1.PaidRetrieval_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerLostRewardRetrievalInfo Clone()
	{
		return new ProPlayerLostRewardRetrievalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProPlayerLostRewardRetrievalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerLostRewardRetrievalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TriggerTime != _1.TriggerTime)
		{
			return false;
		}
		if (LostDayCount != _1.LostDayCount)
		{
			return false;
		}
		if (CommonRetrieval != _1.CommonRetrieval)
		{
			return false;
		}
		if (PaidRetrieval != _1.PaidRetrieval)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (TriggerTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(TriggerTime);
		}
		if (LostDayCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LostDayCount);
		}
		if (CommonRetrieval)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(CommonRetrieval);
		}
		if (PaidRetrieval)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(PaidRetrieval);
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
	public void MergeFrom(ProPlayerLostRewardRetrievalInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TriggerTime != 0L)
			{
				TriggerTime = _1.TriggerTime;
			}
			if (_1.LostDayCount != 0)
			{
				LostDayCount = _1.LostDayCount;
			}
			if (_1.CommonRetrieval)
			{
				CommonRetrieval = _1.CommonRetrieval;
			}
			if (_1.PaidRetrieval)
			{
				PaidRetrieval = _1.PaidRetrieval;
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
				TriggerTime = _1.ReadInt64();
				break;
			case 16u:
				LostDayCount = _1.ReadInt32();
				break;
			case 24u:
				CommonRetrieval = _1.ReadBool();
				break;
			case 32u:
				PaidRetrieval = _1.ReadBool();
				break;
			}
		}
	}
}
