using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameLikeCommentReq : IMessage<SimulationGameLikeCommentReq>, IMessage, IEquatable<SimulationGameLikeCommentReq>, IDeepCloneable<SimulationGameLikeCommentReq>
{
	private static readonly MessageParser<SimulationGameLikeCommentReq> _parser = new MessageParser<SimulationGameLikeCommentReq>(() => new SimulationGameLikeCommentReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int CommentIdFieldNumber = 2;

	private int CommentId_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameLikeCommentReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(8);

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
	public SimulationGameLikeCommentReq()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameLikeCommentReq(SimulationGameLikeCommentReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		CommentId_ = _1.CommentId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameLikeCommentReq Clone()
	{
		return new SimulationGameLikeCommentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SimulationGameLikeCommentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameLikeCommentReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (CommentId != _1.CommentId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (CommentId != 0)
		{
			num ^= CommentId.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (CommentId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CommentId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (CommentId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommentId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameLikeCommentReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.CommentId != 0)
			{
				CommentId = _1.CommentId;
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				CommentId = _1.ReadInt32();
				break;
			}
		}
	}
}
