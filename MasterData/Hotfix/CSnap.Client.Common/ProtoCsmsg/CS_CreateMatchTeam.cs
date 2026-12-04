using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_CreateMatchTeam : IMessage<CS_CreateMatchTeam>, IMessage, IEquatable<CS_CreateMatchTeam>, IDeepCloneable<CS_CreateMatchTeam>
{
	private static readonly MessageParser<CS_CreateMatchTeam> _parser = new MessageParser<CS_CreateMatchTeam>(() => new CS_CreateMatchTeam());

	private UnknownFieldSet _unknownFields;

	public const int ModeIdFieldNumber = 1;

	private int modeId_;

	public const int VersionFieldNumber = 2;

	private int version_;

	public const int ModeParamFieldNumber = 3;

	private int modeParam_;

	public const int SkipMatchFieldNumber = 4;

	private bool skipMatch_;

	public const int LobbyModeIdFieldNumber = 5;

	private int lobbyModeId_;

	public const int RecruitFieldNumber = 6;

	private bool recruit_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_CreateMatchTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ModeId
	{
		get
		{
			return modeId_;
		}
		set
		{
			modeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModeParam
	{
		get
		{
			return modeParam_;
		}
		set
		{
			modeParam_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool SkipMatch
	{
		get
		{
			return skipMatch_;
		}
		set
		{
			skipMatch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LobbyModeId
	{
		get
		{
			return lobbyModeId_;
		}
		set
		{
			lobbyModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool Recruit
	{
		get
		{
			return recruit_;
		}
		set
		{
			recruit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_CreateMatchTeam()
	{
	}

	[DebuggerNonUserCode]
	public CS_CreateMatchTeam(CS_CreateMatchTeam other)
		: this()
	{
		modeId_ = other.modeId_;
		version_ = other.version_;
		modeParam_ = other.modeParam_;
		skipMatch_ = other.skipMatch_;
		lobbyModeId_ = other.lobbyModeId_;
		recruit_ = other.recruit_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_CreateMatchTeam Clone()
	{
		return new CS_CreateMatchTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_CreateMatchTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_CreateMatchTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModeId != other.ModeId)
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (ModeParam != other.ModeParam)
		{
			return false;
		}
		if (SkipMatch != other.SkipMatch)
		{
			return false;
		}
		if (LobbyModeId != other.LobbyModeId)
		{
			return false;
		}
		if (Recruit != other.Recruit)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ModeId != 0)
		{
			num ^= ModeId.GetHashCode();
		}
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (ModeParam != 0)
		{
			num ^= ModeParam.GetHashCode();
		}
		if (SkipMatch)
		{
			num ^= SkipMatch.GetHashCode();
		}
		if (LobbyModeId != 0)
		{
			num ^= LobbyModeId.GetHashCode();
		}
		if (Recruit)
		{
			num ^= Recruit.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (ModeId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ModeId);
		}
		if (Version != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Version);
		}
		if (ModeParam != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(ModeParam);
		}
		if (SkipMatch)
		{
			output.WriteRawTag(32);
			output.WriteBool(SkipMatch);
		}
		if (LobbyModeId != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(LobbyModeId);
		}
		if (Recruit)
		{
			output.WriteRawTag(48);
			output.WriteBool(Recruit);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeId);
		}
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		if (ModeParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModeParam);
		}
		if (SkipMatch)
		{
			num += 2;
		}
		if (LobbyModeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LobbyModeId);
		}
		if (Recruit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_CreateMatchTeam other)
	{
		if (other != null)
		{
			if (other.ModeId != 0)
			{
				ModeId = other.ModeId;
			}
			if (other.Version != 0)
			{
				Version = other.Version;
			}
			if (other.ModeParam != 0)
			{
				ModeParam = other.ModeParam;
			}
			if (other.SkipMatch)
			{
				SkipMatch = other.SkipMatch;
			}
			if (other.LobbyModeId != 0)
			{
				LobbyModeId = other.LobbyModeId;
			}
			if (other.Recruit)
			{
				Recruit = other.Recruit;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 8u:
				ModeId = input.ReadInt32();
				break;
			case 16u:
				Version = input.ReadInt32();
				break;
			case 24u:
				ModeParam = input.ReadInt32();
				break;
			case 32u:
				SkipMatch = input.ReadBool();
				break;
			case 40u:
				LobbyModeId = input.ReadInt32();
				break;
			case 48u:
				Recruit = input.ReadBool();
				break;
			}
		}
	}
}
