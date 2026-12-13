using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaReceiveStarRewardAck : IMessage<UnrealSeaReceiveStarRewardAck>, IMessage, IEquatable<UnrealSeaReceiveStarRewardAck>, IDeepCloneable<UnrealSeaReceiveStarRewardAck>
{
	private static readonly MessageParser<UnrealSeaReceiveStarRewardAck> _parser = new MessageParser<UnrealSeaReceiveStarRewardAck>(() => new UnrealSeaReceiveStarRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int StarRewardTableIdFieldNumber = 2;

	private int StarRewardTableId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int ActivityIdFieldNumber = 4;

	private int ActivityId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaReceiveStarRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(7);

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
	public int StarRewardTableId
	{
		get
		{
			return StarRewardTableId_;
		}
		set
		{
			StarRewardTableId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaReceiveStarRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaReceiveStarRewardAck(UnrealSeaReceiveStarRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		StarRewardTableId_ = _1.StarRewardTableId_;
		Rewards_ = _1.Rewards_.Clone();
		ActivityId_ = _1.ActivityId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaReceiveStarRewardAck Clone()
	{
		return new UnrealSeaReceiveStarRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UnrealSeaReceiveStarRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaReceiveStarRewardAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (StarRewardTableId != _1.StarRewardTableId)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (StarRewardTableId != 0)
		{
			num ^= StarRewardTableId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (StarRewardTableId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(StarRewardTableId);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (ActivityId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(ActivityId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (StarRewardTableId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarRewardTableId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaReceiveStarRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.StarRewardTableId != 0)
			{
				StarRewardTableId = _1.StarRewardTableId;
			}
			Rewards_.Add(_1.Rewards_);
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				StarRewardTableId = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 32u:
				ActivityId = _1.ReadInt32();
				break;
			}
		}
	}
}
