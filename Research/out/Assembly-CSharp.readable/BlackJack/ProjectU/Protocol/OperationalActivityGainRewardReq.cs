using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OperationalActivityGainRewardReq : IMessage<OperationalActivityGainRewardReq>, IMessage, IEquatable<OperationalActivityGainRewardReq>, IDeepCloneable<OperationalActivityGainRewardReq>
{
	private static readonly MessageParser<OperationalActivityGainRewardReq> _parser = new MessageParser<OperationalActivityGainRewardReq>(() => new OperationalActivityGainRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int MissionIndexFieldNumber = 2;

	private int MissionIndex_;

	public const int RewardExtFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_RewardExt_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> RewardExt_ = new RepeatedField<ProDictionary>();

	[DebuggerNonUserCode]
	public static MessageParser<OperationalActivityGainRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(2);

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
	public int MissionIndex
	{
		get
		{
			return MissionIndex_;
		}
		set
		{
			MissionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> RewardExt => RewardExt_;

	[DebuggerNonUserCode]
	public OperationalActivityGainRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public OperationalActivityGainRewardReq(OperationalActivityGainRewardReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		MissionIndex_ = p1.MissionIndex_;
		RewardExt_ = p1.RewardExt_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OperationalActivityGainRewardReq Clone()
	{
		return new OperationalActivityGainRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OperationalActivityGainRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(OperationalActivityGainRewardReq p1)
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
		if (MissionIndex != p1.MissionIndex)
		{
			return false;
		}
		if (!RewardExt_.Equals(p1.RewardExt_))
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
		if (MissionIndex != 0)
		{
			num ^= MissionIndex.GetHashCode();
		}
		num ^= RewardExt_.GetHashCode();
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
		if (MissionIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MissionIndex);
		}
		RewardExt_.WriteTo(p1, _repeated_RewardExt_codec);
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
		if (MissionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionIndex);
		}
		num += RewardExt_.CalculateSize(_repeated_RewardExt_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OperationalActivityGainRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.MissionIndex != 0)
			{
				MissionIndex = p1.MissionIndex;
			}
			RewardExt_.Add(p1.RewardExt_);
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
				MissionIndex = p1.ReadInt32();
				break;
			case 26u:
				RewardExt_.AddEntriesFrom(p1, _repeated_RewardExt_codec);
				break;
			}
		}
	}
}
