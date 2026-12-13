using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SwordCompetitionSelectChapterReq : IMessage<SwordCompetitionSelectChapterReq>, IMessage, IEquatable<SwordCompetitionSelectChapterReq>, IDeepCloneable<SwordCompetitionSelectChapterReq>
{
	private static readonly MessageParser<SwordCompetitionSelectChapterReq> _parser = new MessageParser<SwordCompetitionSelectChapterReq>(() => new SwordCompetitionSelectChapterReq());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	[DebuggerNonUserCode]
	public static MessageParser<SwordCompetitionSelectChapterReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SwordCompetitionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ChapterId
	{
		get
		{
			return ChapterId_;
		}
		set
		{
			ChapterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SwordCompetitionSelectChapterReq()
	{
	}

	[DebuggerNonUserCode]
	public SwordCompetitionSelectChapterReq(SwordCompetitionSelectChapterReq _1)
		: this()
	{
		ChapterId_ = _1.ChapterId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionSelectChapterReq Clone()
	{
		return new SwordCompetitionSelectChapterReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SwordCompetitionSelectChapterReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionSelectChapterReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ChapterId != _1.ChapterId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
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
		if (ChapterId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ChapterId);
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
		if (ChapterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChapterId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SwordCompetitionSelectChapterReq _1)
	{
		if (_1 != null)
		{
			if (_1.ChapterId != 0)
			{
				ChapterId = _1.ChapterId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ChapterId = _1.ReadInt32();
			}
		}
	}
}
