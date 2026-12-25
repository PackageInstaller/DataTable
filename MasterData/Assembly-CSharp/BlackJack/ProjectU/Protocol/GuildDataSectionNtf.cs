using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildDataSectionNtf : IMessage<GuildDataSectionNtf>, IMessage, IEquatable<GuildDataSectionNtf>, IDeepCloneable<GuildDataSectionNtf>
{
	private static readonly MessageParser<GuildDataSectionNtf> _parser = new MessageParser<GuildDataSectionNtf>(() => new GuildDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int GuildIdFieldNumber = 2;

	private ulong GuildId_;

	public const int CanJoinGuildTimeFieldNumber = 3;

	private long CanJoinGuildTime_;

	public const int IsKickOutFieldNumber = 4;

	private bool IsKickOut_;

	public const int InviteInfosFieldNumber = 5;

	private static readonly FieldCodec<ProGuildInviteInfo> _repeated_InviteInfos_codec = FieldCodec.ForMessage(42u, ProGuildInviteInfo.Parser);

	private readonly RepeatedField<ProGuildInviteInfo> InviteInfos_ = new RepeatedField<ProGuildInviteInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long CanJoinGuildTime
	{
		get
		{
			return CanJoinGuildTime_;
		}
		set
		{
			CanJoinGuildTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsKickOut
	{
		get
		{
			return IsKickOut_;
		}
		set
		{
			IsKickOut_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildInviteInfo> InviteInfos => InviteInfos_;

	[DebuggerNonUserCode]
	public GuildDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildDataSectionNtf(GuildDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		GuildId_ = p1.GuildId_;
		CanJoinGuildTime_ = p1.CanJoinGuildTime_;
		IsKickOut_ = p1.IsKickOut_;
		InviteInfos_ = p1.InviteInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildDataSectionNtf Clone()
	{
		return new GuildDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		if (CanJoinGuildTime != p1.CanJoinGuildTime)
		{
			return false;
		}
		if (IsKickOut != p1.IsKickOut)
		{
			return false;
		}
		if (!InviteInfos_.Equals(p1.InviteInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (CanJoinGuildTime != 0L)
		{
			num ^= CanJoinGuildTime.GetHashCode();
		}
		if (IsKickOut)
		{
			num ^= IsKickOut.GetHashCode();
		}
		num ^= InviteInfos_.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (GuildId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(GuildId);
		}
		if (CanJoinGuildTime != 0L)
		{
			p1.WriteRawTag(24);
			p1.WriteInt64(CanJoinGuildTime);
		}
		if (IsKickOut)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsKickOut);
		}
		InviteInfos_.WriteTo(p1, _repeated_InviteInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (CanJoinGuildTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CanJoinGuildTime);
		}
		if (IsKickOut)
		{
			num += 2;
		}
		num += InviteInfos_.CalculateSize(_repeated_InviteInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.GuildId != 0L)
			{
				GuildId = p1.GuildId;
			}
			if (p1.CanJoinGuildTime != 0L)
			{
				CanJoinGuildTime = p1.CanJoinGuildTime;
			}
			if (p1.IsKickOut)
			{
				IsKickOut = p1.IsKickOut;
			}
			InviteInfos_.Add(p1.InviteInfos_);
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
				Version = p1.ReadInt32();
				break;
			case 16u:
				GuildId = p1.ReadUInt64();
				break;
			case 24u:
				CanJoinGuildTime = p1.ReadInt64();
				break;
			case 32u:
				IsKickOut = p1.ReadBool();
				break;
			case 42u:
				InviteInfos_.AddEntriesFrom(p1, _repeated_InviteInfos_codec);
				break;
			}
		}
	}
}
