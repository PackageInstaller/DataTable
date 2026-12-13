using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCloudGalleryLevelInfo : IMessage<ProCloudGalleryLevelInfo>, IMessage, IEquatable<ProCloudGalleryLevelInfo>, IDeepCloneable<ProCloudGalleryLevelInfo>
{
	private static readonly MessageParser<ProCloudGalleryLevelInfo> _parser = new MessageParser<ProCloudGalleryLevelInfo>(() => new ProCloudGalleryLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int ObtainedScoreFieldNumber = 3;

	private int ObtainedScore_;

	public const int CompleteCharIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_CompleteCharIdList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> CompleteCharIdList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProCloudGalleryLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(387);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ObtainedScore
	{
		get
		{
			return ObtainedScore_;
		}
		set
		{
			ObtainedScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteCharIdList => CompleteCharIdList_;

	[DebuggerNonUserCode]
	public ProCloudGalleryLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryLevelInfo(ProCloudGalleryLevelInfo _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		ObtainedScore_ = _1.ObtainedScore_;
		CompleteCharIdList_ = _1.CompleteCharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryLevelInfo Clone()
	{
		return new ProCloudGalleryLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCloudGalleryLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCloudGalleryLevelInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (ObtainedScore != _1.ObtainedScore)
		{
			return false;
		}
		if (!CompleteCharIdList_.Equals(_1.CompleteCharIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (ObtainedScore != 0)
		{
			num ^= ObtainedScore.GetHashCode();
		}
		num ^= CompleteCharIdList_.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (ObtainedScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ObtainedScore);
		}
		CompleteCharIdList_.WriteTo(_1, _repeated_CompleteCharIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (ObtainedScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ObtainedScore);
		}
		num += CompleteCharIdList_.CalculateSize(_repeated_CompleteCharIdList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCloudGalleryLevelInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.ObtainedScore != 0)
			{
				ObtainedScore = _1.ObtainedScore;
			}
			CompleteCharIdList_.Add(_1.CompleteCharIdList_);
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
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				ObtainedScore = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CompleteCharIdList_.AddEntriesFrom(_1, _repeated_CompleteCharIdList_codec);
				break;
			}
		}
	}
}
