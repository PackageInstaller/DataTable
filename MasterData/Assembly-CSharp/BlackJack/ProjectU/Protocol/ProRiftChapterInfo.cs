using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRiftChapterInfo : IMessage<ProRiftChapterInfo>, IMessage, IEquatable<ProRiftChapterInfo>, IDeepCloneable<ProRiftChapterInfo>
{
	private static readonly MessageParser<ProRiftChapterInfo> _parser = new MessageParser<ProRiftChapterInfo>(() => new ProRiftChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int ChapterIdFieldNumber = 1;

	private int ChapterId_;

	public const int GainedRewardIndexesFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_GainedRewardIndexes_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> GainedRewardIndexes_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRiftChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(8);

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
	public RepeatedField<int> GainedRewardIndexes => GainedRewardIndexes_;

	[DebuggerNonUserCode]
	public ProRiftChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRiftChapterInfo(ProRiftChapterInfo _1)
		: this()
	{
		ChapterId_ = _1.ChapterId_;
		GainedRewardIndexes_ = _1.GainedRewardIndexes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftChapterInfo Clone()
	{
		return new ProRiftChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRiftChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftChapterInfo _1)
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
		if (!GainedRewardIndexes_.Equals(_1.GainedRewardIndexes_))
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
		num ^= GainedRewardIndexes_.GetHashCode();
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
		GainedRewardIndexes_.WriteTo(_1, _repeated_GainedRewardIndexes_codec);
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
		num += GainedRewardIndexes_.CalculateSize(_repeated_GainedRewardIndexes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRiftChapterInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ChapterId != 0)
			{
				ChapterId = _1.ChapterId;
			}
			GainedRewardIndexes_.Add(_1.GainedRewardIndexes_);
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
				ChapterId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				GainedRewardIndexes_.AddEntriesFrom(_1, _repeated_GainedRewardIndexes_codec);
				break;
			}
		}
	}
}
