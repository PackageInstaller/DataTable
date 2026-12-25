using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildTalentDSInfo : IMessage<ProGuildTalentDSInfo>, IMessage, IEquatable<ProGuildTalentDSInfo>, IDeepCloneable<ProGuildTalentDSInfo>
{
	private static readonly MessageParser<ProGuildTalentDSInfo> _parser = new MessageParser<ProGuildTalentDSInfo>(() => new ProGuildTalentDSInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildTalentInfoFieldNumber = 1;

	private static readonly FieldCodec<ProGuildTalentStatusInfo> _repeated_GuildTalentInfo_codec = FieldCodec.ForMessage(10u, ProGuildTalentStatusInfo.Parser);

	private readonly RepeatedField<ProGuildTalentStatusInfo> GuildTalentInfo_ = new RepeatedField<ProGuildTalentStatusInfo>();

	public const int RecommendedTalentIDFieldNumber = 2;

	private int RecommendedTalentID_;

	public const int VersionFieldNumber = 3;

	private int Version_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildTalentDSInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildTalentStatusInfo> GuildTalentInfo => GuildTalentInfo_;

	[DebuggerNonUserCode]
	public int RecommendedTalentID
	{
		get
		{
			return RecommendedTalentID_;
		}
		set
		{
			RecommendedTalentID_ = value;
		}
	}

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
	public ProGuildTalentDSInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildTalentDSInfo(ProGuildTalentDSInfo p1)
		: this()
	{
		GuildTalentInfo_ = p1.GuildTalentInfo_.Clone();
		RecommendedTalentID_ = p1.RecommendedTalentID_;
		Version_ = p1.Version_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildTalentDSInfo Clone()
	{
		return new ProGuildTalentDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildTalentDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildTalentDSInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GuildTalentInfo_.Equals(p1.GuildTalentInfo_))
		{
			return false;
		}
		if (RecommendedTalentID != p1.RecommendedTalentID)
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
		num ^= GuildTalentInfo_.GetHashCode();
		if (RecommendedTalentID != 0)
		{
			num ^= RecommendedTalentID.GetHashCode();
		}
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
		GuildTalentInfo_.WriteTo(p1, _repeated_GuildTalentInfo_codec);
		if (RecommendedTalentID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(RecommendedTalentID);
		}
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
		num += GuildTalentInfo_.CalculateSize(_repeated_GuildTalentInfo_codec);
		if (RecommendedTalentID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommendedTalentID);
		}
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
	public void MergeFrom(ProGuildTalentDSInfo p1)
	{
		if (p1 != null)
		{
			GuildTalentInfo_.Add(p1.GuildTalentInfo_);
			if (p1.RecommendedTalentID != 0)
			{
				RecommendedTalentID = p1.RecommendedTalentID;
			}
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
				GuildTalentInfo_.AddEntriesFrom(p1, _repeated_GuildTalentInfo_codec);
				break;
			case 16u:
				RecommendedTalentID = p1.ReadInt32();
				break;
			case 24u:
				Version = p1.ReadInt32();
				break;
			}
		}
	}
}
