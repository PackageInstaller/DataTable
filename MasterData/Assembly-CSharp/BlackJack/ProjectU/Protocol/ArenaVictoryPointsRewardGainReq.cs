using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaVictoryPointsRewardGainReq : IMessage<ArenaVictoryPointsRewardGainReq>, IMessage, IEquatable<ArenaVictoryPointsRewardGainReq>, IDeepCloneable<ArenaVictoryPointsRewardGainReq>
{
	private static readonly MessageParser<ArenaVictoryPointsRewardGainReq> _parser = new MessageParser<ArenaVictoryPointsRewardGainReq>(() => new ArenaVictoryPointsRewardGainReq());

	private UnknownFieldSet _unknownFields;

	public const int RewardIndexFieldNumber = 1;

	private int RewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaVictoryPointsRewardGainReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(13);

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
	public ArenaVictoryPointsRewardGainReq()
	{
	}

	[DebuggerNonUserCode]
	public ArenaVictoryPointsRewardGainReq(ArenaVictoryPointsRewardGainReq p1)
		: this()
	{
		RewardIndex_ = p1.RewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaVictoryPointsRewardGainReq Clone()
	{
		return new ArenaVictoryPointsRewardGainReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaVictoryPointsRewardGainReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaVictoryPointsRewardGainReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RewardIndex != p1.RewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (RewardIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RewardIndex);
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
	public void MergeFrom(ArenaVictoryPointsRewardGainReq p1)
	{
		if (p1 != null)
		{
			if (p1.RewardIndex != 0)
			{
				RewardIndex = p1.RewardIndex;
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
				RewardIndex = p1.ReadInt32();
			}
		}
	}
}
