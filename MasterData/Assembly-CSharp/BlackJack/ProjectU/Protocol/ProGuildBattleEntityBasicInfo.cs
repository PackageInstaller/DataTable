using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGuildBattleEntityBasicInfo : IMessage<ProGuildBattleEntityBasicInfo>, IMessage, IEquatable<ProGuildBattleEntityBasicInfo>, IDeepCloneable<ProGuildBattleEntityBasicInfo>
{
	private static readonly MessageParser<ProGuildBattleEntityBasicInfo> _parser = new MessageParser<ProGuildBattleEntityBasicInfo>(() => new ProGuildBattleEntityBasicInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int GuildInfoFieldNumber = 2;

	private ProGuildSimpleInfo GuildInfo_;

	public const int GradeScoreFieldNumber = 3;

	private int GradeScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGuildBattleEntityBasicInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(244);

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
	public ProGuildSimpleInfo GuildInfo
	{
		get
		{
			return GuildInfo_;
		}
		set
		{
			GuildInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GradeScore
	{
		get
		{
			return GradeScore_;
		}
		set
		{
			GradeScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBasicInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBasicInfo(ProGuildBattleEntityBasicInfo p1)
		: this()
	{
		Version_ = p1.Version_;
		GuildInfo_ = ((p1.GuildInfo_ != null) ? p1.GuildInfo_.Clone() : null);
		GradeScore_ = p1.GradeScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBasicInfo Clone()
	{
		return new ProGuildBattleEntityBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGuildBattleEntityBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityBasicInfo p1)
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
		if (!object.Equals(GuildInfo, p1.GuildInfo))
		{
			return false;
		}
		if (GradeScore != p1.GradeScore)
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
		if (GuildInfo_ != null)
		{
			num ^= GuildInfo.GetHashCode();
		}
		if (GradeScore != 0)
		{
			num ^= GradeScore.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Version);
		}
		if (GuildInfo_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(GuildInfo);
		}
		if (GradeScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GradeScore);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (GuildInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GuildInfo);
		}
		if (GradeScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GradeScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGuildBattleEntityBasicInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Version != 0)
		{
			Version = p1.Version;
		}
		if (p1.GuildInfo_ != null)
		{
			if (GuildInfo_ == null)
			{
				GuildInfo_ = new ProGuildSimpleInfo();
			}
			GuildInfo.MergeFrom(p1.GuildInfo);
		}
		if (p1.GradeScore != 0)
		{
			GradeScore = p1.GradeScore;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 18u:
				if (GuildInfo_ == null)
				{
					GuildInfo_ = new ProGuildSimpleInfo();
				}
				p1.ReadMessage(GuildInfo_);
				break;
			case 24u:
				GradeScore = p1.ReadInt32();
				break;
			}
		}
	}
}
