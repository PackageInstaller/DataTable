using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuruCompanionBattleFinishAck : IMessage<JiuruCompanionBattleFinishAck>, IMessage, IEquatable<JiuruCompanionBattleFinishAck>, IDeepCloneable<JiuruCompanionBattleFinishAck>
{
	private static readonly MessageParser<JiuruCompanionBattleFinishAck> _parser = new MessageParser<JiuruCompanionBattleFinishAck>(() => new JiuruCompanionBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RewardDifficultiesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_RewardDifficulties_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> RewardDifficulties_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<JiuruCompanionBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuruCompanionReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> RewardDifficulties => RewardDifficulties_;

	[DebuggerNonUserCode]
	public JiuruCompanionBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public JiuruCompanionBattleFinishAck(JiuruCompanionBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		LevelId_ = p1.LevelId_;
		Rewards_ = p1.Rewards_.Clone();
		RewardDifficulties_ = p1.RewardDifficulties_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuruCompanionBattleFinishAck Clone()
	{
		return new JiuruCompanionBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuruCompanionBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuruCompanionBattleFinishAck p1)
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
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!RewardDifficulties_.Equals(p1.RewardDifficulties_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= RewardDifficulties_.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LevelId);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		RewardDifficulties_.WriteTo(p1, _repeated_RewardDifficulties_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += RewardDifficulties_.CalculateSize(_repeated_RewardDifficulties_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JiuruCompanionBattleFinishAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			Rewards_.Add(p1.Rewards_);
			RewardDifficulties_.Add(p1.RewardDifficulties_);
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
				LevelId = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 32u:
			case 34u:
				RewardDifficulties_.AddEntriesFrom(p1, _repeated_RewardDifficulties_codec);
				break;
			}
		}
	}
}
