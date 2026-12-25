using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTianDiJourneyMilestoneRankQueryItem : IMessage<ProTianDiJourneyMilestoneRankQueryItem>, IMessage, IEquatable<ProTianDiJourneyMilestoneRankQueryItem>, IDeepCloneable<ProTianDiJourneyMilestoneRankQueryItem>
{
	private static readonly MessageParser<ProTianDiJourneyMilestoneRankQueryItem> _parser = new MessageParser<ProTianDiJourneyMilestoneRankQueryItem>(() => new ProTianDiJourneyMilestoneRankQueryItem());

	private UnknownFieldSet _unknownFields;

	public const int RankingListTypeFieldNumber = 1;

	private int RankingListType_;

	public const int KeyListFieldNumber = 2;

	private int KeyList_;

	public const int RetListFieldNumber = 3;

	private int RetList_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTianDiJourneyMilestoneRankQueryItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TianDiJourneyReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int KeyList
	{
		get
		{
			return KeyList_;
		}
		set
		{
			KeyList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RetList
	{
		get
		{
			return RetList_;
		}
		set
		{
			RetList_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneRankQueryItem()
	{
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneRankQueryItem(ProTianDiJourneyMilestoneRankQueryItem p1)
		: this()
	{
		RankingListType_ = p1.RankingListType_;
		KeyList_ = p1.KeyList_;
		RetList_ = p1.RetList_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneRankQueryItem Clone()
	{
		return new ProTianDiJourneyMilestoneRankQueryItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTianDiJourneyMilestoneRankQueryItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneRankQueryItem p1)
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
		if (KeyList != p1.KeyList)
		{
			return false;
		}
		if (RetList != p1.RetList)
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
		if (KeyList != 0)
		{
			num ^= KeyList.GetHashCode();
		}
		if (RetList != 0)
		{
			num ^= RetList.GetHashCode();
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
		if (KeyList != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(KeyList);
		}
		if (RetList != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RetList);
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
		if (KeyList != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KeyList);
		}
		if (RetList != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RetList);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTianDiJourneyMilestoneRankQueryItem p1)
	{
		if (p1 != null)
		{
			if (p1.RankingListType != 0)
			{
				RankingListType = p1.RankingListType;
			}
			if (p1.KeyList != 0)
			{
				KeyList = p1.KeyList;
			}
			if (p1.RetList != 0)
			{
				RetList = p1.RetList;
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
				KeyList = p1.ReadInt32();
				break;
			case 24u:
				RetList = p1.ReadInt32();
				break;
			}
		}
	}
}
