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
	public CelebrityStoryBattleRecordInfoAck(CelebrityStoryBattleRecordInfoAck p1)
		: this()
	{
		Result_ = p1.Result_;
		UserId_ = p1.UserId_;
		EntryId_ = p1.EntryId_;
		SubRank_ = p1.SubRank_;
		CompletedInfo_ = ((p1.CompletedInfo_ != null) ? p1.CompletedInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryBattleRecordInfoAck Clone()
	{
		return new CelebrityStoryBattleRecordInfoAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CelebrityStoryBattleRecordInfoAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryBattleRecordInfoAck p1)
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
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (SubRank != p1.SubRank)
		{
			return false;
		}
		if (!object.Equals(CompletedInfo, p1.CompletedInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (SubRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SubRank);
		}
		if (CompletedInfo_ != null)
		{
			p1.WriteRawTag(42);
			p1.WriteMessage(CompletedInfo);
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
	public void MergeFrom(CelebrityStoryBattleRecordInfoAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.UserId.Length != 0)
		{
			UserId = p1.UserId;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.SubRank != 0)
		{
			SubRank = p1.SubRank;
		}
		if (p1.CompletedInfo_ != null)
		{
			if (CompletedInfo_ == null)
			{
				CompletedInfo_ = new ProCelebrityStoryBattleCompletedInfo();
			}
			CompletedInfo.MergeFrom(p1.CompletedInfo);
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
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				SubRank = p1.ReadInt32();
				break;
			case 42u:
				if (CompletedInfo_ == null)
				{
					CompletedInfo_ = new ProCelebrityStoryBattleCompletedInfo();
				}
				p1.ReadMessage(CompletedInfo_);
				break;
			}
		}
	}
}
