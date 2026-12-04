using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_NotifyTrailingEffect : IMessage<SC_NotifyTrailingEffect>, IMessage, IEquatable<SC_NotifyTrailingEffect>, IDeepCloneable<SC_NotifyTrailingEffect>
{
	private static readonly MessageParser<SC_NotifyTrailingEffect> _parser = new MessageParser<SC_NotifyTrailingEffect>(() => new SC_NotifyTrailingEffect());

	private UnknownFieldSet _unknownFields;

	public const int TrailingEffectFieldNumber = 1;

	private TrailingEffect trailingEffect_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyTrailingEffect> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SkinReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TrailingEffect TrailingEffect
	{
		get
		{
			return trailingEffect_;
		}
		set
		{
			trailingEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_NotifyTrailingEffect()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyTrailingEffect(SC_NotifyTrailingEffect other)
		: this()
	{
		trailingEffect_ = ((other.trailingEffect_ != null) ? other.trailingEffect_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyTrailingEffect Clone()
	{
		return new SC_NotifyTrailingEffect(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyTrailingEffect);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyTrailingEffect other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TrailingEffect, other.TrailingEffect))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (trailingEffect_ != null)
		{
			num ^= TrailingEffect.GetHashCode();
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
		if (trailingEffect_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(TrailingEffect);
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
		if (trailingEffect_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TrailingEffect);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyTrailingEffect other)
	{
		if (other == null)
		{
			return;
		}
		if (other.trailingEffect_ != null)
		{
			if (trailingEffect_ == null)
			{
				TrailingEffect = new TrailingEffect();
			}
			TrailingEffect.MergeFrom(other.TrailingEffect);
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
			if (trailingEffect_ == null)
			{
				TrailingEffect = new TrailingEffect();
			}
			input.ReadMessage(TrailingEffect);
		}
	}
}
