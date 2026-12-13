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
	public ProTurntableOperationalActivityInfo(ProTurntableOperationalActivityInfo _1)
		: this()
	{
		PoolId_ = _1.PoolId_;
		RewardIds_ = _1.RewardIds_.Clone();
		AccLotteryTimes_ = _1.AccLotteryTimes_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTurntableOperationalActivityInfo Clone()
	{
		return new ProTurntableOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTurntableOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTurntableOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolId != _1.PoolId)
		{
			return false;
		}
		if (!RewardIds_.Equals(_1.RewardIds_))
		{
			return false;
		}
		if (AccLotteryTimes != _1.AccLotteryTimes)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PoolId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PoolId);
		}
		RewardIds_.WriteTo(_1, _repeated_RewardIds_codec);
		if (AccLotteryTimes != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AccLotteryTimes);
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
	public void MergeFrom(ProTurntableOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PoolId != 0)
			{
				PoolId = _1.PoolId;
			}
			RewardIds_.Add(_1.RewardIds_);
			if (_1.AccLotteryTimes != 0)
			{
				AccLotteryTimes = _1.AccLotteryTimes;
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
				PoolId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				RewardIds_.AddEntriesFrom(_1, _repeated_RewardIds_codec);
				break;
			case 24u:
				AccLotteryTimes = _1.ReadInt32();
				break;
			}
		}
	}
}
