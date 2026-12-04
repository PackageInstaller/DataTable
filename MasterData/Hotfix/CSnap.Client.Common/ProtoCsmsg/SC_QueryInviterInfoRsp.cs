using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_QueryInviterInfoRsp : IMessage<SC_QueryInviterInfoRsp>, IMessage, IEquatable<SC_QueryInviterInfoRsp>, IDeepCloneable<SC_QueryInviterInfoRsp>
{
	private static readonly MessageParser<SC_QueryInviterInfoRsp> _parser = new MessageParser<SC_QueryInviterInfoRsp>(() => new SC_QueryInviterInfoRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int InviteCodeFieldNumber = 2;

	private string inviteCode_ = "";

	public const int BaseSimpleShowFieldNumber = 3;

	private UserBaseSimpleShow baseSimpleShow_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_QueryInviterInfoRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivitySocialFissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string InviteCode
	{
		get
		{
			return inviteCode_;
		}
		set
		{
			inviteCode_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public UserBaseSimpleShow BaseSimpleShow
	{
		get
		{
			return baseSimpleShow_;
		}
		set
		{
			baseSimpleShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_QueryInviterInfoRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_QueryInviterInfoRsp(SC_QueryInviterInfoRsp other)
		: this()
	{
		errorCode_ = other.errorCode_;
		inviteCode_ = other.inviteCode_;
		baseSimpleShow_ = ((other.baseSimpleShow_ != null) ? other.baseSimpleShow_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_QueryInviterInfoRsp Clone()
	{
		return new SC_QueryInviterInfoRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_QueryInviterInfoRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_QueryInviterInfoRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (InviteCode != other.InviteCode)
		{
			return false;
		}
		if (!object.Equals(BaseSimpleShow, other.BaseSimpleShow))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (InviteCode.Length != 0)
		{
			num ^= InviteCode.GetHashCode();
		}
		if (baseSimpleShow_ != null)
		{
			num ^= BaseSimpleShow.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrorCode);
		}
		if (InviteCode.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(InviteCode);
		}
		if (baseSimpleShow_ != null)
		{
			output.WriteRawTag(26);
			output.WriteMessage(BaseSimpleShow);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (InviteCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(InviteCode);
		}
		if (baseSimpleShow_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BaseSimpleShow);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_QueryInviterInfoRsp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != 0)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.InviteCode.Length != 0)
		{
			InviteCode = other.InviteCode;
		}
		if (other.baseSimpleShow_ != null)
		{
			if (baseSimpleShow_ == null)
			{
				BaseSimpleShow = new UserBaseSimpleShow();
			}
			BaseSimpleShow.MergeFrom(other.BaseSimpleShow);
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
				ErrorCode = input.ReadInt32();
				break;
			case 18u:
				InviteCode = input.ReadString();
				break;
			case 26u:
				if (baseSimpleShow_ == null)
				{
					BaseSimpleShow = new UserBaseSimpleShow();
				}
				input.ReadMessage(BaseSimpleShow);
				break;
			}
		}
	}
}
