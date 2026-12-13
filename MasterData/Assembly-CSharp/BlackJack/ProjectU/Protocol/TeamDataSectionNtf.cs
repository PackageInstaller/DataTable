using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TeamDataSectionNtf : IMessage<TeamDataSectionNtf>, IMessage, IEquatable<TeamDataSectionNtf>, IDeepCloneable<TeamDataSectionNtf>
{
	private static readonly MessageParser<TeamDataSectionNtf> _parser = new MessageParser<TeamDataSectionNtf>(() => new TeamDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int StayAtTeamFlagFieldNumber = 2;

	private bool StayAtTeamFlag_;

	[DebuggerNonUserCode]
	public static MessageParser<TeamDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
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
	public bool StayAtTeamFlag
	{
		get
		{
			return StayAtTeamFlag_;
		}
		set
		{
			StayAtTeamFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TeamDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public TeamDataSectionNtf(TeamDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		StayAtTeamFlag_ = _1.StayAtTeamFlag_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamDataSectionNtf Clone()
	{
		return new TeamDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TeamDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamDataSectionNtf _1)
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
		if (StayAtTeamFlag != _1.StayAtTeamFlag)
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
		if (StayAtTeamFlag)
		{
			num ^= StayAtTeamFlag.GetHashCode();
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
			_1.WriteUInt32(Version);
		}
		if (StayAtTeamFlag)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(StayAtTeamFlag);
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
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (StayAtTeamFlag)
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
	public void MergeFrom(TeamDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.StayAtTeamFlag)
			{
				StayAtTeamFlag = _1.StayAtTeamFlag;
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
				Version = _1.ReadUInt32();
				break;
			case 16u:
				StayAtTeamFlag = _1.ReadBool();
				break;
			}
		}
	}
}
