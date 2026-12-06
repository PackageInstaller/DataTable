using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class COMBAT_SC_PackedFrame : IMessage<COMBAT_SC_PackedFrame>, IMessage, IEquatable<COMBAT_SC_PackedFrame>, IDeepCloneable<COMBAT_SC_PackedFrame>
{
	private static readonly MessageParser<COMBAT_SC_PackedFrame> _parser = new MessageParser<COMBAT_SC_PackedFrame>(() => new COMBAT_SC_PackedFrame());

	private UnknownFieldSet _unknownFields;

	public const int FrameInfoFieldNumber = 1;

	private FrameInfo frameInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<COMBAT_SC_PackedFrame> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public FrameInfo FrameInfo
	{
		get
		{
			return frameInfo_;
		}
		set
		{
			frameInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_PackedFrame()
	{
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_PackedFrame(COMBAT_SC_PackedFrame other)
		: this()
	{
		frameInfo_ = ((other.frameInfo_ != null) ? other.frameInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_PackedFrame Clone()
	{
		return new COMBAT_SC_PackedFrame(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as COMBAT_SC_PackedFrame);
	}

	[DebuggerNonUserCode]
	public bool Equals(COMBAT_SC_PackedFrame other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FrameInfo, other.FrameInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (frameInfo_ != null)
		{
			num ^= FrameInfo.GetHashCode();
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
		if (frameInfo_ != null)
		{
			output.WriteRawTag(10);
			output.WriteMessage(FrameInfo);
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
		if (frameInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FrameInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COMBAT_SC_PackedFrame other)
	{
		if (other == null)
		{
			return;
		}
		if (other.frameInfo_ != null)
		{
			if (frameInfo_ == null)
			{
				FrameInfo = new FrameInfo();
			}
			FrameInfo.MergeFrom(other.FrameInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				continue;
			}
			if (frameInfo_ == null)
			{
				FrameInfo = new FrameInfo();
			}
			input.ReadMessage(FrameInfo);
		}
	}
}
