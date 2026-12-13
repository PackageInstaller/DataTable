using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MissionCompletedConfirmAck : IMessage<MissionCompletedConfirmAck>, IMessage, IEquatable<MissionCompletedConfirmAck>, IDeepCloneable<MissionCompletedConfirmAck>
{
	private static readonly MessageParser<MissionCompletedConfirmAck> _parser = new MessageParser<MissionCompletedConfirmAck>(() => new MissionCompletedConfirmAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int MissionConfigIdFieldNumber = 2;

	private int MissionConfigId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int NoviceSpeedRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<MissionCompletedConfirmAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MissionReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NoviceSpeedRewards => NoviceSpeedRewards_;

	[DebuggerNonUserCode]
	public MissionCompletedConfirmAck()
	{
	}

	[DebuggerNonUserCode]
	public MissionCompletedConfirmAck(MissionCompletedConfirmAck _1)
		: this()
	{
		Result_ = _1.Result_;
		MissionConfigId_ = _1.MissionConfigId_;
		Rewards_ = _1.Rewards_.Clone();
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MissionCompletedConfirmAck Clone()
	{
		return new MissionCompletedConfirmAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MissionCompletedConfirmAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(MissionCompletedConfirmAck _1)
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
		if (MissionConfigId != _1.MissionConfigId)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (MissionConfigId != 0)
		{
			num ^= MissionConfigId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (MissionConfigId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(MissionConfigId);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		if (MissionConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionConfigId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MissionCompletedConfirmAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.MissionConfigId != 0)
			{
				MissionConfigId = _1.MissionConfigId;
			}
			Rewards_.Add(_1.Rewards_);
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
				MissionConfigId = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 34u:
				NoviceSpeedRewards_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
