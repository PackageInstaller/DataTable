using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_GMCommand : IMessage<CS_GMCommand>, IMessage, IEquatable<CS_GMCommand>, IDeepCloneable<CS_GMCommand>
{
	private static readonly MessageParser<CS_GMCommand> _parser = new MessageParser<CS_GMCommand>(() => new CS_GMCommand());

	private UnknownFieldSet _unknownFields;

	public const int ParamFieldNumber = 1;

	private string param_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_GMCommand> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GmReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string Param
	{
		get
		{
			return param_;
		}
		set
		{
			param_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CS_GMCommand()
	{
	}

	[DebuggerNonUserCode]
	public CS_GMCommand(CS_GMCommand other)
		: this()
	{
		param_ = other.param_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_GMCommand Clone()
	{
		return new CS_GMCommand(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_GMCommand);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_GMCommand other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Param != other.Param)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Param.Length != 0)
		{
			num ^= Param.GetHashCode();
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
		if (Param.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Param);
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
		if (Param.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Param);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_GMCommand other)
	{
		if (other != null)
		{
			if (other.Param.Length != 0)
			{
				Param = other.Param;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				Param = input.ReadString();
			}
		}
	}
}
