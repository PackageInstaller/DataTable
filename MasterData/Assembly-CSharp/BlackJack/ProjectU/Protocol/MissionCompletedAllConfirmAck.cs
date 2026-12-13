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
	public MissionCompletedAllConfirmAck(MissionCompletedAllConfirmAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MissionType_ = _1.MissionType_;
		Rewards_ = _1.Rewards_.Clone();
		MissionList_ = _1.MissionList_.Clone();
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedAllConfirmAck Clone()
	{
		return new MissionCompletedAllConfirmAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionCompletedAllConfirmAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedAllConfirmAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (MissionType != _1.MissionType)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!MissionList_.Equals(_1.MissionList_))
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(_1.NoviceSpeedRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (MissionType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MissionType);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		MissionList_.WriteTo(_1, _repeated_MissionList_codec);
		NoviceSpeedRewards_.WriteTo(_1, _repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(MissionCompletedAllConfirmAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MissionType != 0)
			{
				MissionType = _1.MissionType;
			}
			Rewards_.Add(_1.Rewards_);
			MissionList_.Add(_1.MissionList_);
			NoviceSpeedRewards_.Add(_1.NoviceSpeedRewards_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				MissionType = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 32u:
			case 34u:
				MissionList_.AddEntriesFrom(_1, _repeated_MissionList_codec);
				break;
			case 42u:
				NoviceSpeedRewards_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
