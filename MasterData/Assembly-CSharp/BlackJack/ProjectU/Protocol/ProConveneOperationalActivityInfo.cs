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
	public ProConveneOperationalActivityInfo(ProConveneOperationalActivityInfo _1)
		: this()
	{
		ReceiveRewardIndexes_ = _1.ReceiveRewardIndexes_;
		PlayerContribution_ = _1.PlayerContribution_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProConveneOperationalActivityInfo Clone()
	{
		return new ProConveneOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProConveneOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProConveneOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ReceiveRewardIndexes != _1.ReceiveRewardIndexes)
		{
			return false;
		}
		if (PlayerContribution != _1.PlayerContribution)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ReceiveRewardIndexes != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ReceiveRewardIndexes);
		}
		if (PlayerContribution != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(PlayerContribution);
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
	public void MergeFrom(ProConveneOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ReceiveRewardIndexes != 0)
			{
				ReceiveRewardIndexes = _1.ReceiveRewardIndexes;
			}
			if (_1.PlayerContribution != 0)
			{
				PlayerContribution = _1.PlayerContribution;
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
				ReceiveRewardIndexes = _1.ReadInt32();
				break;
			case 16u:
				PlayerContribution = _1.ReadInt32();
				break;
			}
		}
	}
}
