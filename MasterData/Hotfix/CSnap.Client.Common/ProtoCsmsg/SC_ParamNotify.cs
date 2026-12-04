using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_ParamNotify : IMessage<SC_ParamNotify>, IMessage, IEquatable<SC_ParamNotify>, IDeepCloneable<SC_ParamNotify>
{
	private static readonly MessageParser<SC_ParamNotify> _parser = new MessageParser<SC_ParamNotify>(() => new SC_ParamNotify());

	private UnknownFieldSet _unknownFields;

	public const int ParamIdFieldNumber = 1;

	private int paramId_;

	public const int ParamValueFieldNumber = 2;

	private long paramValue_;

	public const int OriginFieldNumber = 3;

	private UserParamOrigin origin_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_ParamNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ParamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ParamId
	{
		get
		{
			return paramId_;
		}
		set
		{
			paramId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ParamValue
	{
		get
		{
			return paramValue_;
		}
		set
		{
			paramValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserParamOrigin Origin
	{
		get
		{
			return origin_;
		}
		set
		{
			origin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_ParamNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_ParamNotify(SC_ParamNotify other)
		: this()
	{
		paramId_ = other.paramId_;
		paramValue_ = other.paramValue_;
		origin_ = ((other.origin_ != null) ? other.origin_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ParamNotify Clone()
	{
		return new SC_ParamNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ParamNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ParamNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ParamId != other.ParamId)
		{
			return false;
		}
		if (ParamValue != other.ParamValue)
		{
			return false;
		}
		if (!object.Equals(Origin, other.Origin))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ParamId != 0)
		{
			num ^= ParamId.GetHashCode();
		}
		if (ParamValue != 0L)
		{
			num ^= ParamValue.GetHashCode();
		}
		if (origin_ != null)
		{
			num ^= Origin.GetHashCode();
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
		if (ParamId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ParamId);
		}
		if (ParamValue != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(ParamValue);
		}
		if (origin_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(Origin);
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
		if (ParamId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ParamId);
		}
		if (ParamValue != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ParamValue);
		}
		if (origin_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Origin);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ParamNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ParamId != 0)
		{
			ParamId = other.ParamId;
		}
		if (other.ParamValue != 0L)
		{
			ParamValue = other.ParamValue;
		}
		if (other.origin_ != null)
		{
			if (origin_ == null)
			{
				Origin = new UserParamOrigin();
			}
			Origin.MergeFrom(other.Origin);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				ParamId = input.ReadInt32();
				break;
			case 16u:
				ParamValue = input.ReadInt64();
				break;
			case 26u:
				if (origin_ == null)
				{
					Origin = new UserParamOrigin();
				}
				input.ReadMessage(Origin);
				break;
			}
		}
	}
}
