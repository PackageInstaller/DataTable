using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProWordsAuspiciousInfo : IMessage<ProWordsAuspiciousInfo>, IMessage, IEquatable<ProWordsAuspiciousInfo>, IDeepCloneable<ProWordsAuspiciousInfo>
{
	private static readonly MessageParser<ProWordsAuspiciousInfo> _parser = new MessageParser<ProWordsAuspiciousInfo>(() => new ProWordsAuspiciousInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int WordId2CountMapFieldNumber = 2;

	private static readonly MapField<int, int>.Codec _map_WordId2CountMap_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<int, int> WordId2CountMap_ = new MapField<int, int>();

	public const int ProcessingCoupletsInfoFieldNumber = 3;

	private ProCoupletsInfo ProcessingCoupletsInfo_;

	public const int CompletedCoupletsListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CompletedCoupletsList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CompletedCoupletsList_ = new RepeatedField<int>();

	public const int Friend4PlayerGiveWordListFieldNumber = 5;

	private static readonly FieldCodec<string> _repeated_Friend4PlayerGiveWordList_codec = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> Friend4PlayerGiveWordList_ = new RepeatedField<string>();

	public const int WordConfirmCountFieldNumber = 6;

	private int WordConfirmCount_;

	public const int ReceiveWordFromSystemListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_ReceiveWordFromSystemList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> ReceiveWordFromSystemList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProWordsAuspiciousInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(228);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> WordId2CountMap => WordId2CountMap_;

	[DebuggerNonUserCode]
	public ProCoupletsInfo ProcessingCoupletsInfo
	{
		get
		{
			return ProcessingCoupletsInfo_;
		}
		set
		{
			ProcessingCoupletsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedCoupletsList => CompletedCoupletsList_;

	[DebuggerNonUserCode]
	public RepeatedField<string> Friend4PlayerGiveWordList => Friend4PlayerGiveWordList_;

	[DebuggerNonUserCode]
	public int WordConfirmCount
	{
		get
		{
			return WordConfirmCount_;
		}
		set
		{
			WordConfirmCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ReceiveWordFromSystemList => ReceiveWordFromSystemList_;

	[DebuggerNonUserCode]
	public ProWordsAuspiciousInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProWordsAuspiciousInfo(ProWordsAuspiciousInfo p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		WordId2CountMap_ = p1.WordId2CountMap_.Clone();
		ProcessingCoupletsInfo_ = ((p1.ProcessingCoupletsInfo_ != null) ? p1.ProcessingCoupletsInfo_.Clone() : null);
		CompletedCoupletsList_ = p1.CompletedCoupletsList_.Clone();
		Friend4PlayerGiveWordList_ = p1.Friend4PlayerGiveWordList_.Clone();
		WordConfirmCount_ = p1.WordConfirmCount_;
		ReceiveWordFromSystemList_ = p1.ReceiveWordFromSystemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProWordsAuspiciousInfo Clone()
	{
		return new ProWordsAuspiciousInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProWordsAuspiciousInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProWordsAuspiciousInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (!WordId2CountMap.Equals(p1.WordId2CountMap))
		{
			return false;
		}
		if (!object.Equals(ProcessingCoupletsInfo, p1.ProcessingCoupletsInfo))
		{
			return false;
		}
		if (!CompletedCoupletsList_.Equals(p1.CompletedCoupletsList_))
		{
			return false;
		}
		if (!Friend4PlayerGiveWordList_.Equals(p1.Friend4PlayerGiveWordList_))
		{
			return false;
		}
		if (WordConfirmCount != p1.WordConfirmCount)
		{
			return false;
		}
		if (!ReceiveWordFromSystemList_.Equals(p1.ReceiveWordFromSystemList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= WordId2CountMap.GetHashCode();
		if (ProcessingCoupletsInfo_ != null)
		{
			num ^= ProcessingCoupletsInfo.GetHashCode();
		}
		num ^= CompletedCoupletsList_.GetHashCode();
		num ^= Friend4PlayerGiveWordList_.GetHashCode();
		if (WordConfirmCount != 0)
		{
			num ^= WordConfirmCount.GetHashCode();
		}
		num ^= ReceiveWordFromSystemList_.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		WordId2CountMap_.WriteTo(p1, _map_WordId2CountMap_codec);
		if (ProcessingCoupletsInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(ProcessingCoupletsInfo);
		}
		CompletedCoupletsList_.WriteTo(p1, _repeated_CompletedCoupletsList_codec);
		Friend4PlayerGiveWordList_.WriteTo(p1, _repeated_Friend4PlayerGiveWordList_codec);
		if (WordConfirmCount != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(WordConfirmCount);
		}
		ReceiveWordFromSystemList_.WriteTo(p1, _repeated_ReceiveWordFromSystemList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += WordId2CountMap_.CalculateSize(_map_WordId2CountMap_codec);
		if (ProcessingCoupletsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ProcessingCoupletsInfo);
		}
		num += CompletedCoupletsList_.CalculateSize(_repeated_CompletedCoupletsList_codec);
		num += Friend4PlayerGiveWordList_.CalculateSize(_repeated_Friend4PlayerGiveWordList_codec);
		if (WordConfirmCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WordConfirmCount);
		}
		num += ReceiveWordFromSystemList_.CalculateSize(_repeated_ReceiveWordFromSystemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProWordsAuspiciousInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		WordId2CountMap_.Add(p1.WordId2CountMap_);
		if (p1.ProcessingCoupletsInfo_ != null)
		{
			if (ProcessingCoupletsInfo_ == null)
			{
				ProcessingCoupletsInfo_ = new ProCoupletsInfo();
			}
			ProcessingCoupletsInfo.MergeFrom(p1.ProcessingCoupletsInfo);
		}
		CompletedCoupletsList_.Add(p1.CompletedCoupletsList_);
		Friend4PlayerGiveWordList_.Add(p1.Friend4PlayerGiveWordList_);
		if (p1.WordConfirmCount != 0)
		{
			WordConfirmCount = p1.WordConfirmCount;
		}
		ReceiveWordFromSystemList_.Add(p1.ReceiveWordFromSystemList_);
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
				ActivityId = p1.ReadInt32();
				break;
			case 18u:
				WordId2CountMap_.AddEntriesFrom(p1, _map_WordId2CountMap_codec);
				break;
			case 26u:
				if (ProcessingCoupletsInfo_ == null)
				{
					ProcessingCoupletsInfo_ = new ProCoupletsInfo();
				}
				p1.ReadMessage(ProcessingCoupletsInfo_);
				break;
			case 32u:
			case 34u:
				CompletedCoupletsList_.AddEntriesFrom(p1, _repeated_CompletedCoupletsList_codec);
				break;
			case 42u:
				Friend4PlayerGiveWordList_.AddEntriesFrom(p1, _repeated_Friend4PlayerGiveWordList_codec);
				break;
			case 48u:
				WordConfirmCount = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				ReceiveWordFromSystemList_.AddEntriesFrom(p1, _repeated_ReceiveWordFromSystemList_codec);
				break;
			}
		}
	}
}
