using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameLikeCommentAck : IMessage<SimulationGameLikeCommentAck>, IMessage, IEquatable<SimulationGameLikeCommentAck>, IDeepCloneable<SimulationGameLikeCommentAck>
{
	private static readonly MessageParser<SimulationGameLikeCommentAck> _parser = new MessageParser<SimulationGameLikeCommentAck>(() => new SimulationGameLikeCommentAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int CommentIdFieldNumber = 3;

	private int CommentId_;

	public const int RewardInComeFieldNumber = 4;

	private int RewardInCome_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameLikeCommentAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int CommentId
	{
		get
		{
			return CommentId_;
		}
		set
		{
			CommentId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RewardInCome
	{
		get
		{
			return RewardInCome_;
		}
		set
		{
			RewardInCome_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SimulationGameLikeCommentAck()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameLikeCommentAck(SimulationGameLikeCommentAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		CommentId_ = p1.CommentId_;
		RewardInCome_ = p1.RewardInCome_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameLikeCommentAck Clone()
	{
		return new SimulationGameLikeCommentAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameLikeCommentAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameLikeCommentAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (CommentId != p1.CommentId)
		{
			return false;
		}
		if (RewardInCome != p1.RewardInCome)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CommentId != 0)
		{
			num ^= CommentId.GetHashCode();
		}
		if (RewardInCome != 0)
		{
			num ^= RewardInCome.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (CommentId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CommentId);
		}
		if (RewardInCome != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RewardInCome);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CommentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommentId);
		}
		if (RewardInCome != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardInCome);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameLikeCommentAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.CommentId != 0)
			{
				CommentId = p1.CommentId;
			}
			if (p1.RewardInCome != 0)
			{
				RewardInCome = p1.RewardInCome;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				CommentId = p1.ReadInt32();
				break;
			case 32u:
				RewardInCome = p1.ReadInt32();
				break;
			}
		}
	}
}
