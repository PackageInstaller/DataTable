using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRiftReviewSectionInfo : IMessage<ProRiftReviewSectionInfo>, IMessage, IEquatable<ProRiftReviewSectionInfo>, IDeepCloneable<ProRiftReviewSectionInfo>
{
	private static readonly MessageParser<ProRiftReviewSectionInfo> _parser = new MessageParser<ProRiftReviewSectionInfo>(() => new ProRiftReviewSectionInfo());

	private UnknownFieldSet _unknownFields;

	public const int SectionIdFieldNumber = 1;

	private int SectionId_;

	public const int GetRewardsFieldNumber = 2;

	private static readonly FieldCodec<ProItemInfo> _repeated_GetRewards_codec = FieldCodec.ForMessage(18u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> GetRewards_ = new RepeatedField<ProItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRiftReviewSectionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(379);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> GetRewards => GetRewards_;

	[DebuggerNonUserCode]
	public ProRiftReviewSectionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRiftReviewSectionInfo(ProRiftReviewSectionInfo _1)
		: this()
	{
		SectionId_ = _1.SectionId_;
		GetRewards_ = _1.GetRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftReviewSectionInfo Clone()
	{
		return new ProRiftReviewSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRiftReviewSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftReviewSectionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (!GetRewards_.Equals(_1.GetRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		num ^= GetRewards_.GetHashCode();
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
		if (SectionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SectionId);
		}
		GetRewards_.WriteTo(_1, _repeated_GetRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		num += GetRewards_.CalculateSize(_repeated_GetRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRiftReviewSectionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
			}
			GetRewards_.Add(_1.GetRewards_);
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
				SectionId = _1.ReadInt32();
				break;
			case 18u:
				GetRewards_.AddEntriesFrom(_1, _repeated_GetRewards_codec);
				break;
			}
		}
	}
}
