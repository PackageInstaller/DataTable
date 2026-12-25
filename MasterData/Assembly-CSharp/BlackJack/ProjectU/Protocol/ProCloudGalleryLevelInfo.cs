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
	public ProCloudGalleryLevelInfo(ProCloudGalleryLevelInfo p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		ObtainedScore_ = p1.ObtainedScore_;
		CompleteCharIdList_ = p1.CompleteCharIdList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCloudGalleryLevelInfo Clone()
	{
		return new ProCloudGalleryLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCloudGalleryLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCloudGalleryLevelInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (ObtainedScore != p1.ObtainedScore)
		{
			return false;
		}
		if (!CompleteCharIdList_.Equals(p1.CompleteCharIdList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (ObtainedScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ObtainedScore);
		}
		CompleteCharIdList_.WriteTo(p1, _repeated_CompleteCharIdList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProCloudGalleryLevelInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.ObtainedScore != 0)
			{
				ObtainedScore = p1.ObtainedScore;
			}
			CompleteCharIdList_.Add(p1.CompleteCharIdList_);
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
				LevelId = p1.ReadInt32();
				break;
			case 24u:
				ObtainedScore = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				CompleteCharIdList_.AddEntriesFrom(p1, _repeated_CompleteCharIdList_codec);
				break;
			}
		}
	}
}
