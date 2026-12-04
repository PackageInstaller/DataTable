using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_EnterTeamRecruitment : IMessage<CS_EnterTeamRecruitment>, IMessage, IEquatable<CS_EnterTeamRecruitment>, IDeepCloneable<CS_EnterTeamRecruitment>
{
	private static readonly MessageParser<CS_EnterTeamRecruitment> _parser = new MessageParser<CS_EnterTeamRecruitment>(() => new CS_EnterTeamRecruitment());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private ulong teamId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_EnterTeamRecruitment> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong TeamId
	{
		get
		{
			return teamId_;
		}
		set
		{
			teamId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_EnterTeamRecruitment()
	{
	}

	[DebuggerNonUserCode]
	public CS_EnterTeamRecruitment(CS_EnterTeamRecruitment other)
		: this()
	{
		teamId_ = other.teamId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_EnterTeamRecruitment Clone()
	{
		return new CS_EnterTeamRecruitment(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_EnterTeamRecruitment);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_EnterTeamRecruitment other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TeamId != other.TeamId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamId != 0L)
		{
			num ^= TeamId.GetHashCode();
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
		if (TeamId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteUInt64(TeamId);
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
		if (TeamId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(TeamId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_EnterTeamRecruitment other)
	{
		if (other != null)
		{
			if (other.TeamId != 0L)
			{
				TeamId = other.TeamId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				TeamId = input.ReadUInt64();
			}
		}
	}
}
