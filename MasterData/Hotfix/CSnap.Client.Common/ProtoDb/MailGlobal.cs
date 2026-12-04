using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class MailGlobal : IMessage<MailGlobal>, IMessage, IEquatable<MailGlobal>, IDeepCloneable<MailGlobal>
{
	private static readonly MessageParser<MailGlobal> _parser = new MessageParser<MailGlobal>(() => new MailGlobal());

	private UnknownFieldSet _unknownFields;

	public const int GlobalFieldNumber = 1;

	private MailSet global_;

	[DebuggerNonUserCode]
	public static MessageParser<MailGlobal> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MailSet Global
	{
		get
		{
			return global_;
		}
		set
		{
			global_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MailGlobal()
	{
	}

	[DebuggerNonUserCode]
	public MailGlobal(MailGlobal other)
		: this()
	{
		global_ = ((other.global_ != null) ? other.global_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public MailGlobal Clone()
	{
		return new MailGlobal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as MailGlobal);
	}

	[DebuggerNonUserCode]
	public bool Equals(MailGlobal other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Global, other.Global))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (global_ != null)
		{
			num ^= Global.GetHashCode();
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
		if (global_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Global);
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
		if (global_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Global);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MailGlobal other)
	{
		if (other == null)
		{
			return;
		}
		if (other.global_ != null)
		{
			if (global_ == null)
			{
				Global = new MailSet();
			}
			Global.MergeFrom(other.Global);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				continue;
			}
			if (global_ == null)
			{
				Global = new MailSet();
			}
			input.ReadMessage(Global);
		}
	}
}
