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
	public CharCommentGetAck(CharCommentGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CommentType_ = p1.CommentType_;
		CharComment_ = ((p1.CharComment_ != null) ? p1.CharComment_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharCommentGetAck Clone()
	{
		return new CharCommentGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CharCommentGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharCommentGetAck p1)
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
		if (CommentType != p1.CommentType)
		{
			return false;
		}
		if (!object.Equals(CharComment, p1.CharComment))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CommentType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CommentType);
		}
		if (CharComment_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(CharComment);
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
	public void MergeFrom(CharCommentGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CommentType != 0)
		{
			CommentType = p1.CommentType;
		}
		if (p1.CharComment_ != null)
		{
			if (CharComment_ == null)
			{
				CharComment_ = new ProCharComment();
			}
			CharComment.MergeFrom(p1.CharComment);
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
			case 16u:
				CommentType = p1.ReadInt32();
				break;
			case 26u:
				if (CharComment_ == null)
				{
					CharComment_ = new ProCharComment();
				}
				p1.ReadMessage(CharComment_);
				break;
			}
		}
	}
}
