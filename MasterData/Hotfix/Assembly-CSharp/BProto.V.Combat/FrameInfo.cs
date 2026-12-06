using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class FrameInfo : IMessage<FrameInfo>, IMessage, IEquatable<FrameInfo>, IDeepCloneable<FrameInfo>
{
	private static readonly MessageParser<FrameInfo> _parser = new MessageParser<FrameInfo>(() => new FrameInfo());

	private UnknownFieldSet _unknownFields;

	public const int FrameIdFieldNumber = 1;

	private uint frameId_;

	public const int FrameTimeFieldNumber = 2;

	private long frameTime_;

	public const int CombatActionsFieldNumber = 3;

	private static readonly FieldCodec<CombatAction> _repeated_combatActions_codec = FieldCodec.ForMessage(26u, CombatAction.Parser);

	private readonly RepeatedField<CombatAction> combatActions_ = new RepeatedField<CombatAction>();

	[DebuggerNonUserCode]
	public static MessageParser<FrameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint FrameId
	{
		get
		{
			return frameId_;
		}
		set
		{
			frameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long FrameTime
	{
		get
		{
			return frameTime_;
		}
		set
		{
			frameTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CombatAction> CombatActions => combatActions_;

	[DebuggerNonUserCode]
	public FrameInfo()
	{
	}

	[DebuggerNonUserCode]
	public FrameInfo(FrameInfo other)
		: this()
	{
		frameId_ = other.frameId_;
		frameTime_ = other.frameTime_;
		combatActions_ = other.combatActions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public FrameInfo Clone()
	{
		return new FrameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as FrameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(FrameInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FrameId != other.FrameId)
		{
			return false;
		}
		if (FrameTime != other.FrameTime)
		{
			return false;
		}
		if (!combatActions_.Equals(other.combatActions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FrameId != 0)
		{
			num ^= FrameId.GetHashCode();
		}
		if (FrameTime != 0L)
		{
			num ^= FrameTime.GetHashCode();
		}
		num ^= combatActions_.GetHashCode();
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
		if (FrameId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(FrameId);
		}
		if (FrameTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(FrameTime);
		}
		combatActions_.WriteTo(output, _repeated_combatActions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FrameId);
		}
		if (FrameTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FrameTime);
		}
		num += combatActions_.CalculateSize(_repeated_combatActions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FrameInfo other)
	{
		if (other != null)
		{
			if (other.FrameId != 0)
			{
				FrameId = other.FrameId;
			}
			if (other.FrameTime != 0L)
			{
				FrameTime = other.FrameTime;
			}
			combatActions_.Add(other.combatActions_);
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
				FrameId = input.ReadUInt32();
				break;
			case 16u:
				FrameTime = input.ReadInt64();
				break;
			case 26u:
				combatActions_.AddEntriesFrom(input, _repeated_combatActions_codec);
				break;
			}
		}
	}
}
