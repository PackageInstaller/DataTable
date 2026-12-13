using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharCommentGetReq : IMessage<CharCommentGetReq>, IMessage, IEquatable<CharCommentGetReq>, IDeepCloneable<CharCommentGetReq>
{
	private static readonly MessageParser<CharCommentGetReq> _parser = new MessageParser<CharCommentGetReq>(() => new CharCommentGetReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int CommentTypeFieldNumber = 2;

	private int CommentType_;

	[DebuggerNonUserCode]
	public static MessageParser<CharCommentGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommentProtocolReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CommentType
	{
		get
		{
			return CommentType_;
		}
		set
		{
			CommentType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharCommentGetReq()
	{
	}

	[DebuggerNonUserCode]
	public CharCommentGetReq(CharCommentGetReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		CommentType_ = _1.CommentType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharCommentGetReq Clone()
	{
		return new CharCommentGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharCommentGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharCommentGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (CommentType != _1.CommentType)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (CommentType != 0)
		{
			num ^= CommentType.GetHashCode();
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
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (CommentType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CommentType);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (CommentType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommentType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharCommentGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.CommentType != 0)
			{
				CommentType = _1.CommentType;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				CommentType = _1.ReadInt32();
				break;
			}
		}
	}
}
