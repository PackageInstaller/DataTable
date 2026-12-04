using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserTroop : IMessage<UserTroop>, IMessage, IEquatable<UserTroop>, IDeepCloneable<UserTroop>
{
	private static readonly MessageParser<UserTroop> _parser = new MessageParser<UserTroop>(() => new UserTroop());

	private UnknownFieldSet _unknownFields;

	public const int RoleCfgIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_roleCfgId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> roleCfgId_ = new RepeatedField<int>();

	public const int NameFieldNumber = 2;

	private string name_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<UserTroop> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RoleCfgId => roleCfgId_;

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
	public UserTroop()
	{
	}

	[DebuggerNonUserCode]
	public UserTroop(UserTroop other)
		: this()
	{
		roleCfgId_ = other.roleCfgId_.Clone();
		name_ = other.name_;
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
		if (!roleCfgId_.Equals(other.roleCfgId_))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= roleCfgId_.GetHashCode();
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		roleCfgId_.WriteTo(output, _repeated_roleCfgId_codec);
		if (Name.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Name);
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
		num += roleCfgId_.CalculateSize(_repeated_roleCfgId_codec);
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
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
			roleCfgId_.Add(other.roleCfgId_);
			if (other.Name.Length != 0)
			{
				Name = other.Name;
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
			case 10u:
				roleCfgId_.AddEntriesFrom(input, _repeated_roleCfgId_codec);
				break;
			case 18u:
				Name = input.ReadString();
				break;
			}
		}
	}
}
