using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserTroops : IMessage<UserTroops>, IMessage, IEquatable<UserTroops>, IDeepCloneable<UserTroops>
{
	private static readonly MessageParser<UserTroops> _parser = new MessageParser<UserTroops>(() => new UserTroops());

	private UnknownFieldSet _unknownFields;

	public const int TroopsFieldNumber = 1;

	private static readonly FieldCodec<UserTroop> _repeated_troops_codec = FieldCodec.ForMessage(10u, UserTroop.Parser);

	private readonly RepeatedField<UserTroop> troops_ = new RepeatedField<UserTroop>();

	public const int OutIndexFieldNumber = 2;

	private int outIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<UserTroops> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TroopReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserTroop> Troops => troops_;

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
	public UserTroops()
	{
	}

	[DebuggerNonUserCode]
	public UserTroops(UserTroops other)
		: this()
	{
		troops_ = other.troops_.Clone();
		outIndex_ = other.outIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTroops Clone()
	{
		return new UserTroops(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTroops);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTroops other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!troops_.Equals(other.troops_))
		{
			return false;
		}
		if (OutIndex != other.OutIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= troops_.GetHashCode();
		if (OutIndex != 0)
		{
			num ^= OutIndex.GetHashCode();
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
		troops_.WriteTo(output, _repeated_troops_codec);
		if (OutIndex != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(OutIndex);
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
		num += troops_.CalculateSize(_repeated_troops_codec);
		if (OutIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OutIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserTroops other)
	{
		if (other != null)
		{
			troops_.Add(other.troops_);
			if (other.OutIndex != 0)
			{
				OutIndex = other.OutIndex;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				troops_.AddEntriesFrom(input, _repeated_troops_codec);
				break;
			case 16u:
				OutIndex = input.ReadInt32();
				break;
			}
		}
	}
}
