using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SwordCompetitionSelectChapterAck : IMessage<SwordCompetitionSelectChapterAck>, IMessage, IEquatable<SwordCompetitionSelectChapterAck>, IDeepCloneable<SwordCompetitionSelectChapterAck>
{
	private static readonly MessageParser<SwordCompetitionSelectChapterAck> _parser = new MessageParser<SwordCompetitionSelectChapterAck>(() => new SwordCompetitionSelectChapterAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ChapterIdFieldNumber = 2;

	private int ChapterId_;

	[DebuggerNonUserCode]
	public static MessageParser<SwordCompetitionSelectChapterAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SwordCompetitionReflection.Descriptor.MessageTypes.get_Item(1);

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
	public SwordCompetitionSelectChapterAck()
	{
	}

	[DebuggerNonUserCode]
	public SwordCompetitionSelectChapterAck(SwordCompetitionSelectChapterAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ChapterId_ = _1.ChapterId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionSelectChapterAck Clone()
	{
		return new SwordCompetitionSelectChapterAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SwordCompetitionSelectChapterAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionSelectChapterAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ChapterId != 0)
		{
			_1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(SwordCompetitionSelectChapterAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				ChapterId = _1.ReadInt32();
				break;
			}
		}
	}
}
