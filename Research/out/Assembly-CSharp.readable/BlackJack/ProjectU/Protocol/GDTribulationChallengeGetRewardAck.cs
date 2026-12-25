using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationChallengeGetRewardAck : IMessage<GDTribulationChallengeGetRewardAck>, IMessage, IEquatable<GDTribulationChallengeGetRewardAck>, IDeepCloneable<GDTribulationChallengeGetRewardAck>
{
	private static readonly MessageParser<GDTribulationChallengeGetRewardAck> _parser = new MessageParser<GDTribulationChallengeGetRewardAck>(() => new GDTribulationChallengeGetRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RewardIndexFieldNumber = 2;

	private int RewardIndex_;

	public const int RewardItemsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_RewardItems_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> RewardItems_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationChallengeGetRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(34);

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
	public int RewardIndex
	{
		get
		{
			return RewardIndex_;
		}
		set
		{
			RewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> RewardItems => RewardItems_;

	[DebuggerNonUserCode]
	public GDTribulationChallengeGetRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationChallengeGetRewardAck(GDTribulationChallengeGetRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RewardIndex_ = p1.RewardIndex_;
		RewardItems_ = p1.RewardItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationChallengeGetRewardAck Clone()
	{
		return new GDTribulationChallengeGetRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationChallengeGetRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationChallengeGetRewardAck p1)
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
		if (RewardIndex != p1.RewardIndex)
		{
			return false;
		}
		if (!RewardItems_.Equals(p1.RewardItems_))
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
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
		}
		num ^= RewardItems_.GetHashCode();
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
		if (RewardIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RewardIndex);
		}
		RewardItems_.WriteTo(p1, _repeated_RewardItems_codec);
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
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		num += RewardItems_.CalculateSize(_repeated_RewardItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationChallengeGetRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.RewardIndex != 0)
			{
				RewardIndex = p1.RewardIndex;
			}
			RewardItems_.Add(p1.RewardItems_);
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
				RewardIndex = p1.ReadInt32();
				break;
			case 26u:
				RewardItems_.AddEntriesFrom(p1, _repeated_RewardItems_codec);
				break;
			}
		}
	}
}
