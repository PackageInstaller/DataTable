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
	public ProTianDiJourneyMilestoneRankQueryItem(ProTianDiJourneyMilestoneRankQueryItem _1)
		: this()
	{
		RankingListType_ = _1.RankingListType_;
		KeyList_ = _1.KeyList_;
		RetList_ = _1.RetList_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTianDiJourneyMilestoneRankQueryItem Clone()
	{
		return new ProTianDiJourneyMilestoneRankQueryItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTianDiJourneyMilestoneRankQueryItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTianDiJourneyMilestoneRankQueryItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RankingListType != _1.RankingListType)
		{
			return false;
		}
		if (KeyList != _1.KeyList)
		{
			return false;
		}
		if (RetList != _1.RetList)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RankingListType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RankingListType);
		}
		if (KeyList != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(KeyList);
		}
		if (RetList != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RetList);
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
	public void MergeFrom(ProTianDiJourneyMilestoneRankQueryItem _1)
	{
		if (_1 != null)
		{
			if (_1.RankingListType != 0)
			{
				RankingListType = _1.RankingListType;
			}
			if (_1.KeyList != 0)
			{
				KeyList = _1.KeyList;
			}
			if (_1.RetList != 0)
			{
				RetList = _1.RetList;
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
				RankingListType = _1.ReadInt32();
				break;
			case 16u:
				KeyList = _1.ReadInt32();
				break;
			case 24u:
				RetList = _1.ReadInt32();
				break;
			}
		}
	}
}
