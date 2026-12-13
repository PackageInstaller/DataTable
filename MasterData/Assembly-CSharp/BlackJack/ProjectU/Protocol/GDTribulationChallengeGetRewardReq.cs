using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationChallengeGetRewardReq : IMessage<GDTribulationChallengeGetRewardReq>, IMessage, IEquatable<GDTribulationChallengeGetRewardReq>, IDeepCloneable<GDTribulationChallengeGetRewardReq>
{
	private static readonly MessageParser<GDTribulationChallengeGetRewardReq> _parser = new MessageParser<GDTribulationChallengeGetRewardReq>(() => new GDTribulationChallengeGetRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RewardIndexFieldNumber = 2;

	private int RewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationChallengeGetRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public GDTribulationChallengeGetRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationChallengeGetRewardReq(GDTribulationChallengeGetRewardReq _1)
		: this()
	{
		RewardIndex_ = _1.RewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationChallengeGetRewardReq Clone()
	{
		return new GDTribulationChallengeGetRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GDTribulationChallengeGetRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationChallengeGetRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RewardIndex != _1.RewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RewardIndex != 0)
		{
			num ^= RewardIndex.GetHashCode();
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
		if (RewardIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RewardIndex);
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
		if (RewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationChallengeGetRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.RewardIndex != 0)
			{
				RewardIndex = _1.RewardIndex;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				RewardIndex = _1.ReadInt32();
			}
		}
	}
}
