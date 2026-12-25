using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProUserSocialRelationInfo : IMessage<ProUserSocialRelationInfo>, IMessage, IEquatable<ProUserSocialRelationInfo>, IDeepCloneable<ProUserSocialRelationInfo>
{
	private static readonly MessageParser<ProUserSocialRelationInfo> _parser = new MessageParser<ProUserSocialRelationInfo>(() => new ProUserSocialRelationInfo());

	private UnknownFieldSet _unknownFields;

	public const int FlagFieldNumber = 1;

	private int Flag_;

	public const int FriendsFieldNumber = 2;

	private static readonly FieldCodec<ProUserSummary> _repeated_Friends_codec = FieldCodec.ForMessage(18u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Friends_ = new RepeatedField<ProUserSummary>();

	public const int BlacklistFieldNumber = 3;

	private static readonly FieldCodec<ProUserSummary> _repeated_Blacklist_codec = FieldCodec.ForMessage(26u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Blacklist_ = new RepeatedField<ProUserSummary>();

	public const int InvitedFieldNumber = 4;

	private static readonly FieldCodec<ProUserSummary> _repeated_Invited_codec = FieldCodec.ForMessage(34u, ProUserSummary.Parser);

	private readonly RepeatedField<ProUserSummary> Invited_ = new RepeatedField<ProUserSummary>();

	[DebuggerNonUserCode]
	public static MessageParser<ProUserSocialRelationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(106);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Flag
	{
		get
		{
			return Flag_;
		}
		set
		{
			Flag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Friends => Friends_;

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Blacklist => Blacklist_;

	[DebuggerNonUserCode]
	public RepeatedField<ProUserSummary> Invited => Invited_;

	[DebuggerNonUserCode]
	public ProUserSocialRelationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProUserSocialRelationInfo(ProUserSocialRelationInfo p1)
		: this()
	{
		Flag_ = p1.Flag_;
		Friends_ = p1.Friends_.Clone();
		Blacklist_ = p1.Blacklist_.Clone();
		Invited_ = p1.Invited_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProUserSocialRelationInfo Clone()
	{
		return new ProUserSocialRelationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProUserSocialRelationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProUserSocialRelationInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Flag != p1.Flag)
		{
			return false;
		}
		if (!Friends_.Equals(p1.Friends_))
		{
			return false;
		}
		if (!Blacklist_.Equals(p1.Blacklist_))
		{
			return false;
		}
		if (!Invited_.Equals(p1.Invited_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Flag != 0)
		{
			num ^= Flag.GetHashCode();
		}
		num ^= Friends_.GetHashCode();
		num ^= Blacklist_.GetHashCode();
		num ^= Invited_.GetHashCode();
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
		if (Flag != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Flag);
		}
		Friends_.WriteTo(p1, _repeated_Friends_codec);
		Blacklist_.WriteTo(p1, _repeated_Blacklist_codec);
		Invited_.WriteTo(p1, _repeated_Invited_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Flag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Flag);
		}
		num += Friends_.CalculateSize(_repeated_Friends_codec);
		num += Blacklist_.CalculateSize(_repeated_Blacklist_codec);
		num += Invited_.CalculateSize(_repeated_Invited_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProUserSocialRelationInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Flag != 0)
			{
				Flag = p1.Flag;
			}
			Friends_.Add(p1.Friends_);
			Blacklist_.Add(p1.Blacklist_);
			Invited_.Add(p1.Invited_);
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
				Flag = p1.ReadInt32();
				break;
			case 18u:
				Friends_.AddEntriesFrom(p1, _repeated_Friends_codec);
				break;
			case 26u:
				Blacklist_.AddEntriesFrom(p1, _repeated_Blacklist_codec);
				break;
			case 34u:
				Invited_.AddEntriesFrom(p1, _repeated_Invited_codec);
				break;
			}
		}
	}
}
