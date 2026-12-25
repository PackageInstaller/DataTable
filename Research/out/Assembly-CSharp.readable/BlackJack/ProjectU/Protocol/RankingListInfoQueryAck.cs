using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RankingListInfoQueryAck : IMessage<RankingListInfoQueryAck>, IMessage, IEquatable<RankingListInfoQueryAck>, IDeepCloneable<RankingListInfoQueryAck>
{
	private static readonly MessageParser<RankingListInfoQueryAck> _parser = new MessageParser<RankingListInfoQueryAck>(() => new RankingListInfoQueryAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RankingListTypeFieldNumber = 2;

	private int RankingListType_;

	public const int P1FieldNumber = 3;

	private int P1_;

	public const int RankingListInfoFieldNumber = 4;

	private ProRankingListInfo RankingListInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<RankingListInfoQueryAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public ProRankingListInfo RankingListInfo
	{
		get
		{
			return RankingListInfo_;
		}
		set
		{
			RankingListInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RankingListInfoQueryAck()
	{
	}

	[DebuggerNonUserCode]
	public RankingListInfoQueryAck(RankingListInfoQueryAck p1)
		: this()
	{
		Result_ = p1.Result_;
		RankingListType_ = p1.RankingListType_;
		P1_ = p1.P1_;
		RankingListInfo_ = ((p1.RankingListInfo_ != null) ? p1.RankingListInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RankingListInfoQueryAck Clone()
	{
		return new RankingListInfoQueryAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RankingListInfoQueryAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RankingListInfoQueryAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (RankingListType != p1.RankingListType)
		{
			return false;
		}
		if (P1 != p1.P1)
		{
			return false;
		}
		if (!object.Equals(RankingListInfo, p1.RankingListInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RankingListType != 0)
		{
			num ^= RankingListType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (RankingListInfo_ != null)
		{
			num ^= RankingListInfo.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (RankingListType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RankingListType);
		}
		if (P1 != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(P1);
		}
		if (RankingListInfo_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(RankingListInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RankingListType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankingListType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (RankingListInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(RankingListInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RankingListInfoQueryAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.RankingListType != 0)
		{
			RankingListType = p1.RankingListType;
		}
		if (p1.P1 != 0)
		{
			P1 = p1.P1;
		}
		if (p1.RankingListInfo_ != null)
		{
			if (RankingListInfo_ == null)
			{
				RankingListInfo_ = new ProRankingListInfo();
			}
			RankingListInfo.MergeFrom(p1.RankingListInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				RankingListType = p1.ReadInt32();
				break;
			case 24u:
				P1 = p1.ReadInt32();
				break;
			case 34u:
				if (RankingListInfo_ == null)
				{
					RankingListInfo_ = new ProRankingListInfo();
				}
				p1.ReadMessage(RankingListInfo_);
				break;
			}
		}
	}
}
