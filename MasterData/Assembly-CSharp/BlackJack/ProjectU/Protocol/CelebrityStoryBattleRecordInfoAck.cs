using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CelebrityStoryBattleRecordInfoAck : IMessage<CelebrityStoryBattleRecordInfoAck>, IMessage, IEquatable<CelebrityStoryBattleRecordInfoAck>, IDeepCloneable<CelebrityStoryBattleRecordInfoAck>
{
	private static readonly MessageParser<CelebrityStoryBattleRecordInfoAck> _parser = new MessageParser<CelebrityStoryBattleRecordInfoAck>(() => new CelebrityStoryBattleRecordInfoAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int SubRankFieldNumber = 4;

	private int SubRank_;

	public const int CompletedInfoFieldNumber = 5;

	private ProCelebrityStoryBattleCompletedInfo CompletedInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<CelebrityStoryBattleRecordInfoAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(7);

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
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SubRank
	{
		get
		{
			return SubRank_;
		}
		set
		{
			SubRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCelebrityStoryBattleCompletedInfo CompletedInfo
	{
		get
		{
			return CompletedInfo_;
		}
		set
		{
			CompletedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CelebrityStoryBattleRecordInfoAck()
	{
	}

	[DebuggerNonUserCode]
	public CelebrityStoryBattleRecordInfoAck(CelebrityStoryBattleRecordInfoAck _1)
		: this()
	{
		Result_ = _1.Result_;
		UserId_ = _1.UserId_;
		EntryId_ = _1.EntryId_;
		SubRank_ = _1.SubRank_;
		CompletedInfo_ = ((_1.CompletedInfo_ != null) ? _1.CompletedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryBattleRecordInfoAck Clone()
	{
		return new CelebrityStoryBattleRecordInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CelebrityStoryBattleRecordInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryBattleRecordInfoAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (SubRank != _1.SubRank)
		{
			return false;
		}
		if (!object.Equals(CompletedInfo, _1.CompletedInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SubRank != 0)
		{
			num ^= SubRank.GetHashCode();
		}
		if (CompletedInfo_ != null)
		{
			num ^= CompletedInfo.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryId);
		}
		if (SubRank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SubRank);
		}
		if (CompletedInfo_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(CompletedInfo);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SubRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubRank);
		}
		if (CompletedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CompletedInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CelebrityStoryBattleRecordInfoAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.UserId.Length != 0)
		{
			UserId = _1.UserId;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.SubRank != 0)
		{
			SubRank = _1.SubRank;
		}
		if (_1.CompletedInfo_ != null)
		{
			if (CompletedInfo_ == null)
			{
				CompletedInfo_ = new ProCelebrityStoryBattleCompletedInfo();
			}
			CompletedInfo.MergeFrom(_1.CompletedInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Result = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				EntryId = _1.ReadInt32();
				break;
			case 32u:
				SubRank = _1.ReadInt32();
				break;
			case 42u:
				if (CompletedInfo_ == null)
				{
					CompletedInfo_ = new ProCelebrityStoryBattleCompletedInfo();
				}
				_1.ReadMessage(CompletedInfo_);
				break;
			}
		}
	}
}
