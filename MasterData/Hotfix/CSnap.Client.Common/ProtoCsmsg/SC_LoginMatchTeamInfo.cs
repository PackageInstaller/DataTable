using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_LoginMatchTeamInfo : IMessage<SC_LoginMatchTeamInfo>, IMessage, IEquatable<SC_LoginMatchTeamInfo>, IDeepCloneable<SC_LoginMatchTeamInfo>
{
	private static readonly MessageParser<SC_LoginMatchTeamInfo> _parser = new MessageParser<SC_LoginMatchTeamInfo>(() => new SC_LoginMatchTeamInfo());

	private UnknownFieldSet _unknownFields;

	public const int TeamFieldNumber = 1;

	private GameBattleTeam team_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_LoginMatchTeamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public GameBattleTeam Team
	{
		get
		{
			return team_;
		}
		set
		{
			team_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_LoginMatchTeamInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_LoginMatchTeamInfo(SC_LoginMatchTeamInfo other)
		: this()
	{
		team_ = ((other.team_ != null) ? other.team_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_LoginMatchTeamInfo Clone()
	{
		return new SC_LoginMatchTeamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_LoginMatchTeamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_LoginMatchTeamInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Team, other.Team))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (team_ != null)
		{
			num ^= Team.GetHashCode();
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
		if (team_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Team);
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
		if (team_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Team);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_LoginMatchTeamInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.team_ != null)
		{
			if (team_ == null)
			{
				Team = new GameBattleTeam();
			}
			Team.MergeFrom(other.Team);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (team_ == null)
			{
				Team = new GameBattleTeam();
			}
			input.ReadMessage(Team);
		}
	}
}
