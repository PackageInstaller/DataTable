using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoDsaBattle;

public sealed class battle_bts_thinking_data_analysis : IMessage<battle_bts_thinking_data_analysis>, IMessage, IEquatable<battle_bts_thinking_data_analysis>, IDeepCloneable<battle_bts_thinking_data_analysis>
{
	private static readonly MessageParser<battle_bts_thinking_data_analysis> _parser = new MessageParser<battle_bts_thinking_data_analysis>(() => new battle_bts_thinking_data_analysis());

	private UnknownFieldSet _unknownFields;

	public const int InfoListFieldNumber = 1;

	private static readonly FieldCodec<ProtoObject.ThinkingData> _repeated_infoList_codec = FieldCodec.ForMessage(10u, ProtoObject.ThinkingData.Parser);

	private readonly RepeatedField<ProtoObject.ThinkingData> infoList_ = new RepeatedField<ProtoObject.ThinkingData>();

	[DebuggerNonUserCode]
	public static MessageParser<battle_bts_thinking_data_analysis> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DsDsaBattleReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProtoObject.ThinkingData> InfoList => infoList_;

	[DebuggerNonUserCode]
	public battle_bts_thinking_data_analysis()
	{
	}

	[DebuggerNonUserCode]
	public battle_bts_thinking_data_analysis(battle_bts_thinking_data_analysis other)
		: this()
	{
		infoList_ = other.infoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public battle_bts_thinking_data_analysis Clone()
	{
		return new battle_bts_thinking_data_analysis(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as battle_bts_thinking_data_analysis);
	}

	[DebuggerNonUserCode]
	public bool Equals(battle_bts_thinking_data_analysis other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!infoList_.Equals(other.infoList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= infoList_.GetHashCode();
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
		infoList_.WriteTo(output, _repeated_infoList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += infoList_.CalculateSize(_repeated_infoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(battle_bts_thinking_data_analysis other)
	{
		if (other != null)
		{
			infoList_.Add(other.infoList_);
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
				infoList_.AddEntriesFrom(input, _repeated_infoList_codec);
			}
		}
	}
}
