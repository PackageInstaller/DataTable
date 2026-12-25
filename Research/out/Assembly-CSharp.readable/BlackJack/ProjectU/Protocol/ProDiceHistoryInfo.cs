using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDiceHistoryInfo : IMessage<ProDiceHistoryInfo>, IMessage, IEquatable<ProDiceHistoryInfo>, IDeepCloneable<ProDiceHistoryInfo>
{
	private static readonly MessageParser<ProDiceHistoryInfo> _parser = new MessageParser<ProDiceHistoryInfo>(() => new ProDiceHistoryInfo());

	private UnknownFieldSet _unknownFields;

	public const int RewardIdFieldNumber = 1;

	private int RewardId_;

	public const int RewardCountFieldNumber = 2;

	private int RewardCount_;

	public const int RewardTimeFieldNumber = 3;

	private long RewardTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDiceHistoryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(213);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RewardId
	{
		get
		{
			return RewardId_;
		}
		set
		{
			RewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardCount
	{
		get
		{
			return RewardCount_;
		}
		set
		{
			RewardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RewardTime
	{
		get
		{
			return RewardTime_;
		}
		set
		{
			RewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDiceHistoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDiceHistoryInfo(ProDiceHistoryInfo p1)
		: this()
	{
		RewardId_ = p1.RewardId_;
		RewardCount_ = p1.RewardCount_;
		RewardTime_ = p1.RewardTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDiceHistoryInfo Clone()
	{
		return new ProDiceHistoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProDiceHistoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDiceHistoryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RewardId != p1.RewardId)
		{
			return false;
		}
		if (RewardCount != p1.RewardCount)
		{
			return false;
		}
		if (RewardTime != p1.RewardTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RewardId != 0)
		{
			num ^= RewardId.GetHashCode();
		}
		if (RewardCount != 0)
		{
			num ^= RewardCount.GetHashCode();
		}
		if (RewardTime != 0L)
		{
			num ^= RewardTime.GetHashCode();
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
		if (RewardId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RewardId);
		}
		if (RewardCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardCount);
		}
		if (RewardTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(RewardTime);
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
		if (RewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardId);
		}
		if (RewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardCount);
		}
		if (RewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDiceHistoryInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RewardId != 0)
			{
				RewardId = p1.RewardId;
			}
			if (p1.RewardCount != 0)
			{
				RewardCount = p1.RewardCount;
			}
			if (p1.RewardTime != 0L)
			{
				RewardTime = p1.RewardTime;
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
				RewardId = p1.ReadInt32();
				break;
			case 16u:
				RewardCount = p1.ReadInt32();
				break;
			case 24u:
				RewardTime = p1.ReadInt64();
				break;
			}
		}
	}
}
