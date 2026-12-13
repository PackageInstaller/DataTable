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
	public ProAppointRewardInfo(ProAppointRewardInfo _1)
		: this()
	{
		Rewards_ = _1.Rewards_.Clone();
		IsDailyReward_ = _1.IsDailyReward_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAppointRewardInfo Clone()
	{
		return new ProAppointRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAppointRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAppointRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (IsDailyReward != _1.IsDailyReward)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (IsDailyReward)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsDailyReward);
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
	public void MergeFrom(ProAppointRewardInfo _1)
	{
		if (_1 != null)
		{
			Rewards_.Add(_1.Rewards_);
			if (_1.IsDailyReward)
			{
				IsDailyReward = _1.IsDailyReward;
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
			case 10u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 16u:
				IsDailyReward = _1.ReadBool();
				break;
			}
		}
	}
}
