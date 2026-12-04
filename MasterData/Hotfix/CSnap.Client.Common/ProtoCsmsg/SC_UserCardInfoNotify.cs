using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_UserCardInfoNotify : IMessage<SC_UserCardInfoNotify>, IMessage, IEquatable<SC_UserCardInfoNotify>, IDeepCloneable<SC_UserCardInfoNotify>
{
	private static readonly MessageParser<SC_UserCardInfoNotify> _parser = new MessageParser<SC_UserCardInfoNotify>(() => new SC_UserCardInfoNotify());

	private UnknownFieldSet _unknownFields;

	public const int UserActivityCardInfoFieldNumber = 2;

	private UserActivityCardInfo userActivityCardInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UserCardInfoNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserActivityCardInfo UserActivityCardInfo
	{
		get
		{
			return userActivityCardInfo_;
		}
		set
		{
			userActivityCardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UserCardInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_UserCardInfoNotify(SC_UserCardInfoNotify other)
		: this()
	{
		userActivityCardInfo_ = ((other.userActivityCardInfo_ != null) ? other.userActivityCardInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UserCardInfoNotify Clone()
	{
		return new SC_UserCardInfoNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UserCardInfoNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UserCardInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UserActivityCardInfo, other.UserActivityCardInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (userActivityCardInfo_ != null)
		{
			num ^= UserActivityCardInfo.GetHashCode();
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
		if (userActivityCardInfo_ != null)
		{
			output.WriteRawTag(18);
			output.WriteMessage(UserActivityCardInfo);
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
		if (userActivityCardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(UserActivityCardInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UserCardInfoNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.userActivityCardInfo_ != null)
		{
			if (userActivityCardInfo_ == null)
			{
				UserActivityCardInfo = new UserActivityCardInfo();
			}
			UserActivityCardInfo.MergeFrom(other.UserActivityCardInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				continue;
			}
			if (userActivityCardInfo_ == null)
			{
				UserActivityCardInfo = new UserActivityCardInfo();
			}
			input.ReadMessage(UserActivityCardInfo);
		}
	}
}
