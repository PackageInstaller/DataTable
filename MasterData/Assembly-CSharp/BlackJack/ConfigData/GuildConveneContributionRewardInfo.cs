using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class GuildConveneContributionRewardInfo : IMessage<GuildConveneContributionRewardInfo>, IMessage, IEquatable<GuildConveneContributionRewardInfo>, IDeepCloneable<GuildConveneContributionRewardInfo>
{
	private static readonly MessageParser<GuildConveneContributionRewardInfo> _parser = new MessageParser<GuildConveneContributionRewardInfo>(() => new GuildConveneContributionRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int ContributionFieldNumber = 1;

	private int Contribution_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<GuildConveneContributionRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(113);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Contribution
	{
		get
		{
			return Contribution_;
		}
		set
		{
			Contribution_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GuildConveneContributionRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public GuildConveneContributionRewardInfo(GuildConveneContributionRewardInfo _1)
		: this()
	{
		Contribution_ = _1.Contribution_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildConveneContributionRewardInfo Clone()
	{
		return new GuildConveneContributionRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildConveneContributionRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildConveneContributionRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Contribution != _1.Contribution)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Contribution != 0)
		{
			num ^= Contribution.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (Contribution != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Contribution);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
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
		if (Contribution != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Contribution);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildConveneContributionRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Contribution != 0)
			{
				Contribution = _1.Contribution;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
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
				Contribution = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
