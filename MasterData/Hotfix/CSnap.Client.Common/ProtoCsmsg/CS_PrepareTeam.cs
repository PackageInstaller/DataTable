using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_PrepareTeam : IMessage<CS_PrepareTeam>, IMessage, IEquatable<CS_PrepareTeam>, IDeepCloneable<CS_PrepareTeam>
{
	private static readonly MessageParser<CS_PrepareTeam> _parser = new MessageParser<CS_PrepareTeam>(() => new CS_PrepareTeam());

	private UnknownFieldSet _unknownFields;

	public const int PrepareFieldNumber = 3;

	private bool prepare_;

	[DebuggerNonUserCode]
	public static MessageParser<CS_PrepareTeam> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleMatchReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Prepare
	{
		get
		{
			return prepare_;
		}
		set
		{
			prepare_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CS_PrepareTeam()
	{
	}

	[DebuggerNonUserCode]
	public CS_PrepareTeam(CS_PrepareTeam other)
		: this()
	{
		prepare_ = other.prepare_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_PrepareTeam Clone()
	{
		return new CS_PrepareTeam(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_PrepareTeam);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_PrepareTeam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Prepare != other.Prepare)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Prepare)
		{
			num ^= Prepare.GetHashCode();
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
		if (Prepare)
		{
			output.WriteRawTag(24);
			output.WriteBool(Prepare);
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
		if (Prepare)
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
	public void MergeFrom(CS_PrepareTeam other)
	{
		if (other != null)
		{
			if (other.Prepare)
			{
				Prepare = other.Prepare;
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
			if (num != 24)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				Prepare = input.ReadBool();
			}
		}
	}
}
