using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_QueryUserCardInfoRsp : IMessage<SC_QueryUserCardInfoRsp>, IMessage, IEquatable<SC_QueryUserCardInfoRsp>, IDeepCloneable<SC_QueryUserCardInfoRsp>
{
	private static readonly MessageParser<SC_QueryUserCardInfoRsp> _parser = new MessageParser<SC_QueryUserCardInfoRsp>(() => new SC_QueryUserCardInfoRsp());

	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 1;

	private int errCode_;

	public const int UserActivityCardInfoFieldNumber = 2;

	private static readonly FieldCodec<UserActivityCardInfo> _repeated_userActivityCardInfo_codec = FieldCodec.ForMessage(18u, ProtoCsmsg.UserActivityCardInfo.Parser);

	private readonly RepeatedField<UserActivityCardInfo> userActivityCardInfo_ = new RepeatedField<UserActivityCardInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_QueryUserCardInfoRsp> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<UserActivityCardInfo> UserActivityCardInfo => userActivityCardInfo_;

	[DebuggerNonUserCode]
	public SC_QueryUserCardInfoRsp()
	{
	}

	[DebuggerNonUserCode]
	public SC_QueryUserCardInfoRsp(SC_QueryUserCardInfoRsp other)
		: this()
	{
		errCode_ = other.errCode_;
		userActivityCardInfo_ = other.userActivityCardInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_QueryUserCardInfoRsp Clone()
	{
		return new SC_QueryUserCardInfoRsp(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_QueryUserCardInfoRsp);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_QueryUserCardInfoRsp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (!userActivityCardInfo_.Equals(other.userActivityCardInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ErrCode != 0)
		{
			num ^= ErrCode.GetHashCode();
		}
		num ^= userActivityCardInfo_.GetHashCode();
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
		if (ErrCode != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ErrCode);
		}
		userActivityCardInfo_.WriteTo(output, _repeated_userActivityCardInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ErrCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrCode);
		}
		num += userActivityCardInfo_.CalculateSize(_repeated_userActivityCardInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_QueryUserCardInfoRsp other)
	{
		if (other != null)
		{
			if (other.ErrCode != 0)
			{
				ErrCode = other.ErrCode;
			}
			userActivityCardInfo_.Add(other.userActivityCardInfo_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				ErrCode = input.ReadInt32();
				break;
			case 18u:
				userActivityCardInfo_.AddEntriesFrom(input, _repeated_userActivityCardInfo_codec);
				break;
			}
		}
	}
}
