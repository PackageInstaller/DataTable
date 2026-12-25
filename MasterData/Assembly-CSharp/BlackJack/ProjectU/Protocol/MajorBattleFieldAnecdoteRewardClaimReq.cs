using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldAnecdoteRewardClaimReq : IMessage<MajorBattleFieldAnecdoteRewardClaimReq>, IMessage, IEquatable<MajorBattleFieldAnecdoteRewardClaimReq>, IDeepCloneable<MajorBattleFieldAnecdoteRewardClaimReq>
{
	private static readonly MessageParser<MajorBattleFieldAnecdoteRewardClaimReq> _parser = new MessageParser<MajorBattleFieldAnecdoteRewardClaimReq>(() => new MajorBattleFieldAnecdoteRewardClaimReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int AnecdoteIdFieldNumber = 2;

	private int AnecdoteId_;

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldAnecdoteRewardClaimReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int AnecdoteId
	{
		get
		{
			return AnecdoteId_;
		}
		set
		{
			AnecdoteId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldAnecdoteRewardClaimReq()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldAnecdoteRewardClaimReq(MajorBattleFieldAnecdoteRewardClaimReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		AnecdoteId_ = p1.AnecdoteId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldAnecdoteRewardClaimReq Clone()
	{
		return new MajorBattleFieldAnecdoteRewardClaimReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldAnecdoteRewardClaimReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldAnecdoteRewardClaimReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (AnecdoteId != p1.AnecdoteId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (AnecdoteId != 0)
		{
			num ^= AnecdoteId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (AnecdoteId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AnecdoteId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (AnecdoteId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AnecdoteId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldAnecdoteRewardClaimReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.AnecdoteId != 0)
			{
				AnecdoteId = p1.AnecdoteId;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				AnecdoteId = p1.ReadInt32();
				break;
			}
		}
	}
}
