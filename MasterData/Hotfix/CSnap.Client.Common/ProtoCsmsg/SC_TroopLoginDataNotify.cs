using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_TroopLoginDataNotify : IMessage<SC_TroopLoginDataNotify>, IMessage, IEquatable<SC_TroopLoginDataNotify>, IDeepCloneable<SC_TroopLoginDataNotify>
{
	private static readonly MessageParser<SC_TroopLoginDataNotify> _parser = new MessageParser<SC_TroopLoginDataNotify>(() => new SC_TroopLoginDataNotify());

	private UnknownFieldSet _unknownFields;

	public const int OutIndexFieldNumber = 2;

	private int outIndex_;

	public const int TroopsBaseFieldNumber = 3;

	private static readonly FieldCodec<UserTroopShowBase> _repeated_troopsBase_codec = FieldCodec.ForMessage(26u, UserTroopShowBase.Parser);

	private readonly RepeatedField<UserTroopShowBase> troopsBase_ = new RepeatedField<UserTroopShowBase>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_TroopLoginDataNotify> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int OutIndex
	{
		get
		{
			return outIndex_;
		}
		set
		{
			outIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserTroopShowBase> TroopsBase => troopsBase_;

	[DebuggerNonUserCode]
	public SC_TroopLoginDataNotify()
	{
	}

	[DebuggerNonUserCode]
	public SC_TroopLoginDataNotify(SC_TroopLoginDataNotify other)
		: this()
	{
		outIndex_ = other.outIndex_;
		troopsBase_ = other.troopsBase_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_TroopLoginDataNotify Clone()
	{
		return new SC_TroopLoginDataNotify(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_TroopLoginDataNotify);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_TroopLoginDataNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OutIndex != other.OutIndex)
		{
			return false;
		}
		if (!troopsBase_.Equals(other.troopsBase_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OutIndex != 0)
		{
			num ^= OutIndex.GetHashCode();
		}
		num ^= troopsBase_.GetHashCode();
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
		if (OutIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(OutIndex);
		}
		troopsBase_.WriteTo(output, _repeated_troopsBase_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OutIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutIndex);
		}
		num += troopsBase_.CalculateSize(_repeated_troopsBase_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_TroopLoginDataNotify other)
	{
		if (other != null)
		{
			if (other.OutIndex != 0)
			{
				OutIndex = other.OutIndex;
			}
			troopsBase_.Add(other.troopsBase_);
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
			case 16u:
				OutIndex = input.ReadInt32();
				break;
			case 26u:
				troopsBase_.AddEntriesFrom(input, _repeated_troopsBase_codec);
				break;
			}
		}
	}
}
