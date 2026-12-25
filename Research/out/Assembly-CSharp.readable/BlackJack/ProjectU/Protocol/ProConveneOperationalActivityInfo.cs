using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProConveneOperationalActivityInfo : IMessage<ProConveneOperationalActivityInfo>, IMessage, IEquatable<ProConveneOperationalActivityInfo>, IDeepCloneable<ProConveneOperationalActivityInfo>
{
	private static readonly MessageParser<ProConveneOperationalActivityInfo> _parser = new MessageParser<ProConveneOperationalActivityInfo>(() => new ProConveneOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ReceiveRewardIndexesFieldNumber = 1;

	private int ReceiveRewardIndexes_;

	public const int PlayerContributionFieldNumber = 2;

	private int PlayerContribution_;

	[DebuggerNonUserCode]
	public static MessageParser<ProConveneOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(162);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ReceiveRewardIndexes
	{
		get
		{
			return ReceiveRewardIndexes_;
		}
		set
		{
			ReceiveRewardIndexes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerContribution
	{
		get
		{
			return PlayerContribution_;
		}
		set
		{
			PlayerContribution_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProConveneOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProConveneOperationalActivityInfo(ProConveneOperationalActivityInfo p1)
		: this()
	{
		ReceiveRewardIndexes_ = p1.ReceiveRewardIndexes_;
		PlayerContribution_ = p1.PlayerContribution_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProConveneOperationalActivityInfo Clone()
	{
		return new ProConveneOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProConveneOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProConveneOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ReceiveRewardIndexes != p1.ReceiveRewardIndexes)
		{
			return false;
		}
		if (PlayerContribution != p1.PlayerContribution)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReceiveRewardIndexes != 0)
		{
			num ^= ReceiveRewardIndexes.GetHashCode();
		}
		if (PlayerContribution != 0)
		{
			num ^= PlayerContribution.GetHashCode();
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
		if (ReceiveRewardIndexes != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ReceiveRewardIndexes);
		}
		if (PlayerContribution != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PlayerContribution);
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
		if (ReceiveRewardIndexes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReceiveRewardIndexes);
		}
		if (PlayerContribution != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerContribution);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProConveneOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ReceiveRewardIndexes != 0)
			{
				ReceiveRewardIndexes = p1.ReceiveRewardIndexes;
			}
			if (p1.PlayerContribution != 0)
			{
				PlayerContribution = p1.PlayerContribution;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ReceiveRewardIndexes = p1.ReadInt32();
				break;
			case 16u:
				PlayerContribution = p1.ReadInt32();
				break;
			}
		}
	}
}
