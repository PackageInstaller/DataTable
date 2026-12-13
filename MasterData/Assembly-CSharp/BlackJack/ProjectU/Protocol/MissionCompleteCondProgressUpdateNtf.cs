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
	public MissionCompleteCondProgressUpdateNtf(MissionCompleteCondProgressUpdateNtf _1)
		: this()
	{
		MissionConfigId_ = _1.MissionConfigId_;
		CondIndex_ = _1.CondIndex_;
		CondProgress_ = _1.CondProgress_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompleteCondProgressUpdateNtf Clone()
	{
		return new MissionCompleteCondProgressUpdateNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionCompleteCondProgressUpdateNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompleteCondProgressUpdateNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (MissionConfigId != _1.MissionConfigId)
		{
			return false;
		}
		if (CondIndex != _1.CondIndex)
		{
			return false;
		}
		if (CondProgress != _1.CondProgress)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (MissionConfigId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(MissionConfigId);
		}
		if (CondIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CondIndex);
		}
		if (CondProgress != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CondProgress);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(MissionCompleteCondProgressUpdateNtf _1)
	{
		if (_1 != null)
		{
			if (_1.MissionConfigId != 0)
			{
				MissionConfigId = _1.MissionConfigId;
			}
			if (_1.CondIndex != 0)
			{
				CondIndex = _1.CondIndex;
			}
			if (_1.CondProgress != 0)
			{
				CondProgress = _1.CondProgress;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				MissionConfigId = _1.ReadInt32();
				break;
			case 16u:
				CondIndex = _1.ReadInt32();
				break;
			case 24u:
				CondProgress = _1.ReadInt32();
				break;
			}
		}
	}
}
