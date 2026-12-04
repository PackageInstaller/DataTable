using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class CS_UseCdKey : IMessage<CS_UseCdKey>, IMessage, IEquatable<CS_UseCdKey>, IDeepCloneable<CS_UseCdKey>
{
	private static readonly MessageParser<CS_UseCdKey> _parser = new MessageParser<CS_UseCdKey>(() => new CS_UseCdKey());

	private UnknownFieldSet _unknownFields;

	public const int CdKeyFieldNumber = 1;

	private string cdKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<CS_UseCdKey> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CdkReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public string CdKey
	{
		get
		{
			return cdKey_;
		}
		set
		{
			cdKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CS_UseCdKey()
	{
	}

	[DebuggerNonUserCode]
	public CS_UseCdKey(CS_UseCdKey other)
		: this()
	{
		cdKey_ = other.cdKey_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public CS_UseCdKey Clone()
	{
		return new CS_UseCdKey(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as CS_UseCdKey);
	}

	[DebuggerNonUserCode]
	public bool Equals(CS_UseCdKey other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CdKey != other.CdKey)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CdKey.Length != 0)
		{
			num ^= CdKey.GetHashCode();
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
		if (CdKey.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(CdKey);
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
		if (CdKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CdKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CS_UseCdKey other)
	{
		if (other != null)
		{
			if (other.CdKey.Length != 0)
			{
				CdKey = other.CdKey;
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
				CdKey = input.ReadString();
			}
		}
	}
}
