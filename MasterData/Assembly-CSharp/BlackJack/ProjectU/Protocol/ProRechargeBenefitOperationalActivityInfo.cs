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
	public ProRechargeBenefitOperationalActivityInfo(ProRechargeBenefitOperationalActivityInfo p1)
		: this()
	{
		IsCanGet_ = p1.IsCanGet_;
		RechargeMoneyCount_ = p1.RechargeMoneyCount_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRechargeBenefitOperationalActivityInfo Clone()
	{
		return new ProRechargeBenefitOperationalActivityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRechargeBenefitOperationalActivityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRechargeBenefitOperationalActivityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsCanGet != p1.IsCanGet)
		{
			return false;
		}
		if (RechargeMoneyCount != p1.RechargeMoneyCount)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (IsCanGet)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsCanGet);
		}
		if (RechargeMoneyCount != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(RechargeMoneyCount);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProRechargeBenefitOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.IsCanGet)
			{
				IsCanGet = p1.IsCanGet;
			}
			if (p1.RechargeMoneyCount != 0L)
			{
				RechargeMoneyCount = p1.RechargeMoneyCount;
			}
			Rewards_.Add(p1.Rewards_);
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
				IsCanGet = p1.ReadBool();
				break;
			case 16u:
				RechargeMoneyCount = p1.ReadInt64();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
