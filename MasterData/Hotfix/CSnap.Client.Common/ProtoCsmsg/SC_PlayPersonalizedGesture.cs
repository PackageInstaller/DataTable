using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_PlayPersonalizedGesture : IMessage<SC_PlayPersonalizedGesture>, IMessage, IEquatable<SC_PlayPersonalizedGesture>, IDeepCloneable<SC_PlayPersonalizedGesture>
{
	private static readonly MessageParser<SC_PlayPersonalizedGesture> _parser = new MessageParser<SC_PlayPersonalizedGesture>(() => new SC_PlayPersonalizedGesture());

	private UnknownFieldSet _unknownFields;

	public const int PlayerUserIdFieldNumber = 1;

	private uint playerUserId_;

	public const int DecorationIdFieldNumber = 2;

	private int decorationId_;

	public const int AnimIdFieldNumber = 3;

	private int animId_;

	public const int ErrorCodeFieldNumber = 4;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_PlayPersonalizedGesture> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint PlayerUserId
	{
		get
		{
			return playerUserId_;
		}
		set
		{
			playerUserId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecorationId
	{
		get
		{
			return decorationId_;
		}
		set
		{
			decorationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AnimId
	{
		get
		{
			return animId_;
		}
		set
		{
			animId_ = value;
		}
	}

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
	public SC_PlayPersonalizedGesture()
	{
	}

	[DebuggerNonUserCode]
	public SC_PlayPersonalizedGesture(SC_PlayPersonalizedGesture other)
		: this()
	{
		playerUserId_ = other.playerUserId_;
		decorationId_ = other.decorationId_;
		animId_ = other.animId_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_PlayPersonalizedGesture Clone()
	{
		return new SC_PlayPersonalizedGesture(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_PlayPersonalizedGesture);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_PlayPersonalizedGesture other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerUserId != other.PlayerUserId)
		{
			return false;
		}
		if (DecorationId != other.DecorationId)
		{
			return false;
		}
		if (AnimId != other.AnimId)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PlayerUserId != 0)
		{
			num ^= PlayerUserId.GetHashCode();
		}
		if (DecorationId != 0)
		{
			num ^= DecorationId.GetHashCode();
		}
		if (AnimId != 0)
		{
			num ^= AnimId.GetHashCode();
		}
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (PlayerUserId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(PlayerUserId);
		}
		if (DecorationId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(DecorationId);
		}
		if (AnimId != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(AnimId);
		}
		if (ErrorCode != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ErrorCode);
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
		if (PlayerUserId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PlayerUserId);
		}
		if (DecorationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecorationId);
		}
		if (AnimId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AnimId);
		}
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_PlayPersonalizedGesture other)
	{
		if (other != null)
		{
			if (other.PlayerUserId != 0)
			{
				PlayerUserId = other.PlayerUserId;
			}
			if (other.DecorationId != 0)
			{
				DecorationId = other.DecorationId;
			}
			if (other.AnimId != 0)
			{
				AnimId = other.AnimId;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
			case 8u:
				PlayerUserId = input.ReadUInt32();
				break;
			case 16u:
				DecorationId = input.ReadInt32();
				break;
			case 24u:
				AnimId = input.ReadInt32();
				break;
			case 32u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
