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
	public BackFlowActivityMissionRewardReq(BackFlowActivityMissionRewardReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		ClaimIndex_ = p1.ClaimIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BackFlowActivityMissionRewardReq Clone()
	{
		return new BackFlowActivityMissionRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BackFlowActivityMissionRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BackFlowActivityMissionRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (ClaimIndex != p1.ClaimIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (ClaimIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ClaimIndex);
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
	public void MergeFrom(BackFlowActivityMissionRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.ClaimIndex != 0)
			{
				ClaimIndex = p1.ClaimIndex;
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
				InstanceId = p1.ReadUInt64();
				break;
			case 16u:
				ClaimIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
