using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_Receive_All_Reward : IMessage<SC_Receive_All_Reward>, IMessage, IEquatable<SC_Receive_All_Reward>, IDeepCloneable<SC_Receive_All_Reward>
{
	private static readonly MessageParser<SC_Receive_All_Reward> _parser = new MessageParser<SC_Receive_All_Reward>(() => new SC_Receive_All_Reward());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int CategoryFieldNumber = 2;

	private int category_;

	public const int MailIdsFieldNumber = 3;

	private static readonly FieldCodec<ulong> _repeated_mailIds_codec = FieldCodec.ForUInt64(26u);

	private readonly RepeatedField<ulong> mailIds_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_Receive_All_Reward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MailReflection.Descriptor.MessageTypes.get_Item(12);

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
	public int Category
	{
		get
		{
			return category_;
		}
		set
		{
			category_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ulong> MailIds => mailIds_;

	[DebuggerNonUserCode]
	public SC_Receive_All_Reward()
	{
	}

	[DebuggerNonUserCode]
	public SC_Receive_All_Reward(SC_Receive_All_Reward other)
		: this()
	{
		errorCode_ = other.errorCode_;
		category_ = other.category_;
		mailIds_ = other.mailIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_Receive_All_Reward Clone()
	{
		return new SC_Receive_All_Reward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_Receive_All_Reward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_Receive_All_Reward other)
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
		if (Category != other.Category)
		{
			return false;
		}
		if (!mailIds_.Equals(other.mailIds_))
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
		if (Category != 0)
		{
			num ^= Category.GetHashCode();
		}
		num ^= mailIds_.GetHashCode();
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
		if (Category != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Category);
		}
		mailIds_.WriteTo(output, _repeated_mailIds_codec);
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
		if (Category != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Category);
		}
		num += mailIds_.CalculateSize(_repeated_mailIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_Receive_All_Reward other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Category != 0)
			{
				Category = other.Category;
			}
			mailIds_.Add(other.mailIds_);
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
				ErrorCode = input.ReadInt32();
				break;
			case 16u:
				Category = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				mailIds_.AddEntriesFrom(input, _repeated_mailIds_codec);
				break;
			}
		}
	}
}
