using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildMemberDSInfo : IMessage<ProGuildMemberDSInfo>, IMessage, IEquatable<ProGuildMemberDSInfo>, IDeepCloneable<ProGuildMemberDSInfo>
{
	private static readonly MessageParser<ProGuildMemberDSInfo> _parser = new MessageParser<ProGuildMemberDSInfo>(() => new ProGuildMemberDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int MembersInfoFieldNumber = 1;

	private static readonly FieldCodec<ProGuildMemberInfo> _repeated_MembersInfo_codec = FieldCodec.ForMessage(10u, ProGuildMemberInfo.Parser);

	private readonly RepeatedField<ProGuildMemberInfo> MembersInfo_ = new RepeatedField<ProGuildMemberInfo>();

	public const int ApplyUsersFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_ApplyUsers_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> ApplyUsers_ = new RepeatedField<string>();

	public const int VersionFieldNumber = 3;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildMemberDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildMemberInfo> MembersInfo => MembersInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<string> ApplyUsers => ApplyUsers_;

	[DebuggerNonUserCode]
	public int Version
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
	public ProGuildMemberDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildMemberDSInfo(ProGuildMemberDSInfo _1)
		: this()
	{
		MembersInfo_ = _1.MembersInfo_.Clone();
		ApplyUsers_ = _1.ApplyUsers_.Clone();
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMemberDSInfo Clone()
	{
		return new ProGuildMemberDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildMemberDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMemberDSInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!MembersInfo_.Equals(_1.MembersInfo_))
		{
			return false;
		}
		if (!ApplyUsers_.Equals(_1.ApplyUsers_))
		{
			return false;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MembersInfo_.GetHashCode();
		num ^= ApplyUsers_.GetHashCode();
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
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
		MembersInfo_.WriteTo(_1, _repeated_MembersInfo_codec);
		ApplyUsers_.WriteTo(_1, _repeated_ApplyUsers_codec);
		if (Version != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Version);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += MembersInfo_.CalculateSize(_repeated_MembersInfo_codec);
		num += ApplyUsers_.CalculateSize(_repeated_ApplyUsers_codec);
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildMemberDSInfo _1)
	{
		if (_1 != null)
		{
			MembersInfo_.Add(_1.MembersInfo_);
			ApplyUsers_.Add(_1.ApplyUsers_);
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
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
			case 10u:
				MembersInfo_.AddEntriesFrom(_1, _repeated_MembersInfo_codec);
				break;
			case 18u:
				ApplyUsers_.AddEntriesFrom(_1, _repeated_ApplyUsers_codec);
				break;
			case 24u:
				Version = _1.ReadInt32();
				break;
			}
		}
	}
}
