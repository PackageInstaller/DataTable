using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class ConditionCfg : IMessage<ConditionCfg>, IMessage, IEquatable<ConditionCfg>, IDeepCloneable<ConditionCfg>
{
	private static readonly MessageParser<ConditionCfg> _parser = new MessageParser<ConditionCfg>(() => new ConditionCfg());

	private UnknownFieldSet _unknownFields;

	public const int ParamsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_params_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> params_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ConditionCfg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> Params => params_;

	[DebuggerNonUserCode]
	public ConditionCfg()
	{
	}

	[DebuggerNonUserCode]
	public ConditionCfg(ConditionCfg other)
		: this()
	{
		params_ = other.params_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConditionCfg Clone()
	{
		return new ConditionCfg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionCfg);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConditionCfg other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!params_.Equals(other.params_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= params_.GetHashCode();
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
		params_.WriteTo(output, _repeated_params_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += params_.CalculateSize(_repeated_params_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConditionCfg other)
	{
		if (other != null)
		{
			params_.Add(other.params_);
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
				params_.AddEntriesFrom(input, _repeated_params_codec);
			}
		}
	}
}
