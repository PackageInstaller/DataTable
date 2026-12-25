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
	public TearlessGateBattleFinishAck(TearlessGateBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		Pos_ = ((p1.Pos_ != null) ? p1.Pos_.Clone() : null);
		IsWin_ = p1.IsWin_;
		AchievementIds_ = p1.AchievementIds_.Clone();
		RewardItems_ = p1.RewardItems_.Clone();
		CostFatigueValue_ = p1.CostFatigueValue_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public TearlessGateBattleFinishAck Clone()
	{
		return new TearlessGateBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as TearlessGateBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(TearlessGateBattleFinishAck p1)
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
		if (!object.Equals(Pos, p1.Pos))
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
		{
			return false;
		}
		if (!RewardItems_.Equals(p1.RewardItems_))
		{
			return false;
		}
		if (CostFatigueValue != p1.CostFatigueValue)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (Pos_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Pos);
		}
		if (IsWin)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsWin);
		}
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		RewardItems_.WriteTo(p1, _repeated_RewardItems_codec);
		if (CostFatigueValue != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(CostFatigueValue);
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
	public void MergeFrom(TearlessGateBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.Pos_ != null)
		{
			if (Pos_ == null)
			{
				Pos_ = new ProGrid2D();
			}
			Pos.MergeFrom(p1.Pos);
		}
		if (p1.IsWin)
		{
			IsWin = p1.IsWin;
		}
		AchievementIds_.Add(p1.AchievementIds_);
		RewardItems_.Add(p1.RewardItems_);
		if (p1.CostFatigueValue != 0)
		{
			CostFatigueValue = p1.CostFatigueValue;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 18u:
				if (Pos_ == null)
				{
					Pos_ = new ProGrid2D();
				}
				p1.ReadMessage(Pos_);
				break;
			case 24u:
				IsWin = p1.ReadBool();
				break;
			case 32u:
			case 34u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			case 42u:
				RewardItems_.AddEntriesFrom(p1, _repeated_RewardItems_codec);
				break;
			case 48u:
				CostFatigueValue = p1.ReadInt32();
				break;
			}
		}
	}
}
