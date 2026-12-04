using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UserBase : IMessage<SC_UserBase>, IMessage, IEquatable<SC_UserBase>, IDeepCloneable<SC_UserBase>
{
	private static readonly MessageParser<SC_UserBase> _parser = new MessageParser<SC_UserBase>(() => new SC_UserBase());

	private UnknownFieldSet _unknownFields;

	public const int BaseInfoFieldNumber = 1;

	private UserBase baseInfo_;

	public const int ErrCodeFieldNumber = 2;

	private int errCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UserBase> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(8);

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
	public int ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UserBase()
	{
	}

	[DebuggerNonUserCode]
	public SC_UserBase(SC_UserBase other)
		: this()
	{
		baseInfo_ = ((other.baseInfo_ != null) ? other.baseInfo_.Clone() : null);
		errCode_ = other.errCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UserBase Clone()
	{
		return new SC_UserBase(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UserBase);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UserBase other)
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
		if (ErrCode != other.ErrCode)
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
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrCode);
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
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UserBase other)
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
		if (other.ErrCode != 0)
		{
			ErrCode = other.ErrCode;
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
			case 10u:
				if (baseInfo_ == null)
				{
					BaseInfo = new UserBase();
				}
				input.ReadMessage(BaseInfo);
				break;
			case 16u:
				ErrCode = input.ReadInt32();
				break;
			}
		}
	}
}
