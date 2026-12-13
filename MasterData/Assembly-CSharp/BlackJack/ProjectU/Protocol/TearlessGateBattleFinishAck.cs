using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class TearlessGateBattleFinishAck : IMessage<TearlessGateBattleFinishAck>, IMessage, IEquatable<TearlessGateBattleFinishAck>, IDeepCloneable<TearlessGateBattleFinishAck>
{
	private static readonly MessageParser<TearlessGateBattleFinishAck> _parser = new MessageParser<TearlessGateBattleFinishAck>(() => new TearlessGateBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int PosFieldNumber = 2;

	private ProGrid2D Pos_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	public const int AchievementIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int RewardItemsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_RewardItems_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> RewardItems_ = new RepeatedField<ProBagItemInfo>();

	public const int CostFatigueValueFieldNumber = 6;

	private int CostFatigueValue_;

	[DebuggerNonUserCode]
	public static MessageParser<TearlessGateBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(43);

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
	public ProGrid2D Pos
	{
		get
		{
			return Pos_;
		}
		set
		{
			Pos_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> RewardItems => RewardItems_;

	[DebuggerNonUserCode]
	public int CostFatigueValue
	{
		get
		{
			return CostFatigueValue_;
		}
		set
		{
			CostFatigueValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleFinishAck(TearlessGateBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		Pos_ = ((_1.Pos_ != null) ? _1.Pos_.Clone() : null);
		IsWin_ = _1.IsWin_;
		AchievementIds_ = _1.AchievementIds_.Clone();
		RewardItems_ = _1.RewardItems_.Clone();
		CostFatigueValue_ = _1.CostFatigueValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleFinishAck Clone()
	{
		return new TearlessGateBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as TearlessGateBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateBattleFinishAck _1)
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
		if (!object.Equals(Pos, _1.Pos))
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!AchievementIds_.Equals(_1.AchievementIds_))
		{
			return false;
		}
		if (!RewardItems_.Equals(_1.RewardItems_))
		{
			return false;
		}
		if (CostFatigueValue != _1.CostFatigueValue)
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
		if (Pos_ != null)
		{
			num ^= Pos.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= AchievementIds_.GetHashCode();
		num ^= RewardItems_.GetHashCode();
		if (CostFatigueValue != 0)
		{
			num ^= CostFatigueValue.GetHashCode();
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
		if (Pos_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Pos);
		}
		if (IsWin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		RewardItems_.WriteTo(_1, _repeated_RewardItems_codec);
		if (CostFatigueValue != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CostFatigueValue);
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
		if (Pos_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Pos);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += RewardItems_.CalculateSize(_repeated_RewardItems_codec);
		if (CostFatigueValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostFatigueValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TearlessGateBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(_1.Pos);
		}
		if (_1.IsWin)
		{
			IsWin = _1.IsWin;
		}
		AchievementIds_.Add(_1.AchievementIds_);
		RewardItems_.Add(_1.RewardItems_);
		if (_1.CostFatigueValue != 0)
		{
			CostFatigueValue = _1.CostFatigueValue;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				_1.ReadMessage(Pos_);
				break;
			case 24u:
				IsWin = _1.ReadBool();
				break;
			case 32u:
			case 34u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 42u:
				RewardItems_.AddEntriesFrom(_1, _repeated_RewardItems_codec);
				break;
			case 48u:
				CostFatigueValue = _1.ReadInt32();
				break;
			}
		}
	}
}
