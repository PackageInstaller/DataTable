using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GetSignReward : IMessage<SC_GetSignReward>, IMessage, IEquatable<SC_GetSignReward>, IDeepCloneable<SC_GetSignReward>
{
	private static readonly MessageParser<SC_GetSignReward> _parser = new MessageParser<SC_GetSignReward>(() => new SC_GetSignReward());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int SignIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_signId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> signId_ = new RepeatedField<int>();

	public const int ItemMapFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_itemMap_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> itemMap_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GetSignReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SignReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<int> SignId => signId_;

	[DebuggerNonUserCode]
	public MapField<int, long> ItemMap => itemMap_;

	[DebuggerNonUserCode]
	public SC_GetSignReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GetSignReward(SC_GetSignReward other)
		: this()
	{
		errorCode_ = other.errorCode_;
		signId_ = other.signId_.Clone();
		itemMap_ = other.itemMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GetSignReward Clone()
	{
		return new SC_GetSignReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GetSignReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GetSignReward other)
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
		if (!signId_.Equals(other.signId_))
		{
			return false;
		}
		if (!ItemMap.Equals(other.ItemMap))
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
		num ^= signId_.GetHashCode();
		num ^= ItemMap.GetHashCode();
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
		signId_.WriteTo(output, _repeated_signId_codec);
		itemMap_.WriteTo(output, _map_itemMap_codec);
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
		num += signId_.CalculateSize(_repeated_signId_codec);
		num += itemMap_.CalculateSize(_map_itemMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GetSignReward other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			signId_.Add(other.signId_);
			itemMap_.Add(other.itemMap_);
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
			case 18u:
				signId_.AddEntriesFrom(input, _repeated_signId_codec);
				break;
			case 26u:
				itemMap_.AddEntriesFrom(input, _map_itemMap_codec);
				break;
			}
		}
	}
}
