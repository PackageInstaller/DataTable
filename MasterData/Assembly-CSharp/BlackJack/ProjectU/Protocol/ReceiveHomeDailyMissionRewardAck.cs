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
	public ReceiveHomeDailyMissionRewardAck(ReceiveHomeDailyMissionRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Character_ = _1.Character_;
		Reward_ = _1.Reward_.Clone();
		Exp_ = _1.Exp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ReceiveHomeDailyMissionRewardAck Clone()
	{
		return new ReceiveHomeDailyMissionRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ReceiveHomeDailyMissionRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ReceiveHomeDailyMissionRewardAck _1)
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
		if (Character != _1.Character)
		{
			return false;
		}
		if (!Reward_.Equals(_1.Reward_))
		{
			return false;
		}
		if (Exp != _1.Exp)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (Character != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Character);
		}
		Reward_.WriteTo(_1, _repeated_Reward_codec);
		if (Exp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Exp);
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
	public void MergeFrom(ReceiveHomeDailyMissionRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.Character != 0)
			{
				Character = _1.Character;
			}
			Reward_.Add(_1.Reward_);
			if (_1.Exp != 0)
			{
				Exp = _1.Exp;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				Character = _1.ReadInt32();
				break;
			case 26u:
				Reward_.AddEntriesFrom(_1, _repeated_Reward_codec);
				break;
			case 32u:
				Exp = _1.ReadInt32();
				break;
			}
		}
	}
}
