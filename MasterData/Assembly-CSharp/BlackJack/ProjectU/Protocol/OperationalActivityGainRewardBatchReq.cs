using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OperationalActivityGainRewardBatchReq : IMessage<OperationalActivityGainRewardBatchReq>, IMessage, IEquatable<OperationalActivityGainRewardBatchReq>, IDeepCloneable<OperationalActivityGainRewardBatchReq>
{
	private static readonly MessageParser<OperationalActivityGainRewardBatchReq> _parser = new MessageParser<OperationalActivityGainRewardBatchReq>(() => new OperationalActivityGainRewardBatchReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int RewardExtFieldNumber = 2;

	private static readonly FieldCodec<ProDictionary> _repeated_RewardExt_codec = FieldCodec.ForMessage(18u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> RewardExt_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<OperationalActivityGainRewardBatchReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<ProDictionary> RewardExt => RewardExt_;

	[DebuggerNonUserCode]
	public OperationalActivityGainRewardBatchReq()
	{
	}

	[DebuggerNonUserCode]
	public OperationalActivityGainRewardBatchReq(OperationalActivityGainRewardBatchReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		RewardExt_ = _1.RewardExt_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperationalActivityGainRewardBatchReq Clone()
	{
		return new OperationalActivityGainRewardBatchReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OperationalActivityGainRewardBatchReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperationalActivityGainRewardBatchReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!RewardExt_.Equals(_1.RewardExt_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		num ^= RewardExt_.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		RewardExt_.WriteTo(_1, _repeated_RewardExt_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		num += RewardExt_.CalculateSize(_repeated_RewardExt_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OperationalActivityGainRewardBatchReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			RewardExt_.Add(_1.RewardExt_);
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
				InstanceId = _1.ReadUInt64();
				break;
			case 18u:
				RewardExt_.AddEntriesFrom(_1, _repeated_RewardExt_codec);
				break;
			}
		}
	}
}
