using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ReceiveHomeDailyMissionRewardAck : IMessage<ReceiveHomeDailyMissionRewardAck>, IMessage, IEquatable<ReceiveHomeDailyMissionRewardAck>, IDeepCloneable<ReceiveHomeDailyMissionRewardAck>
{
	private static readonly MessageParser<ReceiveHomeDailyMissionRewardAck> _parser = new MessageParser<ReceiveHomeDailyMissionRewardAck>(() => new ReceiveHomeDailyMissionRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CharacterFieldNumber = 2;

	private int Character_;

	public const int RewardFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Reward_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Reward_ = new RepeatedField<ProBagItemInfo>();

	public const int ExpFieldNumber = 4;

	private int Exp_;

	[DebuggerNonUserCode]
	public static MessageParser<ReceiveHomeDailyMissionRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(61);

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
	public int Character
	{
		get
		{
			return Character_;
		}
		set
		{
			Character_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Reward => Reward_;

	[DebuggerNonUserCode]
	public int Exp
	{
		get
		{
			return Exp_;
		}
		set
		{
			Exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardAck(ReceiveHomeDailyMissionRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Character_ = p1.Character_;
		Reward_ = p1.Reward_.Clone();
		Exp_ = p1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardAck Clone()
	{
		return new ReceiveHomeDailyMissionRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ReceiveHomeDailyMissionRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReceiveHomeDailyMissionRewardAck p1)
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
		if (Character != p1.Character)
		{
			return false;
		}
		if (!Reward_.Equals(p1.Reward_))
		{
			return false;
		}
		if (Exp != p1.Exp)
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
		if (Character != 0)
		{
			num ^= Character.GetHashCode();
		}
		num ^= Reward_.GetHashCode();
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Character != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Character);
		}
		Reward_.WriteTo(p1, _repeated_Reward_codec);
		if (Exp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Exp);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (Character != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Character);
		}
		num += Reward_.CalculateSize(_repeated_Reward_codec);
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ReceiveHomeDailyMissionRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.Character != 0)
			{
				Character = p1.Character;
			}
			Reward_.Add(p1.Reward_);
			if (p1.Exp != 0)
			{
				Exp = p1.Exp;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				Character = p1.ReadInt32();
				break;
			case 26u:
				Reward_.AddEntriesFrom(p1, _repeated_Reward_codec);
				break;
			case 32u:
				Exp = p1.ReadInt32();
				break;
			}
		}
	}
}
