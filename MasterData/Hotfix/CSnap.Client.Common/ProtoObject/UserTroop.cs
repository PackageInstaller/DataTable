using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class UserTroop : IMessage<UserTroop>, IMessage, IEquatable<UserTroop>, IDeepCloneable<UserTroop>
{
	private static readonly MessageParser<UserTroop> _parser = new MessageParser<UserTroop>(() => new UserTroop());

	private UnknownFieldSet _unknownFields;

	public const int RolesShowInfoFieldNumber = 1;

	private static readonly FieldCodec<UserTroopRoleShowInfo> _repeated_rolesShowInfo_codec = FieldCodec.ForMessage(10u, UserTroopRoleShowInfo.Parser);

	private readonly RepeatedField<UserTroopRoleShowInfo> rolesShowInfo_ = new RepeatedField<UserTroopRoleShowInfo>();

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int TroopIdFieldNumber = 3;

	private int troopId_;

	[DebuggerNonUserCode]
	public static MessageParser<UserTroop> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserTroopRoleShowInfo> RolesShowInfo => rolesShowInfo_;

	[DebuggerNonUserCode]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public UserTroop()
	{
	}

	[DebuggerNonUserCode]
	public UserTroop(UserTroop other)
		: this()
	{
		rolesShowInfo_ = other.rolesShowInfo_.Clone();
		name_ = other.name_;
		troopId_ = other.troopId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTroop Clone()
	{
		return new UserTroop(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTroop);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTroop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rolesShowInfo_.Equals(other.rolesShowInfo_))
		{
			return false;
		}
		if (Name != other.Name)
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
		num ^= rolesShowInfo_.GetHashCode();
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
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
		rolesShowInfo_.WriteTo(output, _repeated_rolesShowInfo_codec);
		if (Name.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Name);
		}
		if (TroopId != 0)
		{
			output.WriteRawTag(24);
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
		num += rolesShowInfo_.CalculateSize(_repeated_rolesShowInfo_codec);
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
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
	public void MergeFrom(UserTroop other)
	{
		if (other != null)
		{
			rolesShowInfo_.Add(other.rolesShowInfo_);
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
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
				rolesShowInfo_.AddEntriesFrom(input, _repeated_rolesShowInfo_codec);
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 24u:
				TroopId = input.ReadInt32();
				break;
			}
		}
	}
}
