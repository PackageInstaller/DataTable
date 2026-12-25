using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAppointRewardInfo : IMessage<ProAppointRewardInfo>, IMessage, IEquatable<ProAppointRewardInfo>, IDeepCloneable<ProAppointRewardInfo>
{
	private static readonly MessageParser<ProAppointRewardInfo> _parser = new MessageParser<ProAppointRewardInfo>(() => new ProAppointRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int RewardsFieldNumber = 1;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(10u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int IsDailyRewardFieldNumber = 2;

	private bool IsDailyReward_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAppointRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(72);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public bool IsDailyReward
	{
		get
		{
			return IsDailyReward_;
		}
		set
		{
			IsDailyReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAppointRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAppointRewardInfo(ProAppointRewardInfo p1)
		: this()
	{
		Rewards_ = p1.Rewards_.Clone();
		IsDailyReward_ = p1.IsDailyReward_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAppointRewardInfo Clone()
	{
		return new ProAppointRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProAppointRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAppointRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (IsDailyReward != p1.IsDailyReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= Rewards_.GetHashCode();
		if (IsDailyReward)
		{
			num ^= IsDailyReward.GetHashCode();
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
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		if (IsDailyReward)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsDailyReward);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (IsDailyReward)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAppointRewardInfo p1)
	{
		if (p1 != null)
		{
			Rewards_.Add(p1.Rewards_);
			if (p1.IsDailyReward)
			{
				IsDailyReward = p1.IsDailyReward;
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
			case 10u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 16u:
				IsDailyReward = p1.ReadBool();
				break;
			}
		}
	}
}
