using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectAttackCityBattleResult : IMessage<ProSBSectAttackCityBattleResult>, IMessage, IEquatable<ProSBSectAttackCityBattleResult>, IDeepCloneable<ProSBSectAttackCityBattleResult>
{
	private static readonly MessageParser<ProSBSectAttackCityBattleResult> _parser = new MessageParser<ProSBSectAttackCityBattleResult>(() => new ProSBSectAttackCityBattleResult());

	private UnknownFieldSet _unknownFields;

	public const int IsWinFieldNumber = 1;

	private bool IsWin_;

	public const int IsTimeoutFieldNumber = 2;

	private bool IsTimeout_;

	public const int AddMoraleFieldNumber = 3;

	private int AddMorale_;

	public const int AddReputationFieldNumber = 4;

	private int AddReputation_;

	public const int GetReputationFieldNumber = 5;

	private int GetReputation_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectAttackCityBattleResult> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SelfBuildSectReflection.Descriptor.MessageTypes.get_Item(63);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool IsTimeout
	{
		get
		{
			return IsTimeout_;
		}
		set
		{
			IsTimeout_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddMorale
	{
		get
		{
			return AddMorale_;
		}
		set
		{
			AddMorale_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AddReputation
	{
		get
		{
			return AddReputation_;
		}
		set
		{
			AddReputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GetReputation
	{
		get
		{
			return GetReputation_;
		}
		set
		{
			GetReputation_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ProSBSectAttackCityBattleResult()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectAttackCityBattleResult(ProSBSectAttackCityBattleResult p1)
		: this()
	{
		IsWin_ = p1.IsWin_;
		IsTimeout_ = p1.IsTimeout_;
		AddMorale_ = p1.AddMorale_;
		AddReputation_ = p1.AddReputation_;
		GetReputation_ = p1.GetReputation_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectAttackCityBattleResult Clone()
	{
		return new ProSBSectAttackCityBattleResult(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectAttackCityBattleResult);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectAttackCityBattleResult p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (IsTimeout != p1.IsTimeout)
		{
			return false;
		}
		if (AddMorale != p1.AddMorale)
		{
			return false;
		}
		if (AddReputation != p1.AddReputation)
		{
			return false;
		}
		if (GetReputation != p1.GetReputation)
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
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (IsTimeout)
		{
			num ^= IsTimeout.GetHashCode();
		}
		if (AddMorale != 0)
		{
			num ^= AddMorale.GetHashCode();
		}
		if (AddReputation != 0)
		{
			num ^= AddReputation.GetHashCode();
		}
		if (GetReputation != 0)
		{
			num ^= GetReputation.GetHashCode();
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
		if (IsWin)
		{
			p1.WriteRawTag(8);
			p1.WriteBool(IsWin);
		}
		if (IsTimeout)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(IsTimeout);
		}
		if (AddMorale != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(AddMorale);
		}
		if (AddReputation != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(AddReputation);
		}
		if (GetReputation != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GetReputation);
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
		if (IsWin)
		{
			num += 2;
		}
		if (IsTimeout)
		{
			num += 2;
		}
		if (AddMorale != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddMorale);
		}
		if (AddReputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddReputation);
		}
		if (GetReputation != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetReputation);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectAttackCityBattleResult p1)
	{
		if (p1 != null)
		{
			if (p1.IsWin)
			{
				IsWin = p1.IsWin;
			}
			if (p1.IsTimeout)
			{
				IsTimeout = p1.IsTimeout;
			}
			if (p1.AddMorale != 0)
			{
				AddMorale = p1.AddMorale;
			}
			if (p1.AddReputation != 0)
			{
				AddReputation = p1.AddReputation;
			}
			if (p1.GetReputation != 0)
			{
				GetReputation = p1.GetReputation;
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
				IsWin = p1.ReadBool();
				break;
			case 16u:
				IsTimeout = p1.ReadBool();
				break;
			case 24u:
				AddMorale = p1.ReadInt32();
				break;
			case 32u:
				AddReputation = p1.ReadInt32();
				break;
			case 40u:
				GetReputation = p1.ReadInt32();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
