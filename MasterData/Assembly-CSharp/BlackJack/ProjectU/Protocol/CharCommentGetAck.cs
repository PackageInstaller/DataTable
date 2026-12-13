using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharCommentGetAck : IMessage<CharCommentGetAck>, IMessage, IEquatable<CharCommentGetAck>, IDeepCloneable<CharCommentGetAck>
{
	private static readonly MessageParser<CharCommentGetAck> _parser = new MessageParser<CharCommentGetAck>(() => new CharCommentGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CommentTypeFieldNumber = 2;

	private int CommentType_;

	public const int CharCommentFieldNumber = 3;

	private ProCharComment CharComment_;

	[DebuggerNonUserCode]
	public static MessageParser<CharCommentGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommentProtocolReflection.Descriptor.MessageTypes.get_Item(1);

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
	public ProCharComment CharComment
	{
		get
		{
			return CharComment_;
		}
		set
		{
			CharComment_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CharCommentGetAck()
	{
	}

	[DebuggerNonUserCode]
	public CharCommentGetAck(CharCommentGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CommentType_ = _1.CommentType_;
		CharComment_ = ((_1.CharComment_ != null) ? _1.CharComment_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharCommentGetAck Clone()
	{
		return new CharCommentGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharCommentGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharCommentGetAck _1)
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
		if (CommentType != _1.CommentType)
		{
			return false;
		}
		if (!object.Equals(CharComment, _1.CharComment))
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
		if (CommentType != 0)
		{
			num ^= CommentType.GetHashCode();
		}
		if (CharComment_ != null)
		{
			num ^= CharComment.GetHashCode();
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
		if (CommentType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CommentType);
		}
		if (CharComment_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(CharComment);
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
		if (CommentType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommentType);
		}
		if (CharComment_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CharComment);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharCommentGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CommentType != 0)
		{
			CommentType = _1.CommentType;
		}
		if (_1.CharComment_ != null)
		{
			if (CharComment_ == null)
			{
				CharComment_ = new ProCharComment();
			}
			CharComment.MergeFrom(_1.CharComment);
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
			case 16u:
				CommentType = _1.ReadInt32();
				break;
			case 26u:
				if (CharComment_ == null)
				{
					CharComment_ = new ProCharComment();
				}
				_1.ReadMessage(CharComment_);
				break;
			}
		}
	}
}
