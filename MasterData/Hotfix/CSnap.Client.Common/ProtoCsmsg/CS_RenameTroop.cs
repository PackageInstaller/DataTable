using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_RenameTroop : IMessage<CS_RenameTroop>, IMessage, IEquatable<CS_RenameTroop>, IDeepCloneable<CS_RenameTroop>
{
	private static readonly MessageParser<CS_RenameTroop> _parser = new MessageParser<CS_RenameTroop>(() => new CS_RenameTroop());

	private UnknownFieldSet _unknownFields;

	public const int TroopIndexFieldNumber = 1;

	private int troopIndex_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int InvalidParseCodeFieldNumber = 3;

	private ErrorCode invalidParseCode_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_RenameTroop> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TroopIndex
	{
		get
		{
			return troopIndex_;
		}
		set
		{
			troopIndex_ = value;
		}
	}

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
	public ErrorCode InvalidParseCode
	{
		get
		{
			return invalidParseCode_;
		}
		set
		{
			invalidParseCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_RenameTroop()
	{
	}

	[DebuggerNonUserCode]
	public CS_RenameTroop(CS_RenameTroop other)
		: this()
	{
		troopIndex_ = other.troopIndex_;
		name_ = other.name_;
		invalidParseCode_ = other.invalidParseCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_RenameTroop Clone()
	{
		return new CS_RenameTroop(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_RenameTroop);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_RenameTroop other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TroopIndex != other.TroopIndex)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (InvalidParseCode != other.InvalidParseCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TroopIndex != 0)
		{
			num ^= TroopIndex.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num ^= InvalidParseCode.GetHashCode();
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
		if (TroopIndex != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(TroopIndex);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(Name);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			output.WriteRawTag(24);
			output.WriteEnum((int)InvalidParseCode);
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
		if (TroopIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TroopIndex);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (InvalidParseCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InvalidParseCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_RenameTroop other)
	{
		if (other != null)
		{
			if (other.TroopIndex != 0)
			{
				TroopIndex = other.TroopIndex;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.InvalidParseCode != ErrorCode.Success)
			{
				InvalidParseCode = other.InvalidParseCode;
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
				TroopIndex = input.ReadInt32();
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 24u:
				InvalidParseCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
