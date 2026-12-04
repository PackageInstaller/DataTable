using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ParamLoginDataNotify : IMessage<SC_ParamLoginDataNotify>, IMessage, IEquatable<SC_ParamLoginDataNotify>, IDeepCloneable<SC_ParamLoginDataNotify>
{
	private static readonly MessageParser<SC_ParamLoginDataNotify> _parser = new MessageParser<SC_ParamLoginDataNotify>(() => new SC_ParamLoginDataNotify());

	private UnknownFieldSet _unknownFields;

	public const int ParamFieldNumber = 1;

	private UserParam param_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ParamLoginDataNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserParam Param
	{
		get
		{
			return param_;
		}
		set
		{
			param_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ParamLoginDataNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_ParamLoginDataNotify(SC_ParamLoginDataNotify other)
		: this()
	{
		param_ = ((other.param_ != null) ? other.param_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ParamLoginDataNotify Clone()
	{
		return new SC_ParamLoginDataNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ParamLoginDataNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ParamLoginDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Param, other.Param))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (param_ != null)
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
		if (param_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(Param);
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
		if (param_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Param);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ParamLoginDataNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.param_ != null)
		{
			if (param_ == null)
			{
				Param = new UserParam();
			}
			Param.MergeFrom(other.Param);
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
			if (param_ == null)
			{
				Param = new UserParam();
			}
			input.ReadMessage(Param);
		}
	}
}
