using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldAnecdoteRewardClaimAck : IMessage<MajorBattleFieldAnecdoteRewardClaimAck>, IMessage, IEquatable<MajorBattleFieldAnecdoteRewardClaimAck>, IDeepCloneable<MajorBattleFieldAnecdoteRewardClaimAck>
{
	private static readonly MessageParser<MajorBattleFieldAnecdoteRewardClaimAck> _parser = new MessageParser<MajorBattleFieldAnecdoteRewardClaimAck>(() => new MajorBattleFieldAnecdoteRewardClaimAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AnecdoteIdFieldNumber = 2;

	private int AnecdoteId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldAnecdoteRewardClaimAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(27);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AnecdoteId
	{
		get
		{
			return AnecdoteId_;
		}
		set
		{
			AnecdoteId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public MajorBattleFieldAnecdoteRewardClaimAck()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldAnecdoteRewardClaimAck(MajorBattleFieldAnecdoteRewardClaimAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AnecdoteId_ = p1.AnecdoteId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldAnecdoteRewardClaimAck Clone()
	{
		return new MajorBattleFieldAnecdoteRewardClaimAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldAnecdoteRewardClaimAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldAnecdoteRewardClaimAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (AnecdoteId != p1.AnecdoteId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (AnecdoteId != 0)
		{
			num ^= AnecdoteId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (AnecdoteId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AnecdoteId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (AnecdoteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AnecdoteId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldAnecdoteRewardClaimAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.AnecdoteId != 0)
			{
				AnecdoteId = p1.AnecdoteId;
			}
			Rewards_.Add(p1.Rewards_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				AnecdoteId = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
