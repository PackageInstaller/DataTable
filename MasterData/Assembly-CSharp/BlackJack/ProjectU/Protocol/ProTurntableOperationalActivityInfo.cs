using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTurntableOperationalActivityInfo : IMessage<ProTurntableOperationalActivityInfo>, IMessage, IEquatable<ProTurntableOperationalActivityInfo>, IDeepCloneable<ProTurntableOperationalActivityInfo>
{
	private static readonly MessageParser<ProTurntableOperationalActivityInfo> _parser = new MessageParser<ProTurntableOperationalActivityInfo>(() => new ProTurntableOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int PoolIdFieldNumber = 1;

	private int PoolId_;

	public const int RewardIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_RewardIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> RewardIds_ = new RepeatedField<int>();

	public const int AccLotteryTimesFieldNumber = 3;

	private int AccLotteryTimes_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTurntableOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(149);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PoolId
	{
		get
		{
			return PoolId_;
		}
		set
		{
			PoolId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardIds => RewardIds_;

	[DebuggerNonUserCode]
	public int AccLotteryTimes
	{
		get
		{
			return AccLotteryTimes_;
		}
		set
		{
			AccLotteryTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTurntableOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTurntableOperationalActivityInfo(ProTurntableOperationalActivityInfo p1)
		: this()
	{
		PoolId_ = p1.PoolId_;
		RewardIds_ = p1.RewardIds_.Clone();
		AccLotteryTimes_ = p1.AccLotteryTimes_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTurntableOperationalActivityInfo Clone()
	{
		return new ProTurntableOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTurntableOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTurntableOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PoolId != p1.PoolId)
		{
			return false;
		}
		if (!RewardIds_.Equals(p1.RewardIds_))
		{
			return false;
		}
		if (AccLotteryTimes != p1.AccLotteryTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolId != 0)
		{
			num ^= PoolId.GetHashCode();
		}
		num ^= RewardIds_.GetHashCode();
		if (AccLotteryTimes != 0)
		{
			num ^= AccLotteryTimes.GetHashCode();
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
		if (PoolId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PoolId);
		}
		RewardIds_.WriteTo(p1, _repeated_RewardIds_codec);
		if (AccLotteryTimes != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AccLotteryTimes);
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
		if (PoolId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PoolId);
		}
		num += RewardIds_.CalculateSize(_repeated_RewardIds_codec);
		if (AccLotteryTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccLotteryTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTurntableOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PoolId != 0)
			{
				PoolId = p1.PoolId;
			}
			RewardIds_.Add(p1.RewardIds_);
			if (p1.AccLotteryTimes != 0)
			{
				AccLotteryTimes = p1.AccLotteryTimes;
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
				PoolId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				RewardIds_.AddEntriesFrom(p1, _repeated_RewardIds_codec);
				break;
			case 24u:
				AccLotteryTimes = p1.ReadInt32();
				break;
			}
		}
	}
}
