using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class SignRewardList : IMessage<SignRewardList>, IMessage, IEquatable<SignRewardList>, IDeepCloneable<SignRewardList>
{
	private static readonly MessageParser<SignRewardList> _parser = new MessageParser<SignRewardList>(() => new SignRewardList());

	private UnknownFieldSet _unknownFields;

	public const int RewardListFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_rewardList_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> rewardList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SignRewardList> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SignReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardList => rewardList_;

	[DebuggerNonUserCode]
	public SignRewardList()
	{
	}

	[DebuggerNonUserCode]
	public SignRewardList(SignRewardList other)
		: this()
	{
		rewardList_ = other.rewardList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SignRewardList Clone()
	{
		return new SignRewardList(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SignRewardList);
	}

	[DebuggerNonUserCode]
	public bool Equals(SignRewardList other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rewardList_.Equals(other.rewardList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= rewardList_.GetHashCode();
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
		rewardList_.WriteTo(output, _repeated_rewardList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += rewardList_.CalculateSize(_repeated_rewardList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SignRewardList other)
	{
		if (other != null)
		{
			rewardList_.Add(other.rewardList_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
			}
			else
			{
				rewardList_.AddEntriesFrom(input, _repeated_rewardList_codec);
			}
		}
	}
}
