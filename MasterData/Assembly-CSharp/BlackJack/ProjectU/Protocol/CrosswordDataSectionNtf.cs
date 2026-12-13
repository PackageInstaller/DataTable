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
	public CrosswordDataSectionNtf(CrosswordDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		CrosswordAnswerIds_ = _1.CrosswordAnswerIds_.Clone();
		AnswerBestCount_ = _1.AnswerBestCount_;
		CompletedLevelIds_ = _1.CompletedLevelIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CrosswordDataSectionNtf Clone()
	{
		return new CrosswordDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CrosswordDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CrosswordDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!CrosswordAnswerIds_.Equals(_1.CrosswordAnswerIds_))
		{
			return false;
		}
		if (AnswerBestCount != _1.AnswerBestCount)
		{
			return false;
		}
		if (!CompletedLevelIds_.Equals(_1.CompletedLevelIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		CrosswordAnswerIds_.WriteTo(_1, _repeated_CrosswordAnswerIds_codec);
		if (AnswerBestCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(AnswerBestCount);
		}
		CompletedLevelIds_.WriteTo(_1, _repeated_CompletedLevelIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(CrosswordDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			CrosswordAnswerIds_.Add(_1.CrosswordAnswerIds_);
			if (_1.AnswerBestCount != 0)
			{
				AnswerBestCount = _1.AnswerBestCount;
			}
			CompletedLevelIds_.Add(_1.CompletedLevelIds_);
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
				Version = _1.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CrosswordAnswerIds_.AddEntriesFrom(_1, _repeated_CrosswordAnswerIds_codec);
				break;
			case 24u:
				AnswerBestCount = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CompletedLevelIds_.AddEntriesFrom(_1, _repeated_CompletedLevelIds_codec);
				break;
			}
		}
	}
}
