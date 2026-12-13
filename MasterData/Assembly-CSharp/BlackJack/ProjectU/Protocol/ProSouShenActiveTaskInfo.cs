using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSouShenActiveTaskInfo : IMessage<ProSouShenActiveTaskInfo>, IMessage, IEquatable<ProSouShenActiveTaskInfo>, IDeepCloneable<ProSouShenActiveTaskInfo>
{
	private static readonly MessageParser<ProSouShenActiveTaskInfo> _parser = new MessageParser<ProSouShenActiveTaskInfo>(() => new ProSouShenActiveTaskInfo());

	private UnknownFieldSet _unknownFields;

	public const int GetActiveTaskTimeFieldNumber = 1;

	private long GetActiveTaskTime_;

	public const int ActiveNumWhenGetRewardFieldNumber = 2;

	private int ActiveNumWhenGetReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProSouShenActiveTaskInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(376);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long GetActiveTaskTime
	{
		get
		{
			return GetActiveTaskTime_;
		}
		set
		{
			GetActiveTaskTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ActiveNumWhenGetReward
	{
		get
		{
			return ActiveNumWhenGetReward_;
		}
		set
		{
			ActiveNumWhenGetReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSouShenActiveTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSouShenActiveTaskInfo(ProSouShenActiveTaskInfo _1)
		: this()
	{
		GetActiveTaskTime_ = _1.GetActiveTaskTime_;
		ActiveNumWhenGetReward_ = _1.ActiveNumWhenGetReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSouShenActiveTaskInfo Clone()
	{
		return new ProSouShenActiveTaskInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSouShenActiveTaskInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSouShenActiveTaskInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GetActiveTaskTime != _1.GetActiveTaskTime)
		{
			return false;
		}
		if (ActiveNumWhenGetReward != _1.ActiveNumWhenGetReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GetActiveTaskTime != 0L)
		{
			num ^= GetActiveTaskTime.GetHashCode();
		}
		if (ActiveNumWhenGetReward != 0)
		{
			num ^= ActiveNumWhenGetReward.GetHashCode();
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
		if (GetActiveTaskTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(GetActiveTaskTime);
		}
		if (ActiveNumWhenGetReward != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActiveNumWhenGetReward);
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
		if (GetActiveTaskTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GetActiveTaskTime);
		}
		if (ActiveNumWhenGetReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveNumWhenGetReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSouShenActiveTaskInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GetActiveTaskTime != 0L)
			{
				GetActiveTaskTime = _1.GetActiveTaskTime;
			}
			if (_1.ActiveNumWhenGetReward != 0)
			{
				ActiveNumWhenGetReward = _1.ActiveNumWhenGetReward;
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
				GetActiveTaskTime = _1.ReadInt64();
				break;
			case 16u:
				ActiveNumWhenGetReward = _1.ReadInt32();
				break;
			}
		}
	}
}
