using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RankingListInfoQueryReq : IMessage<RankingListInfoQueryReq>, IMessage, IEquatable<RankingListInfoQueryReq>, IDeepCloneable<RankingListInfoQueryReq>
{
	private static readonly MessageParser<RankingListInfoQueryReq> _parser = new MessageParser<RankingListInfoQueryReq>(() => new RankingListInfoQueryReq());

	private UnknownFieldSet _unknownFields;

	public const int RankingListTypeFieldNumber = 1;

	private int RankingListType_;

	public const int P1FieldNumber = 2;

	private int P1_;

	[DebuggerNonUserCode]
	public static MessageParser<RankingListInfoQueryReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(30);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RankingListType
	{
		get
		{
			return RankingListType_;
		}
		set
		{
			RankingListType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankingListInfoQueryReq()
	{
	}

	[DebuggerNonUserCode]
	public RankingListInfoQueryReq(RankingListInfoQueryReq p1)
		: this()
	{
		RankingListType_ = p1.RankingListType_;
		P1_ = p1.P1_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankingListInfoQueryReq Clone()
	{
		return new RankingListInfoQueryReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RankingListInfoQueryReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankingListInfoQueryReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RankingListType != p1.RankingListType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RankingListType != 0)
		{
			num ^= RankingListType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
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
		if (RankingListType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RankingListType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(P1);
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
		if (RankingListType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankingListType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankingListInfoQueryReq p1)
	{
		if (p1 != null)
		{
			if (p1.RankingListType != 0)
			{
				RankingListType = p1.RankingListType;
			}
			if (p1.P1 != 0)
			{
				P1 = p1.P1;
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
				RankingListType = p1.ReadInt32();
				break;
			case 16u:
				P1 = p1.ReadInt32();
				break;
			}
		}
	}
}
