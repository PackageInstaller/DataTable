using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaBattleSectionSweepReq : IMessage<UnrealSeaBattleSectionSweepReq>, IMessage, IEquatable<UnrealSeaBattleSectionSweepReq>, IDeepCloneable<UnrealSeaBattleSectionSweepReq>
{
	private static readonly MessageParser<UnrealSeaBattleSectionSweepReq> _parser = new MessageParser<UnrealSeaBattleSectionSweepReq>(() => new UnrealSeaBattleSectionSweepReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int ActivityId_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaBattleSectionSweepReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionSweepReq()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionSweepReq(UnrealSeaBattleSectionSweepReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		LevelId_ = p1.LevelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionSweepReq Clone()
	{
		return new UnrealSeaBattleSectionSweepReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnrealSeaBattleSectionSweepReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaBattleSectionSweepReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ActivityId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaBattleSectionSweepReq p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ActivityId = p1.ReadInt32();
				break;
			case 16u:
				LevelId = p1.ReadInt32();
				break;
			}
		}
	}
}
