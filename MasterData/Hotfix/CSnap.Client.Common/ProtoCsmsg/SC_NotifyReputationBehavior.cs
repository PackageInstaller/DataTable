using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyReputationBehavior : IMessage<SC_NotifyReputationBehavior>, IMessage, IEquatable<SC_NotifyReputationBehavior>, IDeepCloneable<SC_NotifyReputationBehavior>
{
	private static readonly MessageParser<SC_NotifyReputationBehavior> _parser = new MessageParser<SC_NotifyReputationBehavior>(() => new SC_NotifyReputationBehavior());

	private UnknownFieldSet _unknownFields;

	public const int ReputationBehaviorFieldNumber = 1;

	private static readonly FieldCodec<ReputationBase> _repeated_reputationBehavior_codec = FieldCodec.ForMessage(10u, ReputationBase.Parser);

	private readonly RepeatedField<ReputationBase> reputationBehavior_ = new RepeatedField<ReputationBase>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyReputationBehavior> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ReputationBase> ReputationBehavior => reputationBehavior_;

	[DebuggerNonUserCode]
	public SC_NotifyReputationBehavior()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyReputationBehavior(SC_NotifyReputationBehavior other)
		: this()
	{
		reputationBehavior_ = other.reputationBehavior_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyReputationBehavior Clone()
	{
		return new SC_NotifyReputationBehavior(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyReputationBehavior);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyReputationBehavior other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!reputationBehavior_.Equals(other.reputationBehavior_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= reputationBehavior_.GetHashCode();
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
		reputationBehavior_.WriteTo(output, _repeated_reputationBehavior_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += reputationBehavior_.CalculateSize(_repeated_reputationBehavior_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyReputationBehavior other)
	{
		if (other != null)
		{
			reputationBehavior_.Add(other.reputationBehavior_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			}
			else
			{
				reputationBehavior_.AddEntriesFrom(input, _repeated_reputationBehavior_codec);
			}
		}
	}
}
