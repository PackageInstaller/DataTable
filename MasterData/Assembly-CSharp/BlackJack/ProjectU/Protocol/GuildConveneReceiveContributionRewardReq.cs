using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildConveneReceiveContributionRewardReq : IMessage<GuildConveneReceiveContributionRewardReq>, IMessage, IEquatable<GuildConveneReceiveContributionRewardReq>, IDeepCloneable<GuildConveneReceiveContributionRewardReq>
{
	private static readonly MessageParser<GuildConveneReceiveContributionRewardReq> _parser = new MessageParser<GuildConveneReceiveContributionRewardReq>(() => new GuildConveneReceiveContributionRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int RewardIndexFieldNumber = 1;

	private int RewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildConveneReceiveContributionRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(40);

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
	public GuildConveneReceiveContributionRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildConveneReceiveContributionRewardReq(GuildConveneReceiveContributionRewardReq _1)
		: this()
	{
		RewardIndex_ = _1.RewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildConveneReceiveContributionRewardReq Clone()
	{
		return new GuildConveneReceiveContributionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildConveneReceiveContributionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildConveneReceiveContributionRewardReq _1)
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
			_1.WriteRawTag(8);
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
	public void MergeFrom(GuildConveneReceiveContributionRewardReq _1)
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
			if (num != 8)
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
