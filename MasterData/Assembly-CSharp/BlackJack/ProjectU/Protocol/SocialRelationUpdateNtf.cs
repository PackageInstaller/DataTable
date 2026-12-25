using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SocialRelationUpdateNtf : IMessage<SocialRelationUpdateNtf>, IMessage, IEquatable<SocialRelationUpdateNtf>, IDeepCloneable<SocialRelationUpdateNtf>
{
	private static readonly MessageParser<SocialRelationUpdateNtf> _parser = new MessageParser<SocialRelationUpdateNtf>(() => new SocialRelationUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int SocialFlagFieldNumber = 1;

	private int SocialFlag_;

	public const int AddOrDelFieldNumber = 2;

	private bool AddOrDel_;

	public const int SummaryFieldNumber = 3;

	private static readonly FieldCodec<ProUserSummary> _repeated_Summary_codec = FieldCodec.ForMessage(26u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Summary_ = new RepeatedField<ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<SocialRelationUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FriendReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SocialFlag
	{
		get
		{
			return SocialFlag_;
		}
		set
		{
			SocialFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AddOrDel
	{
		get
		{
			return AddOrDel_;
		}
		set
		{
			AddOrDel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Summary => Summary_;

	[DebuggerNonUserCode]
	public SocialRelationUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public SocialRelationUpdateNtf(SocialRelationUpdateNtf p1)
		: this()
	{
		SocialFlag_ = p1.SocialFlag_;
		AddOrDel_ = p1.AddOrDel_;
		Summary_ = p1.Summary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SocialRelationUpdateNtf Clone()
	{
		return new SocialRelationUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SocialRelationUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SocialRelationUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SocialFlag != p1.SocialFlag)
		{
			return false;
		}
		if (AddOrDel != p1.AddOrDel)
		{
			return false;
		}
		if (!Summary_.Equals(p1.Summary_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SocialFlag != 0)
		{
			num ^= SocialFlag.GetHashCode();
		}
		if (AddOrDel)
		{
			num ^= AddOrDel.GetHashCode();
		}
		num ^= Summary_.GetHashCode();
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
		if (SocialFlag != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SocialFlag);
		}
		if (AddOrDel)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(AddOrDel);
		}
		Summary_.WriteTo(p1, _repeated_Summary_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SocialFlag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SocialFlag);
		}
		if (AddOrDel)
		{
			num += 2;
		}
		num += Summary_.CalculateSize(_repeated_Summary_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SocialRelationUpdateNtf p1)
	{
		if (p1 != null)
		{
			if (p1.SocialFlag != 0)
			{
				SocialFlag = p1.SocialFlag;
			}
			if (p1.AddOrDel)
			{
				AddOrDel = p1.AddOrDel;
			}
			Summary_.Add(p1.Summary_);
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
				SocialFlag = p1.ReadInt32();
				break;
			case 16u:
				AddOrDel = p1.ReadBool();
				break;
			case 26u:
				Summary_.AddEntriesFrom(p1, _repeated_Summary_codec);
				break;
			}
		}
	}
}
