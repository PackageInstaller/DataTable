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
	public ProGuildBattleEntityBasicInfo(ProGuildBattleEntityBasicInfo _1)
		: this()
	{
		Version_ = _1.Version_;
		GuildInfo_ = ((_1.GuildInfo_ != null) ? _1.GuildInfo_.Clone() : null);
		GradeScore_ = _1.GradeScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGuildBattleEntityBasicInfo Clone()
	{
		return new ProGuildBattleEntityBasicInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGuildBattleEntityBasicInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGuildBattleEntityBasicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!object.Equals(GuildInfo, _1.GuildInfo))
		{
			return false;
		}
		if (GradeScore != _1.GradeScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		if (GuildInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(GuildInfo);
		}
		if (GradeScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GradeScore);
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
	public void MergeFrom(ProGuildBattleEntityBasicInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Version != 0)
		{
			Version = _1.Version;
		}
		if (_1.GuildInfo_ != null)
		{
			if (GuildInfo_ == null)
			{
				GuildInfo_ = new ProGuildSimpleInfo();
			}
			GuildInfo.MergeFrom(_1.GuildInfo);
		}
		if (_1.GradeScore != 0)
		{
			GradeScore = _1.GradeScore;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				Version = _1.ReadInt32();
				break;
			case 18u:
				if (GuildInfo_ == null)
				{
					GuildInfo_ = new ProGuildSimpleInfo();
				}
				_1.ReadMessage(GuildInfo_);
				break;
			case 24u:
				GradeScore = _1.ReadInt32();
				break;
			}
		}
	}
}
