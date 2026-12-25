using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCharComment : IMessage<ProCharComment>, IMessage, IEquatable<ProCharComment>, IDeepCloneable<ProCharComment>
{
	private static readonly MessageParser<ProCharComment> _parser = new MessageParser<ProCharComment>(() => new ProCharComment());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int CommentEntriesFieldNumber = 2;

	private static readonly FieldCodec<ProCharCommentEntry> _repeated_CommentEntries_codec = FieldCodec.ForMessage(18u, ProCharCommentEntry.Parser);

	private readonly RepeatedField<ProCharCommentEntry> CommentEntries_ = new RepeatedField<ProCharCommentEntry>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCharComment> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(141);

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
	public RepeatedField<ProCharCommentEntry> CommentEntries => CommentEntries_;

	[DebuggerNonUserCode]
	public ProCharComment()
	{
	}

	[DebuggerNonUserCode]
	public ProCharComment(ProCharComment p1)
		: this()
	{
		CharId_ = p1.CharId_;
		CommentEntries_ = p1.CommentEntries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharComment Clone()
	{
		return new ProCharComment(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCharComment);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharComment p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!CommentEntries_.Equals(p1.CommentEntries_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= CommentEntries_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		CommentEntries_.WriteTo(p1, _repeated_CommentEntries_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += CommentEntries_.CalculateSize(_repeated_CommentEntries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharComment p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			CommentEntries_.Add(p1.CommentEntries_);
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
				CharId = p1.ReadInt32();
				break;
			case 18u:
				CommentEntries_.AddEntriesFrom(p1, _repeated_CommentEntries_codec);
				break;
			}
		}
	}
}
