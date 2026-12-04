using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UpdateUserBaseNotify : IMessage<SC_UpdateUserBaseNotify>, IMessage, IEquatable<SC_UpdateUserBaseNotify>, IDeepCloneable<SC_UpdateUserBaseNotify>
{
	private static readonly MessageParser<SC_UpdateUserBaseNotify> _parser = new MessageParser<SC_UpdateUserBaseNotify>(() => new SC_UpdateUserBaseNotify());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private UserBase baseInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UpdateUserBaseNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserBase BaseInfo
	{
		get
		{
			return baseInfo_;
		}
		set
		{
			baseInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserBaseNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserBaseNotify(SC_UpdateUserBaseNotify other)
		: this()
	{
		baseInfo_ = ((other.baseInfo_ != null) ? other.baseInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UpdateUserBaseNotify Clone()
	{
		return new SC_UpdateUserBaseNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UpdateUserBaseNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UpdateUserBaseNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BaseInfo, other.BaseInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (baseInfo_ != null)
		{
			num ^= BaseInfo.GetHashCode();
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
		if (baseInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(BaseInfo);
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
		if (baseInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UpdateUserBaseNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.baseInfo_ != null)
		{
			if (baseInfo_ == null)
			{
				BaseInfo = new UserBase();
			}
			BaseInfo.MergeFrom(other.BaseInfo);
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
			if (baseInfo_ == null)
			{
				BaseInfo = new UserBase();
			}
			input.ReadMessage(BaseInfo);
		}
	}
}
