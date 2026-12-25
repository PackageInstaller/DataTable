using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionCompletedAllConfirmAck : IMessage<MissionCompletedAllConfirmAck>, IMessage, IEquatable<MissionCompletedAllConfirmAck>, IDeepCloneable<MissionCompletedAllConfirmAck>
{
	private static readonly MessageParser<MissionCompletedAllConfirmAck> _parser = new MessageParser<MissionCompletedAllConfirmAck>(() => new MissionCompletedAllConfirmAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MissionTypeFieldNumber = 2;

	private int MissionType_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int MissionListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> MissionList_ = new RepeatedField<int>();

	public const int NoviceSpeedRewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<MissionCompletedAllConfirmAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionType
	{
		get
		{
			return MissionType_;
		}
		set
		{
			MissionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NoviceSpeedRewards => NoviceSpeedRewards_;

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmAck()
	{
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmAck(MissionCompletedAllConfirmAck p1)
		: this()
	{
		Result_ = p1.Result_;
		MissionType_ = p1.MissionType_;
		Rewards_ = p1.Rewards_.Clone();
		MissionList_ = p1.MissionList_.Clone();
		NoviceSpeedRewards_ = p1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmAck Clone()
	{
		return new MissionCompletedAllConfirmAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MissionCompletedAllConfirmAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedAllConfirmAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (MissionType != p1.MissionType)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!MissionList_.Equals(p1.MissionList_))
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(p1.NoviceSpeedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (MissionType != 0)
		{
			num ^= MissionType.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= MissionList_.GetHashCode();
		num ^= NoviceSpeedRewards_.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (MissionType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MissionType);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		MissionList_.WriteTo(p1, _repeated_MissionList_codec);
		NoviceSpeedRewards_.WriteTo(p1, _repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (MissionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionType);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionCompletedAllConfirmAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.MissionType != 0)
			{
				MissionType = p1.MissionType;
			}
			Rewards_.Add(p1.Rewards_);
			MissionList_.Add(p1.MissionList_);
			NoviceSpeedRewards_.Add(p1.NoviceSpeedRewards_);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				MissionType = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 32u:
			case 34u:
				MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
				break;
			case 42u:
				NoviceSpeedRewards_.AddEntriesFrom(p1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
