using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionCompleteCondProgressUpdateNtf : IMessage<MissionCompleteCondProgressUpdateNtf>, IMessage, IEquatable<MissionCompleteCondProgressUpdateNtf>, IDeepCloneable<MissionCompleteCondProgressUpdateNtf>
{
	private static readonly MessageParser<MissionCompleteCondProgressUpdateNtf> _parser = new MessageParser<MissionCompleteCondProgressUpdateNtf>(() => new MissionCompleteCondProgressUpdateNtf());

	private UnknownFieldSet _unknownFields;

	public const int MissionConfigIdFieldNumber = 1;

	private int MissionConfigId_;

	public const int CondIndexFieldNumber = 2;

	private int CondIndex_;

	public const int CondProgressFieldNumber = 3;

	private int CondProgress_;

	[DebuggerNonUserCode]
	public static MessageParser<MissionCompleteCondProgressUpdateNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int MissionConfigId
	{
		get
		{
			return MissionConfigId_;
		}
		set
		{
			MissionConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondIndex
	{
		get
		{
			return CondIndex_;
		}
		set
		{
			CondIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondProgress
	{
		get
		{
			return CondProgress_;
		}
		set
		{
			CondProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MissionCompleteCondProgressUpdateNtf()
	{
	}

	[DebuggerNonUserCode]
	public MissionCompleteCondProgressUpdateNtf(MissionCompleteCondProgressUpdateNtf p1)
		: this()
	{
		MissionConfigId_ = p1.MissionConfigId_;
		CondIndex_ = p1.CondIndex_;
		CondProgress_ = p1.CondProgress_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompleteCondProgressUpdateNtf Clone()
	{
		return new MissionCompleteCondProgressUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionCompleteCondProgressUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompleteCondProgressUpdateNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (MissionConfigId != p1.MissionConfigId)
		{
			return false;
		}
		if (CondIndex != p1.CondIndex)
		{
			return false;
		}
		if (CondProgress != p1.CondProgress)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MissionConfigId != 0)
		{
			num ^= MissionConfigId.GetHashCode();
		}
		if (CondIndex != 0)
		{
			num ^= CondIndex.GetHashCode();
		}
		if (CondProgress != 0)
		{
			num ^= CondProgress.GetHashCode();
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
		if (MissionConfigId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(MissionConfigId);
		}
		if (CondIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CondIndex);
		}
		if (CondProgress != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CondProgress);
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
		if (MissionConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionConfigId);
		}
		if (CondIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondIndex);
		}
		if (CondProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondProgress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionCompleteCondProgressUpdateNtf p1)
	{
		if (p1 != null)
		{
			if (p1.MissionConfigId != 0)
			{
				MissionConfigId = p1.MissionConfigId;
			}
			if (p1.CondIndex != 0)
			{
				CondIndex = p1.CondIndex;
			}
			if (p1.CondProgress != 0)
			{
				CondProgress = p1.CondProgress;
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
				MissionConfigId = p1.ReadInt32();
				break;
			case 16u:
				CondIndex = p1.ReadInt32();
				break;
			case 24u:
				CondProgress = p1.ReadInt32();
				break;
			}
		}
	}
}
