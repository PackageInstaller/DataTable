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
	public GetFundRewardReq(GetFundRewardReq p1)
		: this()
	{
		RewardId_ = p1.RewardId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetFundRewardReq Clone()
	{
		return new GetFundRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetFundRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetFundRewardReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetFundRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.RewardId != 0)
			{
				RewardId = p1.RewardId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				RewardId = p1.ReadInt32();
			}
		}
	}
}
