using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AppointCompleteNtf : IMessage<AppointCompleteNtf>, IMessage, IEquatable<AppointCompleteNtf>, IDeepCloneable<AppointCompleteNtf>
{
	private static readonly MessageParser<AppointCompleteNtf> _parser = new MessageParser<AppointCompleteNtf>(() => new AppointCompleteNtf());

	private UnknownFieldSet _unknownFields;

	public const int AppointIdFieldNumber = 1;

	private int AppointId_;

	public const int UseDailyRewardFunctionTypeFieldNumber = 2;

	private int UseDailyRewardFunctionType_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int NextStartTimeFieldNumber = 10;

	private long NextStartTime_;

	public const int AutoUseEnergyFishCountFieldNumber = 11;

	private int AutoUseEnergyFishCount_;

	public const int AutoUseBoxEnergyCountFieldNumber = 12;

	private int AutoUseBoxEnergyCount_;

	[DebuggerNonUserCode]
	public static MessageParser<AppointCompleteNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AppointReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AppointId
	{
		get
		{
			return AppointId_;
		}
		set
		{
			AppointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseDailyRewardFunctionType
	{
		get
		{
			return UseDailyRewardFunctionType_;
		}
		set
		{
			UseDailyRewardFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public long NextStartTime
	{
		get
		{
			return NextStartTime_;
		}
		set
		{
			NextStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoUseEnergyFishCount
	{
		get
		{
			return AutoUseEnergyFishCount_;
		}
		set
		{
			AutoUseEnergyFishCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AutoUseBoxEnergyCount
	{
		get
		{
			return AutoUseBoxEnergyCount_;
		}
		set
		{
			AutoUseBoxEnergyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AppointCompleteNtf()
	{
	}

	[DebuggerNonUserCode]
	public AppointCompleteNtf(AppointCompleteNtf _1)
		: this()
	{
		AppointId_ = _1.AppointId_;
		UseDailyRewardFunctionType_ = _1.UseDailyRewardFunctionType_;
		Rewards_ = _1.Rewards_.Clone();
		NextStartTime_ = _1.NextStartTime_;
		AutoUseEnergyFishCount_ = _1.AutoUseEnergyFishCount_;
		AutoUseBoxEnergyCount_ = _1.AutoUseBoxEnergyCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointCompleteNtf Clone()
	{
		return new AppointCompleteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as AppointCompleteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointCompleteNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AppointId != _1.AppointId)
		{
			return false;
		}
		if (UseDailyRewardFunctionType != _1.UseDailyRewardFunctionType)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (NextStartTime != _1.NextStartTime)
		{
			return false;
		}
		if (AutoUseEnergyFishCount != _1.AutoUseEnergyFishCount)
		{
			return false;
		}
		if (AutoUseBoxEnergyCount != _1.AutoUseBoxEnergyCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AppointId != 0)
		{
			num ^= AppointId.GetHashCode();
		}
		if (UseDailyRewardFunctionType != 0)
		{
			num ^= UseDailyRewardFunctionType.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		if (NextStartTime != 0L)
		{
			num ^= NextStartTime.GetHashCode();
		}
		if (AutoUseEnergyFishCount != 0)
		{
			num ^= AutoUseEnergyFishCount.GetHashCode();
		}
		if (AutoUseBoxEnergyCount != 0)
		{
			num ^= AutoUseBoxEnergyCount.GetHashCode();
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
		if (AppointId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AppointId);
		}
		if (UseDailyRewardFunctionType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UseDailyRewardFunctionType);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (NextStartTime != 0L)
		{
			_1.WriteRawTag(80);
			_1.WriteInt64(NextStartTime);
		}
		if (AutoUseEnergyFishCount != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(AutoUseEnergyFishCount);
		}
		if (AutoUseBoxEnergyCount != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(AutoUseBoxEnergyCount);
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
		if (AppointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AppointId);
		}
		if (UseDailyRewardFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseDailyRewardFunctionType);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (NextStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextStartTime);
		}
		if (AutoUseEnergyFishCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoUseEnergyFishCount);
		}
		if (AutoUseBoxEnergyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AutoUseBoxEnergyCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AppointCompleteNtf _1)
	{
		if (_1 != null)
		{
			if (_1.AppointId != 0)
			{
				AppointId = _1.AppointId;
			}
			if (_1.UseDailyRewardFunctionType != 0)
			{
				UseDailyRewardFunctionType = _1.UseDailyRewardFunctionType;
			}
			Rewards_.Add(_1.Rewards_);
			if (_1.NextStartTime != 0L)
			{
				NextStartTime = _1.NextStartTime;
			}
			if (_1.AutoUseEnergyFishCount != 0)
			{
				AutoUseEnergyFishCount = _1.AutoUseEnergyFishCount;
			}
			if (_1.AutoUseBoxEnergyCount != 0)
			{
				AutoUseBoxEnergyCount = _1.AutoUseBoxEnergyCount;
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
				AppointId = _1.ReadInt32();
				break;
			case 16u:
				UseDailyRewardFunctionType = _1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 80u:
				NextStartTime = _1.ReadInt64();
				break;
			case 88u:
				AutoUseEnergyFishCount = _1.ReadInt32();
				break;
			case 96u:
				AutoUseBoxEnergyCount = _1.ReadInt32();
				break;
			}
		}
	}
}
