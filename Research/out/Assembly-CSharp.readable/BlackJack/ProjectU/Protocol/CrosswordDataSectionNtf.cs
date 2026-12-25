using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CrosswordDataSectionNtf : IMessage<CrosswordDataSectionNtf>, IMessage, IEquatable<CrosswordDataSectionNtf>, IDeepCloneable<CrosswordDataSectionNtf>
{
	private static readonly MessageParser<CrosswordDataSectionNtf> _parser = new MessageParser<CrosswordDataSectionNtf>(() => new CrosswordDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CrosswordAnswerIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CrosswordAnswerIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CrosswordAnswerIds_ = new RepeatedField<int>();

	public const int AnswerBestCountFieldNumber = 3;

	private int AnswerBestCount_;

	public const int CompletedLevelIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CompletedLevelIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CompletedLevelIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<CrosswordDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(89);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CrosswordAnswerIds => CrosswordAnswerIds_;

	[DebuggerNonUserCode]
	public int AnswerBestCount
	{
		get
		{
			return AnswerBestCount_;
		}
		set
		{
			AnswerBestCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompletedLevelIds => CompletedLevelIds_;

	[DebuggerNonUserCode]
	public CrosswordDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CrosswordDataSectionNtf(CrosswordDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		CrosswordAnswerIds_ = p1.CrosswordAnswerIds_.Clone();
		AnswerBestCount_ = p1.AnswerBestCount_;
		CompletedLevelIds_ = p1.CompletedLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordDataSectionNtf Clone()
	{
		return new CrosswordDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CrosswordDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!CrosswordAnswerIds_.Equals(p1.CrosswordAnswerIds_))
		{
			return false;
		}
		if (AnswerBestCount != p1.AnswerBestCount)
		{
			return false;
		}
		if (!CompletedLevelIds_.Equals(p1.CompletedLevelIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= CrosswordAnswerIds_.GetHashCode();
		if (AnswerBestCount != 0)
		{
			num ^= AnswerBestCount.GetHashCode();
		}
		num ^= CompletedLevelIds_.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		CrosswordAnswerIds_.WriteTo(p1, _repeated_CrosswordAnswerIds_codec);
		if (AnswerBestCount != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AnswerBestCount);
		}
		CompletedLevelIds_.WriteTo(p1, _repeated_CompletedLevelIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += CrosswordAnswerIds_.CalculateSize(_repeated_CrosswordAnswerIds_codec);
		if (AnswerBestCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AnswerBestCount);
		}
		num += CompletedLevelIds_.CalculateSize(_repeated_CompletedLevelIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CrosswordDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			CrosswordAnswerIds_.Add(p1.CrosswordAnswerIds_);
			if (p1.AnswerBestCount != 0)
			{
				AnswerBestCount = p1.AnswerBestCount;
			}
			CompletedLevelIds_.Add(p1.CompletedLevelIds_);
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
				Version = p1.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CrosswordAnswerIds_.AddEntriesFrom(p1, _repeated_CrosswordAnswerIds_codec);
				break;
			case 24u:
				AnswerBestCount = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CompletedLevelIds_.AddEntriesFrom(p1, _repeated_CompletedLevelIds_codec);
				break;
			}
		}
	}
}
