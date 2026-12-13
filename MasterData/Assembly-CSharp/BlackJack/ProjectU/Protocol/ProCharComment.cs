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
	public ProCharComment(ProCharComment _1)
		: this()
	{
		CharId_ = _1.CharId_;
		CommentEntries_ = _1.CommentEntries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCharComment Clone()
	{
		return new ProCharComment(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCharComment);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCharComment _1)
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
		if (!CommentEntries_.Equals(_1.CommentEntries_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		CommentEntries_.WriteTo(_1, _repeated_CommentEntries_codec);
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
		num += CommentEntries_.CalculateSize(_repeated_CommentEntries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCharComment _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			CommentEntries_.Add(_1.CommentEntries_);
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
				CommentEntries_.AddEntriesFrom(_1, _repeated_CommentEntries_codec);
				break;
			}
		}
	}
}
