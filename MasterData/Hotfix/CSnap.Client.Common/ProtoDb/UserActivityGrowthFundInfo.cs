using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserActivityGrowthFundInfo : IMessage<UserActivityGrowthFundInfo>, IMessage, IEquatable<UserActivityGrowthFundInfo>, IDeepCloneable<UserActivityGrowthFundInfo>
{
	private static readonly MessageParser<UserActivityGrowthFundInfo> _parser = new MessageParser<UserActivityGrowthFundInfo>(() => new UserActivityGrowthFundInfo());

	private UnknownFieldSet _unknownFields;

	public const int BuyTimeFieldNumber = 1;

	private long buyTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserActivityGrowthFundInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityGrowthFundReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long BuyTime
	{
		get
		{
			return buyTime_;
		}
		set
		{
			buyTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UserActivityGrowthFundInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserActivityGrowthFundInfo(UserActivityGrowthFundInfo other)
		: this()
	{
		buyTime_ = other.buyTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserActivityGrowthFundInfo Clone()
	{
		return new UserActivityGrowthFundInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserActivityGrowthFundInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserActivityGrowthFundInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuyTime != other.BuyTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BuyTime != 0L)
		{
			num ^= BuyTime.GetHashCode();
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
		if (BuyTime != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(BuyTime);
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
		if (BuyTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BuyTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserActivityGrowthFundInfo other)
	{
		if (other != null)
		{
			if (other.BuyTime != 0L)
			{
				BuyTime = other.BuyTime;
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
				BuyTime = input.ReadInt64();
			}
		}
	}
}
