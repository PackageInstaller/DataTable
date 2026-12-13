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
	public ProUserSocialRelationInfo(ProUserSocialRelationInfo _1)
		: this()
	{
		Flag_ = _1.Flag_;
		Friends_ = _1.Friends_.Clone();
		Blacklist_ = _1.Blacklist_.Clone();
		Invited_ = _1.Invited_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProUserSocialRelationInfo Clone()
	{
		return new ProUserSocialRelationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProUserSocialRelationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProUserSocialRelationInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Flag != _1.Flag)
		{
			return false;
		}
		if (!Friends_.Equals(_1.Friends_))
		{
			return false;
		}
		if (!Blacklist_.Equals(_1.Blacklist_))
		{
			return false;
		}
		if (!Invited_.Equals(_1.Invited_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Flag != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Flag);
		}
		Friends_.WriteTo(_1, _repeated_Friends_codec);
		Blacklist_.WriteTo(_1, _repeated_Blacklist_codec);
		Invited_.WriteTo(_1, _repeated_Invited_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProUserSocialRelationInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Flag != 0)
			{
				Flag = _1.Flag;
			}
			Friends_.Add(_1.Friends_);
			Blacklist_.Add(_1.Blacklist_);
			Invited_.Add(_1.Invited_);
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
				Flag = _1.ReadInt32();
				break;
			case 18u:
				Friends_.AddEntriesFrom(_1, _repeated_Friends_codec);
				break;
			case 26u:
				Blacklist_.AddEntriesFrom(_1, _repeated_Blacklist_codec);
				break;
			case 34u:
				Invited_.AddEntriesFrom(_1, _repeated_Invited_codec);
				break;
			}
		}
	}
}
