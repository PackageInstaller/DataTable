using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetHomeTravelAchievementRewardAck : IMessage<GetHomeTravelAchievementRewardAck>, IMessage, IEquatable<GetHomeTravelAchievementRewardAck>, IDeepCloneable<GetHomeTravelAchievementRewardAck>
{
	private static readonly MessageParser<GetHomeTravelAchievementRewardAck> _parser = new MessageParser<GetHomeTravelAchievementRewardAck>(() => new GetHomeTravelAchievementRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AchievementIdFieldNumber = 2;

	private int AchievementId_;

	public const int RewardFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GetHomeTravelAchievementRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(51);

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
	public int AchievementId
	{
		get
		{
			return AchievementId_;
		}
		set
		{
			AchievementId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public GetHomeTravelAchievementRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public GetHomeTravelAchievementRewardAck(GetHomeTravelAchievementRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AchievementId_ = p1.AchievementId_;
		Reward_ = p1.Reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetHomeTravelAchievementRewardAck Clone()
	{
		return new GetHomeTravelAchievementRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetHomeTravelAchievementRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetHomeTravelAchievementRewardAck p1)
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
		if (AchievementId != p1.AchievementId)
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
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
		if (AchievementId != 0)
		{
			num ^= AchievementId.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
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
		if (AchievementId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(AchievementId);
		}
		Reward_.WriteTo(p1, _repeated_Reward_codec);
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
		if (AchievementId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementId);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetHomeTravelAchievementRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.AchievementId != 0)
			{
				AchievementId = p1.AchievementId;
			}
			Reward_.Add(p1.Reward_);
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
				AchievementId = p1.ReadInt32();
				break;
			case 26u:
				Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				break;
			}
		}
	}
}
