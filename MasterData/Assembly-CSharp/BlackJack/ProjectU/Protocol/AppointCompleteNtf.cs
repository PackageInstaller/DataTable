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
	public AppointCompleteNtf(AppointCompleteNtf p1)
		: this()
	{
		AppointId_ = p1.AppointId_;
		UseDailyRewardFunctionType_ = p1.UseDailyRewardFunctionType_;
		Rewards_ = p1.Rewards_.Clone();
		NextStartTime_ = p1.NextStartTime_;
		AutoUseEnergyFishCount_ = p1.AutoUseEnergyFishCount_;
		AutoUseBoxEnergyCount_ = p1.AutoUseBoxEnergyCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AppointCompleteNtf Clone()
	{
		return new AppointCompleteNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AppointCompleteNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(AppointCompleteNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AppointId != p1.AppointId)
		{
			return false;
		}
		if (UseDailyRewardFunctionType != p1.UseDailyRewardFunctionType)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (NextStartTime != p1.NextStartTime)
		{
			return false;
		}
		if (AutoUseEnergyFishCount != p1.AutoUseEnergyFishCount)
		{
			return false;
		}
		if (AutoUseBoxEnergyCount != p1.AutoUseBoxEnergyCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (AppointId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AppointId);
		}
		if (UseDailyRewardFunctionType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UseDailyRewardFunctionType);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (NextStartTime != 0L)
		{
			p1.WriteRawTag(80);
			p1.WriteInt64(NextStartTime);
		}
		if (AutoUseEnergyFishCount != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(AutoUseEnergyFishCount);
		}
		if (AutoUseBoxEnergyCount != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(AutoUseBoxEnergyCount);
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
	public void MergeFrom(AppointCompleteNtf p1)
	{
		if (p1 != null)
		{
			if (p1.AppointId != 0)
			{
				AppointId = p1.AppointId;
			}
			if (p1.UseDailyRewardFunctionType != 0)
			{
				UseDailyRewardFunctionType = p1.UseDailyRewardFunctionType;
			}
			Rewards_.Add(p1.Rewards_);
			if (p1.NextStartTime != 0L)
			{
				NextStartTime = p1.NextStartTime;
			}
			if (p1.AutoUseEnergyFishCount != 0)
			{
				AutoUseEnergyFishCount = p1.AutoUseEnergyFishCount;
			}
			if (p1.AutoUseBoxEnergyCount != 0)
			{
				AutoUseBoxEnergyCount = p1.AutoUseBoxEnergyCount;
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
				AppointId = p1.ReadInt32();
				break;
			case 16u:
				UseDailyRewardFunctionType = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 80u:
				NextStartTime = p1.ReadInt64();
				break;
			case 88u:
				AutoUseEnergyFishCount = p1.ReadInt32();
				break;
			case 96u:
				AutoUseBoxEnergyCount = p1.ReadInt32();
				break;
			}
		}
	}
}
