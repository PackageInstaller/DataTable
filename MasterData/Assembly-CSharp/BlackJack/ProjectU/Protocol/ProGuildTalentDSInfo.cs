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
	public ProGuildTalentDSInfo(ProGuildTalentDSInfo _1)
		: this()
	{
		GuildTalentInfo_ = _1.GuildTalentInfo_.Clone();
		RecommendedTalentID_ = _1.RecommendedTalentID_;
		Version_ = _1.Version_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildTalentDSInfo Clone()
	{
		return new ProGuildTalentDSInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildTalentDSInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildTalentDSInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!GuildTalentInfo_.Equals(_1.GuildTalentInfo_))
		{
			return false;
		}
		if (RecommendedTalentID != _1.RecommendedTalentID)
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
	public void WriteTo(CodedOutputStream _1)
	{
		GuildTalentInfo_.WriteTo(_1, _repeated_GuildTalentInfo_codec);
		if (RecommendedTalentID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RecommendedTalentID);
		}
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
	public void MergeFrom(ProGuildTalentDSInfo _1)
	{
		if (_1 != null)
		{
			GuildTalentInfo_.Add(_1.GuildTalentInfo_);
			if (_1.RecommendedTalentID != 0)
			{
				RecommendedTalentID = _1.RecommendedTalentID;
			}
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
				GuildTalentInfo_.AddEntriesFrom(_1, _repeated_GuildTalentInfo_codec);
				break;
			case 16u:
				RecommendedTalentID = _1.ReadInt32();
				break;
			case 24u:
				Version = _1.ReadInt32();
				break;
			}
		}
	}
}
