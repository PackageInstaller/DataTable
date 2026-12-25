using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeSparringMatchInfo : IMessage<ProCliqueChallengeSparringMatchInfo>, IMessage, IEquatable<ProCliqueChallengeSparringMatchInfo>, IDeepCloneable<ProCliqueChallengeSparringMatchInfo>
{
	private static readonly MessageParser<ProCliqueChallengeSparringMatchInfo> _parser = new MessageParser<ProCliqueChallengeSparringMatchInfo>(() => new ProCliqueChallengeSparringMatchInfo());

	private UnknownFieldSet _unknownFields;

	public const int RacingRewardIndexFieldNumber = 1;

	private int RacingRewardIndex_;

	public const int RacingPassTimeFieldNumber = 2;

	private long RacingPassTime_;

	public const int RacingFastPassInfoFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_RacingFastPassInfo_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> RacingFastPassInfo_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeSparringMatchInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RacingRewardIndex
	{
		get
		{
			return RacingRewardIndex_;
		}
		set
		{
			RacingRewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RacingPassTime
	{
		get
		{
			return RacingPassTime_;
		}
		set
		{
			RacingPassTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> RacingFastPassInfo => RacingFastPassInfo_;

	[DebuggerNonUserCode]
	public ProCliqueChallengeSparringMatchInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeSparringMatchInfo(ProCliqueChallengeSparringMatchInfo p1)
		: this()
	{
		RacingRewardIndex_ = p1.RacingRewardIndex_;
		RacingPassTime_ = p1.RacingPassTime_;
		RacingFastPassInfo_ = p1.RacingFastPassInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeSparringMatchInfo Clone()
	{
		return new ProCliqueChallengeSparringMatchInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCliqueChallengeSparringMatchInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeSparringMatchInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RacingRewardIndex != p1.RacingRewardIndex)
		{
			return false;
		}
		if (RacingPassTime != p1.RacingPassTime)
		{
			return false;
		}
		if (!RacingFastPassInfo.Equals(p1.RacingFastPassInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RacingRewardIndex != 0)
		{
			num ^= RacingRewardIndex.GetHashCode();
		}
		if (RacingPassTime != 0L)
		{
			num ^= RacingPassTime.GetHashCode();
		}
		num ^= RacingFastPassInfo.GetHashCode();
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
		if (RacingRewardIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RacingRewardIndex);
		}
		if (RacingPassTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(RacingPassTime);
		}
		RacingFastPassInfo_.WriteTo(p1, _map_RacingFastPassInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RacingRewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RacingRewardIndex);
		}
		if (RacingPassTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RacingPassTime);
		}
		num += RacingFastPassInfo_.CalculateSize(_map_RacingFastPassInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCliqueChallengeSparringMatchInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RacingRewardIndex != 0)
			{
				RacingRewardIndex = p1.RacingRewardIndex;
			}
			if (p1.RacingPassTime != 0L)
			{
				RacingPassTime = p1.RacingPassTime;
			}
			RacingFastPassInfo_.Add(p1.RacingFastPassInfo_);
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
				RacingRewardIndex = p1.ReadInt32();
				break;
			case 16u:
				RacingPassTime = p1.ReadInt64();
				break;
			case 26u:
				RacingFastPassInfo_.AddEntriesFrom(p1, _map_RacingFastPassInfo_codec);
				break;
			}
		}
	}
}
