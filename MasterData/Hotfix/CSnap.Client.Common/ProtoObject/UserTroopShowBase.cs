using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTroopShowBase : IMessage<UserTroopShowBase>, IMessage, IEquatable<UserTroopShowBase>, IDeepCloneable<UserTroopShowBase>
{
	private static readonly MessageParser<UserTroopShowBase> _parser = new MessageParser<UserTroopShowBase>(() => new UserTroopShowBase());

	private UnknownFieldSet _unknownFields;

	public const int RolesShowBaseFieldNumber = 1;

	private static readonly FieldCodec<UserTroopRoleShowInfoBase> _repeated_rolesShowBase_codec = FieldCodec.ForMessage(10u, UserTroopRoleShowInfoBase.Parser);

	private readonly RepeatedField<UserTroopRoleShowInfoBase> rolesShowBase_ = new RepeatedField<UserTroopRoleShowInfoBase>();

	public const int TroopIdFieldNumber = 2;

	private int troopId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserTroopShowBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserTroopRoleShowInfoBase> RolesShowBase => rolesShowBase_;

	[DebuggerNonUserCode]
	public int TroopId
	{
		get
		{
			return troopId_;
		}
		set
		{
			troopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserTroopShowBase()
	{
	}

	[DebuggerNonUserCode]
	public UserTroopShowBase(UserTroopShowBase other)
		: this()
	{
		rolesShowBase_ = other.rolesShowBase_.Clone();
		troopId_ = other.troopId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTroopShowBase Clone()
	{
		return new UserTroopShowBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTroopShowBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTroopShowBase other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rolesShowBase_.Equals(other.rolesShowBase_))
		{
			return false;
		}
		if (TroopId != other.TroopId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= rolesShowBase_.GetHashCode();
		if (TroopId != 0)
		{
			num ^= TroopId.GetHashCode();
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
		rolesShowBase_.WriteTo(output, _repeated_rolesShowBase_codec);
		if (TroopId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(TroopId);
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
		num += rolesShowBase_.CalculateSize(_repeated_rolesShowBase_codec);
		if (TroopId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TroopId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTroopShowBase other)
	{
		if (other != null)
		{
			rolesShowBase_.Add(other.rolesShowBase_);
			if (other.TroopId != 0)
			{
				TroopId = other.TroopId;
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
			case 10u:
				rolesShowBase_.AddEntriesFrom(input, _repeated_rolesShowBase_codec);
				break;
			case 16u:
				TroopId = input.ReadInt32();
				break;
			}
		}
	}
}
