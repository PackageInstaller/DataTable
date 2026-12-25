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
	public TeamDataSectionNtf(TeamDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		StayAtTeamFlag_ = p1.StayAtTeamFlag_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TeamDataSectionNtf Clone()
	{
		return new TeamDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TeamDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(TeamDataSectionNtf p1)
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
		if (StayAtTeamFlag != p1.StayAtTeamFlag)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (StayAtTeamFlag)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(StayAtTeamFlag);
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
	public void MergeFrom(TeamDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.StayAtTeamFlag)
			{
				StayAtTeamFlag = p1.StayAtTeamFlag;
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
				Version = p1.ReadUInt32();
				break;
			case 16u:
				StayAtTeamFlag = p1.ReadBool();
				break;
			}
		}
	}
}
