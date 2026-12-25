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
	public ProRiftReviewSectionInfo(ProRiftReviewSectionInfo p1)
		: this()
	{
		SectionId_ = p1.SectionId_;
		GetRewards_ = p1.GetRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftReviewSectionInfo Clone()
	{
		return new ProRiftReviewSectionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRiftReviewSectionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftReviewSectionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (!GetRewards_.Equals(p1.GetRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SectionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SectionId);
		}
		GetRewards_.WriteTo(p1, _repeated_GetRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProRiftReviewSectionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SectionId != 0)
			{
				SectionId = p1.SectionId;
			}
			GetRewards_.Add(p1.GetRewards_);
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
				SectionId = p1.ReadInt32();
				break;
			case 18u:
				GetRewards_.AddEntriesFrom(p1, _repeated_GetRewards_codec);
				break;
			}
		}
	}
}
