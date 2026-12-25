using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTeamSetting : IMessage<ProTeamSetting>, IMessage, IEquatable<ProTeamSetting>, IDeepCloneable<ProTeamSetting>
{
	private static readonly MessageParser<ProTeamSetting> _parser = new MessageParser<ProTeamSetting>(() => new ProTeamSetting());

	private UnknownFieldSet _unknownFields;

	public const int JoinMinLevelFieldNumber = 1;

	private int JoinMinLevel_;

	public const int JoinMaxLevelFieldNumber = 2;

	private int JoinMaxLevel_;

	public const int AuthorityFieldNumber = 3;

	private int Authority_;

	public const int GuildIdFieldNumber = 4;

	private ulong GuildId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTeamSetting> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(117);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int JoinMinLevel
	{
		get
		{
			return JoinMinLevel_;
		}
		set
		{
			JoinMinLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int JoinMaxLevel
	{
		get
		{
			return JoinMaxLevel_;
		}
		set
		{
			JoinMaxLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Authority
	{
		get
		{
			return Authority_;
		}
		set
		{
			Authority_ = value;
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
	public ProTeamSetting()
	{
	}

	[DebuggerNonUserCode]
	public ProTeamSetting(ProTeamSetting p1)
		: this()
	{
		JoinMinLevel_ = p1.JoinMinLevel_;
		JoinMaxLevel_ = p1.JoinMaxLevel_;
		Authority_ = p1.Authority_;
		GuildId_ = p1.GuildId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTeamSetting Clone()
	{
		return new ProTeamSetting(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTeamSetting);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTeamSetting p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (JoinMinLevel != p1.JoinMinLevel)
		{
			return false;
		}
		if (JoinMaxLevel != p1.JoinMaxLevel)
		{
			return false;
		}
		if (Authority != p1.Authority)
		{
			return false;
		}
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JoinMinLevel != 0)
		{
			num ^= JoinMinLevel.GetHashCode();
		}
		if (JoinMaxLevel != 0)
		{
			num ^= JoinMaxLevel.GetHashCode();
		}
		if (Authority != 0)
		{
			num ^= Authority.GetHashCode();
		}
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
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
		if (JoinMinLevel != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(JoinMinLevel);
		}
		if (JoinMaxLevel != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(JoinMaxLevel);
		}
		if (Authority != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Authority);
		}
		if (GuildId != 0L)
		{
			p1.WriteRawTag(32);
			p1.WriteUInt64(GuildId);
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
		if (JoinMinLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinMinLevel);
		}
		if (JoinMaxLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JoinMaxLevel);
		}
		if (Authority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Authority);
		}
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTeamSetting p1)
	{
		if (p1 != null)
		{
			if (p1.JoinMinLevel != 0)
			{
				JoinMinLevel = p1.JoinMinLevel;
			}
			if (p1.JoinMaxLevel != 0)
			{
				JoinMaxLevel = p1.JoinMaxLevel;
			}
			if (p1.Authority != 0)
			{
				Authority = p1.Authority;
			}
			if (p1.GuildId != 0L)
			{
				GuildId = p1.GuildId;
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
			case 8u:
				JoinMinLevel = p1.ReadInt32();
				break;
			case 16u:
				JoinMaxLevel = p1.ReadInt32();
				break;
			case 24u:
				Authority = p1.ReadInt32();
				break;
			case 32u:
				GuildId = p1.ReadUInt64();
				break;
			}
		}
	}
}
