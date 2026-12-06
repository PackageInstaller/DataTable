using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class CombatCmdSwitch : IMessage<CombatCmdSwitch>, IMessage, IEquatable<CombatCmdSwitch>, IDeepCloneable<CombatCmdSwitch>
{
	private static readonly MessageParser<CombatCmdSwitch> _parser = new MessageParser<CombatCmdSwitch>(() => new CombatCmdSwitch());

	private UnknownFieldSet _unknownFields;

	public const int TeamIdFieldNumber = 1;

	private int teamId_;

	public const int TeamIndexFieldNumber = 2;

	private int teamIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<CombatCmdSwitch> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TeamId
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
	public int TeamIndex
	{
		get
		{
			return teamIndex_;
		}
		set
		{
			teamIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CombatCmdSwitch()
	{
	}

	[DebuggerNonUserCode]
	public CombatCmdSwitch(CombatCmdSwitch other)
		: this()
	{
		teamId_ = other.teamId_;
		teamIndex_ = other.teamIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CombatCmdSwitch Clone()
	{
		return new CombatCmdSwitch(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CombatCmdSwitch);
	}

	[DebuggerNonUserCode]
	public bool Equals(CombatCmdSwitch other)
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
		if (TeamIndex != other.TeamIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TeamId != 0)
		{
			num ^= TeamId.GetHashCode();
		}
		if (TeamIndex != 0)
		{
			num ^= TeamIndex.GetHashCode();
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
		if (TeamId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TeamId);
		}
		if (TeamIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TeamIndex);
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
		if (TeamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamId);
		}
		if (TeamIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CombatCmdSwitch other)
	{
		if (other != null)
		{
			if (other.TeamId != 0)
			{
				TeamId = other.TeamId;
			}
			if (other.TeamIndex != 0)
			{
				TeamIndex = other.TeamIndex;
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
				TeamId = input.ReadInt32();
				break;
			case 16u:
				TeamIndex = input.ReadInt32();
				break;
			}
		}
	}
}
