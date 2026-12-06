using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class COMBAT_SC_SyncStart : IMessage<COMBAT_SC_SyncStart>, IMessage, IEquatable<COMBAT_SC_SyncStart>, IDeepCloneable<COMBAT_SC_SyncStart>
{
	private static readonly MessageParser<COMBAT_SC_SyncStart> _parser = new MessageParser<COMBAT_SC_SyncStart>(() => new COMBAT_SC_SyncStart());

	private UnknownFieldSet _unknownFields;

	public const int StartFieldNumber = 1;

	private bool start_;

	public const int FrameTimeFieldNumber = 2;

	private long frameTime_;

	public const int SaltFieldNumber = 3;

	private string salt_ = "";

	public const int CountStartFieldNumber = 4;

	private int countStart_;

	public const int ReviveCountFieldNumber = 5;

	private int reviveCount_;

	[DebuggerNonUserCode]
	public static MessageParser<COMBAT_SC_SyncStart> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool Start
	{
		get
		{
			return start_;
		}
		set
		{
			start_ = value;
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
	public string Salt
	{
		get
		{
			return salt_;
		}
		set
		{
			salt_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int CountStart
	{
		get
		{
			return countStart_;
		}
		set
		{
			countStart_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ReviveCount
	{
		get
		{
			return reviveCount_;
		}
		set
		{
			reviveCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_SyncStart()
	{
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_SyncStart(COMBAT_SC_SyncStart other)
		: this()
	{
		start_ = other.start_;
		frameTime_ = other.frameTime_;
		salt_ = other.salt_;
		countStart_ = other.countStart_;
		reviveCount_ = other.reviveCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public COMBAT_SC_SyncStart Clone()
	{
		return new COMBAT_SC_SyncStart(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as COMBAT_SC_SyncStart);
	}

	[DebuggerNonUserCode]
	public bool Equals(COMBAT_SC_SyncStart other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Start != other.Start)
		{
			return false;
		}
		if (FrameTime != other.FrameTime)
		{
			return false;
		}
		if (Salt != other.Salt)
		{
			return false;
		}
		if (CountStart != other.CountStart)
		{
			return false;
		}
		if (ReviveCount != other.ReviveCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Start)
		{
			num ^= Start.GetHashCode();
		}
		if (FrameTime != 0L)
		{
			num ^= FrameTime.GetHashCode();
		}
		if (Salt.Length != 0)
		{
			num ^= Salt.GetHashCode();
		}
		if (CountStart != 0)
		{
			num ^= CountStart.GetHashCode();
		}
		if (ReviveCount != 0)
		{
			num ^= ReviveCount.GetHashCode();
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
		if (Start)
		{
			output.WriteRawTag(8);
			output.WriteBool(Start);
		}
		if (FrameTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(FrameTime);
		}
		if (Salt.Length != 0)
		{
			output.WriteRawTag(26);
			output.WriteString(Salt);
		}
		if (CountStart != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(CountStart);
		}
		if (ReviveCount != 0)
		{
			output.WriteRawTag(40);
			output.WriteInt32(ReviveCount);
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
		if (Start)
		{
			num += 2;
		}
		if (FrameTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FrameTime);
		}
		if (Salt.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Salt);
		}
		if (CountStart != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CountStart);
		}
		if (ReviveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(COMBAT_SC_SyncStart other)
	{
		if (other != null)
		{
			if (other.Start)
			{
				Start = other.Start;
			}
			if (other.FrameTime != 0L)
			{
				FrameTime = other.FrameTime;
			}
			if (other.Salt.Length != 0)
			{
				Salt = other.Salt;
			}
			if (other.CountStart != 0)
			{
				CountStart = other.CountStart;
			}
			if (other.ReviveCount != 0)
			{
				ReviveCount = other.ReviveCount;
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
				Start = input.ReadBool();
				break;
			case 16u:
				FrameTime = input.ReadInt64();
				break;
			case 26u:
				Salt = input.ReadString();
				break;
			case 32u:
				CountStart = input.ReadInt32();
				break;
			case 40u:
				ReviveCount = input.ReadInt32();
				break;
			}
		}
	}
}
