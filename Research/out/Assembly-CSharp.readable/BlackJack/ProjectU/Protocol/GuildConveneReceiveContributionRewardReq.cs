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
	public GuildConveneReceiveContributionRewardReq(GuildConveneReceiveContributionRewardReq p1)
		: this()
	{
		RewardIndex_ = p1.RewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildConveneReceiveContributionRewardReq Clone()
	{
		return new GuildConveneReceiveContributionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildConveneReceiveContributionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildConveneReceiveContributionRewardReq p1)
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
	public void MergeFrom(GuildConveneReceiveContributionRewardReq p1)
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
