using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCliqueChallengeSMatchChallengeInfo : IMessage<ProCliqueChallengeSMatchChallengeInfo>, IMessage, IEquatable<ProCliqueChallengeSMatchChallengeInfo>, IDeepCloneable<ProCliqueChallengeSMatchChallengeInfo>
{
	private static readonly MessageParser<ProCliqueChallengeSMatchChallengeInfo> _parser = new MessageParser<ProCliqueChallengeSMatchChallengeInfo>(() => new ProCliqueChallengeSMatchChallengeInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChallengeRewardsFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_ChallengeRewards_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> ChallengeRewards_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCliqueChallengeSMatchChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CliqueChallengeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> ChallengeRewards => ChallengeRewards_;

	[DebuggerNonUserCode]
	public ProCliqueChallengeSMatchChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeSMatchChallengeInfo(ProCliqueChallengeSMatchChallengeInfo _1)
		: this()
	{
		ChallengeRewards_ = _1.ChallengeRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCliqueChallengeSMatchChallengeInfo Clone()
	{
		return new ProCliqueChallengeSMatchChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCliqueChallengeSMatchChallengeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCliqueChallengeSMatchChallengeInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!ChallengeRewards.Equals(_1.ChallengeRewards))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ChallengeRewards.GetHashCode();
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
		ChallengeRewards_.WriteTo(_1, _map_ChallengeRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += ChallengeRewards_.CalculateSize(_map_ChallengeRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCliqueChallengeSMatchChallengeInfo _1)
	{
		if (_1 != null)
		{
			ChallengeRewards_.Add(_1.ChallengeRewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ChallengeRewards_.AddEntriesFrom(_1, _map_ChallengeRewards_codec);
			}
		}
	}
}
