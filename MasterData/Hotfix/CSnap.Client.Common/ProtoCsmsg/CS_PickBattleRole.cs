using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_PickBattleRole : IMessage<CS_PickBattleRole>, IMessage, IEquatable<CS_PickBattleRole>, IDeepCloneable<CS_PickBattleRole>
{
	private static readonly MessageParser<CS_PickBattleRole> _parser = new MessageParser<CS_PickBattleRole>(() => new CS_PickBattleRole());

	private UnknownFieldSet _unknownFields;

	public const int PickRoleIdFieldNumber = 1;

	private int pickRoleId_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_PickBattleRole> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleBanPickReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PickRoleId
	{
		get
		{
			return pickRoleId_;
		}
		set
		{
			pickRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_PickBattleRole()
	{
	}

	[DebuggerNonUserCode]
	public CS_PickBattleRole(CS_PickBattleRole other)
		: this()
	{
		pickRoleId_ = other.pickRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_PickBattleRole Clone()
	{
		return new CS_PickBattleRole(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_PickBattleRole);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_PickBattleRole other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PickRoleId != other.PickRoleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PickRoleId != 0)
		{
			num ^= PickRoleId.GetHashCode();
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
		if (PickRoleId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(PickRoleId);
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
		if (PickRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PickRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_PickBattleRole other)
	{
		if (other != null)
		{
			if (other.PickRoleId != 0)
			{
				PickRoleId = other.PickRoleId;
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
				PickRoleId = input.ReadInt32();
			}
		}
	}
}
