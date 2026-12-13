using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BackFlowActivityMissionRewardReq : IMessage<BackFlowActivityMissionRewardReq>, IMessage, IEquatable<BackFlowActivityMissionRewardReq>, IDeepCloneable<BackFlowActivityMissionRewardReq>
{
	private static readonly MessageParser<BackFlowActivityMissionRewardReq> _parser = new MessageParser<BackFlowActivityMissionRewardReq>(() => new BackFlowActivityMissionRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int ClaimIndexFieldNumber = 2;

	private int ClaimIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<BackFlowActivityMissionRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ClaimIndex
	{
		get
		{
			return ClaimIndex_;
		}
		set
		{
			ClaimIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BackFlowActivityMissionRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public BackFlowActivityMissionRewardReq(BackFlowActivityMissionRewardReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		ClaimIndex_ = _1.ClaimIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowActivityMissionRewardReq Clone()
	{
		return new BackFlowActivityMissionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BackFlowActivityMissionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowActivityMissionRewardReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (ClaimIndex != _1.ClaimIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (ClaimIndex != 0)
		{
			num ^= ClaimIndex.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (ClaimIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ClaimIndex);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (ClaimIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClaimIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BackFlowActivityMissionRewardReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstanceId != 0L)
			{
				InstanceId = _1.InstanceId;
			}
			if (_1.ClaimIndex != 0)
			{
				ClaimIndex = _1.ClaimIndex;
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
				InstanceId = _1.ReadUInt64();
				break;
			case 16u:
				ClaimIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
