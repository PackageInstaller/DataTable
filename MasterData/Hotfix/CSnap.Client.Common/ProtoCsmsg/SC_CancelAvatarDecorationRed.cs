using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_CancelAvatarDecorationRed : IMessage<SC_CancelAvatarDecorationRed>, IMessage, IEquatable<SC_CancelAvatarDecorationRed>, IDeepCloneable<SC_CancelAvatarDecorationRed>
{
	private static readonly MessageParser<SC_CancelAvatarDecorationRed> _parser = new MessageParser<SC_CancelAvatarDecorationRed>(() => new SC_CancelAvatarDecorationRed());

	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private int errorCode_;

	public const int AvatarDecorationIdMapFieldNumber = 2;

	private static readonly MapField<int, ArrayInt32>.Codec _map_avatarDecorationIdMap_codec = new MapField<int, ArrayInt32>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ArrayInt32.Parser), 18u);

	private readonly MapField<int, ArrayInt32> avatarDecorationIdMap_ = new MapField<int, ArrayInt32>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_CancelAvatarDecorationRed> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AvatarDecorationReflection.Descriptor.MessageTypes.get_Item(9);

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
	public MapField<int, ArrayInt32> AvatarDecorationIdMap => avatarDecorationIdMap_;

	[DebuggerNonUserCode]
	public SC_CancelAvatarDecorationRed()
	{
	}

	[DebuggerNonUserCode]
	public SC_CancelAvatarDecorationRed(SC_CancelAvatarDecorationRed other)
		: this()
	{
		errorCode_ = other.errorCode_;
		avatarDecorationIdMap_ = other.avatarDecorationIdMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_CancelAvatarDecorationRed Clone()
	{
		return new SC_CancelAvatarDecorationRed(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_CancelAvatarDecorationRed);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_CancelAvatarDecorationRed other)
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
		if (!AvatarDecorationIdMap.Equals(other.AvatarDecorationIdMap))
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
		num ^= AvatarDecorationIdMap.GetHashCode();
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
		avatarDecorationIdMap_.WriteTo(output, _map_avatarDecorationIdMap_codec);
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
		num += avatarDecorationIdMap_.CalculateSize(_map_avatarDecorationIdMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_CancelAvatarDecorationRed other)
	{
		if (other != null)
		{
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			avatarDecorationIdMap_.Add(other.avatarDecorationIdMap_);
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
			case 18u:
				avatarDecorationIdMap_.AddEntriesFrom(input, _map_avatarDecorationIdMap_codec);
				break;
			}
		}
	}
}
