using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetFundRewardReq : IMessage<GetFundRewardReq>, IMessage, IEquatable<GetFundRewardReq>, IDeepCloneable<GetFundRewardReq>
{
	private static readonly MessageParser<GetFundRewardReq> _parser = new MessageParser<GetFundRewardReq>(() => new GetFundRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RewardIdFieldNumber = 1;

	private int RewardId_;

	[DebuggerNonUserCode]
	public static MessageParser<GetFundRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FundReflection.Descriptor.MessageTypes.get_Item(0);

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
	public GetFundRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GetFundRewardReq(GetFundRewardReq _1)
		: this()
	{
		RewardId_ = _1.RewardId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetFundRewardReq Clone()
	{
		return new GetFundRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetFundRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetFundRewardReq _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetFundRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.RewardId != 0)
			{
				RewardId = _1.RewardId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				RewardId = _1.ReadInt32();
			}
		}
	}
}
