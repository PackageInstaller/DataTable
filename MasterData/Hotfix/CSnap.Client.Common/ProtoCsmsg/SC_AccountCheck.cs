using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_AccountCheck : IMessage<SC_AccountCheck>, IMessage, IEquatable<SC_AccountCheck>, IDeepCloneable<SC_AccountCheck>
{
	private static readonly MessageParser<SC_AccountCheck> _parser = new MessageParser<SC_AccountCheck>(() => new SC_AccountCheck());

	private UnknownFieldSet _unknownFields;

	public const int IsExistFieldNumber = 1;

	private bool isExist_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_AccountCheck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => LoginReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsExist
	{
		get
		{
			return isExist_;
		}
		set
		{
			isExist_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_AccountCheck()
	{
	}

	[DebuggerNonUserCode]
	public SC_AccountCheck(SC_AccountCheck other)
		: this()
	{
		isExist_ = other.isExist_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_AccountCheck Clone()
	{
		return new SC_AccountCheck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_AccountCheck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_AccountCheck other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsExist != other.IsExist)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsExist)
		{
			num ^= IsExist.GetHashCode();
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
		if (IsExist)
		{
			output.WriteRawTag(8);
			output.WriteBool(IsExist);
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
		if (IsExist)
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
	public void MergeFrom(SC_AccountCheck other)
	{
		if (other != null)
		{
			if (other.IsExist)
			{
				IsExist = other.IsExist;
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
				IsExist = input.ReadBool();
			}
		}
	}
}
