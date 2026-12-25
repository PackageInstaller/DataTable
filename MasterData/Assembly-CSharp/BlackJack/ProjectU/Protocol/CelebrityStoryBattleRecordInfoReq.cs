using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CelebrityStoryBattleRecordInfoReq : IMessage<CelebrityStoryBattleRecordInfoReq>, IMessage, IEquatable<CelebrityStoryBattleRecordInfoReq>, IDeepCloneable<CelebrityStoryBattleRecordInfoReq>
{
	private static readonly MessageParser<CelebrityStoryBattleRecordInfoReq> _parser = new MessageParser<CelebrityStoryBattleRecordInfoReq>(() => new CelebrityStoryBattleRecordInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int SubRankFieldNumber = 4;

	private int SubRank_;

	[DebuggerNonUserCode]
	public static MessageParser<CelebrityStoryBattleRecordInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CelebrityStoryReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public CelebrityStoryBattleRecordInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public CelebrityStoryBattleRecordInfoReq(CelebrityStoryBattleRecordInfoReq p1)
		: this()
	{
		UserId_ = p1.UserId_;
		EntryId_ = p1.EntryId_;
		SubRank_ = p1.SubRank_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryBattleRecordInfoReq Clone()
	{
		return new CelebrityStoryBattleRecordInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CelebrityStoryBattleRecordInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryBattleRecordInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CelebrityStoryBattleRecordInfoReq p1)
	{
		if (p1 != null)
		{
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
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				SubRank = p1.ReadInt32();
				break;
			}
		}
	}
}
