using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProProcessingMissionInfo : IMessage<ProProcessingMissionInfo>, IMessage, IEquatable<ProProcessingMissionInfo>, IDeepCloneable<ProProcessingMissionInfo>
{
	private static readonly MessageParser<ProProcessingMissionInfo> _parser = new MessageParser<ProProcessingMissionInfo>(() => new ProProcessingMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CompletedWaitConfirmFieldNumber = 3;

	private bool CompletedWaitConfirm_;

	public const int ProgressFieldNumber = 4;

	private int Progress_;

	public const int RewardLockTimeFieldNumber = 5;

	private long RewardLockTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProProcessingMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(100);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool CompletedWaitConfirm
	{
		get
		{
			return CompletedWaitConfirm_;
		}
		set
		{
			CompletedWaitConfirm_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Progress
	{
		get
		{
			return Progress_;
		}
		set
		{
			Progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RewardLockTime
	{
		get
		{
			return RewardLockTime_;
		}
		set
		{
			RewardLockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProProcessingMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProProcessingMissionInfo(ProProcessingMissionInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		CompletedWaitConfirm_ = p1.CompletedWaitConfirm_;
		Progress_ = p1.Progress_;
		RewardLockTime_ = p1.RewardLockTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProcessingMissionInfo Clone()
	{
		return new ProProcessingMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProProcessingMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProcessingMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (CompletedWaitConfirm != p1.CompletedWaitConfirm)
		{
			return false;
		}
		if (Progress != p1.Progress)
		{
			return false;
		}
		if (RewardLockTime != p1.RewardLockTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (CompletedWaitConfirm)
		{
			num ^= CompletedWaitConfirm.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (RewardLockTime != 0L)
		{
			num ^= RewardLockTime.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		if (CompletedWaitConfirm)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(CompletedWaitConfirm);
		}
		if (Progress != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Progress);
		}
		if (RewardLockTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(RewardLockTime);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (CompletedWaitConfirm)
		{
			num += 2;
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (RewardLockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardLockTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProProcessingMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.CompletedWaitConfirm)
			{
				CompletedWaitConfirm = p1.CompletedWaitConfirm;
			}
			if (p1.Progress != 0)
			{
				Progress = p1.Progress;
			}
			if (p1.RewardLockTime != 0L)
			{
				RewardLockTime = p1.RewardLockTime;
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
				Id = p1.ReadInt32();
				break;
			case 24u:
				CompletedWaitConfirm = p1.ReadBool();
				break;
			case 32u:
				Progress = p1.ReadInt32();
				break;
			case 40u:
				RewardLockTime = p1.ReadInt64();
				break;
			}
		}
	}
}
