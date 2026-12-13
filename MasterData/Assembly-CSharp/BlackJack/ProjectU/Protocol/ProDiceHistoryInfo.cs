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
	public ProDiceHistoryInfo(ProDiceHistoryInfo _1)
		: this()
	{
		RewardId_ = _1.RewardId_;
		RewardCount_ = _1.RewardCount_;
		RewardTime_ = _1.RewardTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDiceHistoryInfo Clone()
	{
		return new ProDiceHistoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDiceHistoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDiceHistoryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RewardId != _1.RewardId)
		{
			return false;
		}
		if (RewardCount != _1.RewardCount)
		{
			return false;
		}
		if (RewardTime != _1.RewardTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RewardId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RewardId);
		}
		if (RewardCount != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardCount);
		}
		if (RewardTime != 0L)
		{
			_1.WriteRawTag(24);
			_1.WriteInt64(RewardTime);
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
	public void MergeFrom(ProDiceHistoryInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RewardId != 0)
			{
				RewardId = _1.RewardId;
			}
			if (_1.RewardCount != 0)
			{
				RewardCount = _1.RewardCount;
			}
			if (_1.RewardTime != 0L)
			{
				RewardTime = _1.RewardTime;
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
				RewardId = _1.ReadInt32();
				break;
			case 16u:
				RewardCount = _1.ReadInt32();
				break;
			case 24u:
				RewardTime = _1.ReadInt64();
				break;
			}
		}
	}
}
