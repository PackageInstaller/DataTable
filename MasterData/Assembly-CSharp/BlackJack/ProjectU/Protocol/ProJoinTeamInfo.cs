using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProJoinTeamInfo : IMessage<ProJoinTeamInfo>, IMessage, IEquatable<ProJoinTeamInfo>, IDeepCloneable<ProJoinTeamInfo>
{
	private static readonly MessageParser<ProJoinTeamInfo> _parser = new MessageParser<ProJoinTeamInfo>(() => new ProJoinTeamInfo());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdFieldNumber = 1;

	private ulong GuildId_;

	public const int FriendsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_Friends_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> Friends_ = new RepeatedField<string>();

	public const int PlayerLevelFieldNumber = 3;

	private int PlayerLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProJoinTeamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(118);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<string> Friends => Friends_;

	[DebuggerNonUserCode]
	public int PlayerLevel
	{
		get
		{
			return PlayerLevel_;
		}
		set
		{
			PlayerLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProJoinTeamInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProJoinTeamInfo(ProJoinTeamInfo _1)
		: this()
	{
		GuildId_ = _1.GuildId_;
		Friends_ = _1.Friends_.Clone();
		PlayerLevel_ = _1.PlayerLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProJoinTeamInfo Clone()
	{
		return new ProJoinTeamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProJoinTeamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProJoinTeamInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (!Friends_.Equals(_1.Friends_))
		{
			return false;
		}
		if (PlayerLevel != _1.PlayerLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		num ^= Friends_.GetHashCode();
		if (PlayerLevel != 0)
		{
			num ^= PlayerLevel.GetHashCode();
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(GuildId);
		}
		Friends_.WriteTo(_1, _repeated_Friends_codec);
		if (PlayerLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(PlayerLevel);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		num += Friends_.CalculateSize(_repeated_Friends_codec);
		if (PlayerLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProJoinTeamInfo _1)
	{
		if (_1 != null)
		{
			if (_1.GuildId != 0L)
			{
				GuildId = _1.GuildId;
			}
			Friends_.Add(_1.Friends_);
			if (_1.PlayerLevel != 0)
			{
				PlayerLevel = _1.PlayerLevel;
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
			case 8u:
				GuildId = _1.ReadUInt64();
				break;
			case 18u:
				Friends_.AddEntriesFrom(_1, _repeated_Friends_codec);
				break;
			case 24u:
				PlayerLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
