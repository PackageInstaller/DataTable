using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_New_Mail_Notify : IMessage<SC_New_Mail_Notify>, IMessage, IEquatable<SC_New_Mail_Notify>, IDeepCloneable<SC_New_Mail_Notify>
{
	private static readonly MessageParser<SC_New_Mail_Notify> _parser = new MessageParser<SC_New_Mail_Notify>(() => new SC_New_Mail_Notify());

	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private static readonly MapField<int, int>.Codec _map_data_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 10u);

	private readonly MapField<int, int> data_ = new MapField<int, int>();

	public const int QuestionnaireMailIdFieldNumber = 2;

	private static readonly FieldCodec<ulong> _repeated_questionnaireMailId_codec = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> questionnaireMailId_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_New_Mail_Notify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, int> Data => data_;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> QuestionnaireMailId => questionnaireMailId_;

	[DebuggerNonUserCode]
	public SC_New_Mail_Notify()
	{
	}

	[DebuggerNonUserCode]
	public SC_New_Mail_Notify(SC_New_Mail_Notify other)
		: this()
	{
		data_ = other.data_.Clone();
		questionnaireMailId_ = other.questionnaireMailId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_New_Mail_Notify Clone()
	{
		return new SC_New_Mail_Notify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_New_Mail_Notify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_New_Mail_Notify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Data.Equals(other.Data))
		{
			return false;
		}
		if (!questionnaireMailId_.Equals(other.questionnaireMailId_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Data.GetHashCode();
		num ^= questionnaireMailId_.GetHashCode();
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
		data_.WriteTo(output, _map_data_codec);
		questionnaireMailId_.WriteTo(output, _repeated_questionnaireMailId_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += data_.CalculateSize(_map_data_codec);
		num += questionnaireMailId_.CalculateSize(_repeated_questionnaireMailId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_New_Mail_Notify other)
	{
		if (other != null)
		{
			data_.Add(other.data_);
			questionnaireMailId_.Add(other.questionnaireMailId_);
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
			case 10u:
				data_.AddEntriesFrom(input, _map_data_codec);
				break;
			case 16u:
			case 18u:
				questionnaireMailId_.AddEntriesFrom(input, _repeated_questionnaireMailId_codec);
				break;
			}
		}
	}
}
