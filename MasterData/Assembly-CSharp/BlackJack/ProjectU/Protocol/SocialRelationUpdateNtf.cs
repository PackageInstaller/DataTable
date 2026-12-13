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
	public SocialRelationUpdateNtf(SocialRelationUpdateNtf _1)
		: this()
	{
		SocialFlag_ = _1.SocialFlag_;
		AddOrDel_ = _1.AddOrDel_;
		Summary_ = _1.Summary_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SocialRelationUpdateNtf Clone()
	{
		return new SocialRelationUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SocialRelationUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SocialRelationUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SocialFlag != _1.SocialFlag)
		{
			return false;
		}
		if (AddOrDel != _1.AddOrDel)
		{
			return false;
		}
		if (!Summary_.Equals(_1.Summary_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (SocialFlag != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SocialFlag);
		}
		if (AddOrDel)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(AddOrDel);
		}
		Summary_.WriteTo(_1, _repeated_Summary_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(SocialRelationUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.SocialFlag != 0)
			{
				SocialFlag = _1.SocialFlag;
			}
			if (_1.AddOrDel)
			{
				AddOrDel = _1.AddOrDel;
			}
			Summary_.Add(_1.Summary_);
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
				SocialFlag = _1.ReadInt32();
				break;
			case 16u:
				AddOrDel = _1.ReadBool();
				break;
			case 26u:
				Summary_.AddEntriesFrom(_1, _repeated_Summary_codec);
				break;
			}
		}
	}
}
