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
	public ProGuildMemberDSInfo(ProGuildMemberDSInfo p1)
		: this()
	{
		MembersInfo_ = p1.MembersInfo_.Clone();
		ApplyUsers_ = p1.ApplyUsers_.Clone();
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildMemberDSInfo Clone()
	{
		return new ProGuildMemberDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildMemberDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildMemberDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!MembersInfo_.Equals(p1.MembersInfo_))
		{
			return false;
		}
		if (!ApplyUsers_.Equals(p1.ApplyUsers_))
		{
			return false;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		MembersInfo_.WriteTo(p1, _repeated_MembersInfo_codec);
		ApplyUsers_.WriteTo(p1, _repeated_ApplyUsers_codec);
		if (Version != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Version);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProGuildMemberDSInfo p1)
	{
		if (p1 != null)
		{
			MembersInfo_.Add(p1.MembersInfo_);
			ApplyUsers_.Add(p1.ApplyUsers_);
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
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
			case 10u:
				MembersInfo_.AddEntriesFrom(p1, _repeated_MembersInfo_codec);
				break;
			case 18u:
				ApplyUsers_.AddEntriesFrom(p1, _repeated_ApplyUsers_codec);
				break;
			case 24u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
