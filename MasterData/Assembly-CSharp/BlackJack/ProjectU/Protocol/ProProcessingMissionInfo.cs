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
	public ProProcessingMissionInfo(ProProcessingMissionInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		CompletedWaitConfirm_ = _1.CompletedWaitConfirm_;
		Progress_ = _1.Progress_;
		RewardLockTime_ = _1.RewardLockTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProProcessingMissionInfo Clone()
	{
		return new ProProcessingMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProProcessingMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProProcessingMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (CompletedWaitConfirm != _1.CompletedWaitConfirm)
		{
			return false;
		}
		if (Progress != _1.Progress)
		{
			return false;
		}
		if (RewardLockTime != _1.RewardLockTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		if (CompletedWaitConfirm)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(CompletedWaitConfirm);
		}
		if (Progress != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Progress);
		}
		if (RewardLockTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(RewardLockTime);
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
	public void MergeFrom(ProProcessingMissionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.CompletedWaitConfirm)
			{
				CompletedWaitConfirm = _1.CompletedWaitConfirm;
			}
			if (_1.Progress != 0)
			{
				Progress = _1.Progress;
			}
			if (_1.RewardLockTime != 0L)
			{
				RewardLockTime = _1.RewardLockTime;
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
				Id = _1.ReadInt32();
				break;
			case 24u:
				CompletedWaitConfirm = _1.ReadBool();
				break;
			case 32u:
				Progress = _1.ReadInt32();
				break;
			case 40u:
				RewardLockTime = _1.ReadInt64();
				break;
			}
		}
	}
}
