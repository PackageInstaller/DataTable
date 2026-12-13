using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryReceiveScoreRewardAck : IMessage<CloudGalleryReceiveScoreRewardAck>, IMessage, IEquatable<CloudGalleryReceiveScoreRewardAck>, IDeepCloneable<CloudGalleryReceiveScoreRewardAck>
{
	private static readonly MessageParser<CloudGalleryReceiveScoreRewardAck> _parser = new MessageParser<CloudGalleryReceiveScoreRewardAck>(() => new CloudGalleryReceiveScoreRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetScoreRewardIdFieldNumber = 2;

	private int TargetScoreRewardId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryReceiveScoreRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CloudGalleryReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int TargetScoreRewardId
	{
		get
		{
			return TargetScoreRewardId_;
		}
		set
		{
			TargetScoreRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardAck(CloudGalleryReceiveScoreRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TargetScoreRewardId_ = _1.TargetScoreRewardId_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryReceiveScoreRewardAck Clone()
	{
		return new CloudGalleryReceiveScoreRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CloudGalleryReceiveScoreRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryReceiveScoreRewardAck _1)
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
		if (TargetScoreRewardId != _1.TargetScoreRewardId)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (TargetScoreRewardId != 0)
		{
			num ^= TargetScoreRewardId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (TargetScoreRewardId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TargetScoreRewardId);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		if (TargetScoreRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetScoreRewardId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryReceiveScoreRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.TargetScoreRewardId != 0)
			{
				TargetScoreRewardId = _1.TargetScoreRewardId;
			}
			Rewards_.Add(_1.Rewards_);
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
				TargetScoreRewardId = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
