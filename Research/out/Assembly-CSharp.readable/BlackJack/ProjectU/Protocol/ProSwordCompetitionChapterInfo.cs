using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSwordCompetitionChapterInfo : IMessage<ProSwordCompetitionChapterInfo>, IMessage, IEquatable<ProSwordCompetitionChapterInfo>, IDeepCloneable<ProSwordCompetitionChapterInfo>
{
	private static readonly MessageParser<ProSwordCompetitionChapterInfo> _parser = new MessageParser<ProSwordCompetitionChapterInfo>(() => new ProSwordCompetitionChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	public const int FinishedPointIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FinishedPointIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FinishedPointIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSwordCompetitionChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(316);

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
	public RepeatedField<int> FinishedPointIds => FinishedPointIds_;

	[DebuggerNonUserCode]
	public ProSwordCompetitionChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSwordCompetitionChapterInfo(ProSwordCompetitionChapterInfo p1)
		: this()
	{
		ChapterId_ = p1.ChapterId_;
		FinishedPointIds_ = p1.FinishedPointIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSwordCompetitionChapterInfo Clone()
	{
		return new ProSwordCompetitionChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSwordCompetitionChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSwordCompetitionChapterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ChapterId != p1.ChapterId)
		{
			return false;
		}
		if (!FinishedPointIds_.Equals(p1.FinishedPointIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChapterId != 0)
		{
			num ^= ChapterId.GetHashCode();
		}
		num ^= FinishedPointIds_.GetHashCode();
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
		if (ChapterId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ChapterId);
		}
		FinishedPointIds_.WriteTo(p1, _repeated_FinishedPointIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
		num += FinishedPointIds_.CalculateSize(_repeated_FinishedPointIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSwordCompetitionChapterInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ChapterId != 0)
			{
				ChapterId = p1.ChapterId;
			}
			FinishedPointIds_.Add(p1.FinishedPointIds_);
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
				ChapterId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				FinishedPointIds_.AddEntriesFrom(p1, _repeated_FinishedPointIds_codec);
				break;
			}
		}
	}
}
