using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CharCommentReq : IMessage<CharCommentReq>, IMessage, IEquatable<CharCommentReq>, IDeepCloneable<CharCommentReq>
{
	private static readonly MessageParser<CharCommentReq> _parser = new MessageParser<CharCommentReq>(() => new CharCommentReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int ContentFieldNumber = 2;

	private string Content_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CharCommentReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommentProtocolReflection.Descriptor.MessageTypes.get_Item(2);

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
	public string Content
	{
		get
		{
			return Content_;
		}
		set
		{
			Content_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CharCommentReq()
	{
	}

	[DebuggerNonUserCode]
	public CharCommentReq(CharCommentReq _1)
		: this()
	{
		CharId_ = _1.CharId_;
		Content_ = _1.Content_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CharCommentReq Clone()
	{
		return new CharCommentReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CharCommentReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(CharCommentReq _1)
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
		if (Content != _1.Content)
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
		if (Content.Length != 0)
		{
			num ^= Content.GetHashCode();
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
		if (Content.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Content);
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
		if (Content.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Content);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CharCommentReq _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.Content.Length != 0)
			{
				Content = _1.Content;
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
			case 18u:
				Content = _1.ReadString();
				break;
			}
		}
	}
}
