using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRechargeBenefitOperationalActivityInfo : IMessage<ProRechargeBenefitOperationalActivityInfo>, IMessage, IEquatable<ProRechargeBenefitOperationalActivityInfo>, IDeepCloneable<ProRechargeBenefitOperationalActivityInfo>
{
	private static readonly MessageParser<ProRechargeBenefitOperationalActivityInfo> _parser = new MessageParser<ProRechargeBenefitOperationalActivityInfo>(() => new ProRechargeBenefitOperationalActivityInfo());

	private UnknownFieldSet _unknownFields;

	public const int IsCanGetFieldNumber = 1;

	private bool IsCanGet_;

	public const int RechargeMoneyCountFieldNumber = 2;

	private long RechargeMoneyCount_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProItemInfo.Parser);

	private readonly RepeatedField<ProItemInfo> Rewards_ = new RepeatedField<ProItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRechargeBenefitOperationalActivityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(151);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool IsCanGet
	{
		get
		{
			return IsCanGet_;
		}
		set
		{
			IsCanGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long RechargeMoneyCount
	{
		get
		{
			return RechargeMoneyCount_;
		}
		set
		{
			RechargeMoneyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ProRechargeBenefitOperationalActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRechargeBenefitOperationalActivityInfo(ProRechargeBenefitOperationalActivityInfo _1)
		: this()
	{
		IsCanGet_ = _1.IsCanGet_;
		RechargeMoneyCount_ = _1.RechargeMoneyCount_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRechargeBenefitOperationalActivityInfo Clone()
	{
		return new ProRechargeBenefitOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRechargeBenefitOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRechargeBenefitOperationalActivityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (IsCanGet != _1.IsCanGet)
		{
			return false;
		}
		if (RechargeMoneyCount != _1.RechargeMoneyCount)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IsCanGet)
		{
			num ^= IsCanGet.GetHashCode();
		}
		if (RechargeMoneyCount != 0L)
		{
			num ^= RechargeMoneyCount.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (IsCanGet)
		{
			_1.WriteRawTag(8);
			_1.WriteBool(IsCanGet);
		}
		if (RechargeMoneyCount != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(RechargeMoneyCount);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IsCanGet)
		{
			num += 2;
		}
		if (RechargeMoneyCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RechargeMoneyCount);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRechargeBenefitOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.IsCanGet)
			{
				IsCanGet = _1.IsCanGet;
			}
			if (_1.RechargeMoneyCount != 0L)
			{
				RechargeMoneyCount = _1.RechargeMoneyCount;
			}
			Rewards_.Add(_1.Rewards_);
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
				IsCanGet = _1.ReadBool();
				break;
			case 16u:
				RechargeMoneyCount = _1.ReadInt64();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
