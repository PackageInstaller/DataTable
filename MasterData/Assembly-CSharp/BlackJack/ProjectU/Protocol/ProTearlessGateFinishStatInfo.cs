using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProTearlessGateFinishStatInfo : IMessage<ProTearlessGateFinishStatInfo>, IMessage, IEquatable<ProTearlessGateFinishStatInfo>, IDeepCloneable<ProTearlessGateFinishStatInfo>
{
	private static readonly MessageParser<ProTearlessGateFinishStatInfo> _parser = new MessageParser<ProTearlessGateFinishStatInfo>(() => new ProTearlessGateFinishStatInfo());

	private UnknownFieldSet _unknownFields;

	public const int TotalScoreFieldNumber = 1;

	private int TotalScore_;

	public const int HighestLevelScoreFieldNumber = 2;

	private int HighestLevelScore_;

	public const int KillMonsterScoreFieldNumber = 3;

	private int KillMonsterScore_;

	public const int KillBossScoreFieldNumber = 4;

	private int KillBossScore_;

	public const int CompleteEventScoreFieldNumber = 5;

	private int CompleteEventScore_;

	public const int GotCurrencyScoreFieldNumber = 6;

	private int GotCurrencyScore_;

	[DebuggerNonUserCode]
	public static MessageParser<ProTearlessGateFinishStatInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TearlessGateReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int TotalScore
	{
		get
		{
			return TotalScore_;
		}
		set
		{
			TotalScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HighestLevelScore
	{
		get
		{
			return HighestLevelScore_;
		}
		set
		{
			HighestLevelScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillMonsterScore
	{
		get
		{
			return KillMonsterScore_;
		}
		set
		{
			KillMonsterScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int KillBossScore
	{
		get
		{
			return KillBossScore_;
		}
		set
		{
			KillBossScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompleteEventScore
	{
		get
		{
			return CompleteEventScore_;
		}
		set
		{
			CompleteEventScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GotCurrencyScore
	{
		get
		{
			return GotCurrencyScore_;
		}
		set
		{
			GotCurrencyScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProTearlessGateFinishStatInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProTearlessGateFinishStatInfo(ProTearlessGateFinishStatInfo _1)
		: this()
	{
		TotalScore_ = _1.TotalScore_;
		HighestLevelScore_ = _1.HighestLevelScore_;
		KillMonsterScore_ = _1.KillMonsterScore_;
		KillBossScore_ = _1.KillBossScore_;
		CompleteEventScore_ = _1.CompleteEventScore_;
		GotCurrencyScore_ = _1.GotCurrencyScore_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateFinishStatInfo Clone()
	{
		return new ProTearlessGateFinishStatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProTearlessGateFinishStatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateFinishStatInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (TotalScore != _1.TotalScore)
		{
			return false;
		}
		if (HighestLevelScore != _1.HighestLevelScore)
		{
			return false;
		}
		if (KillMonsterScore != _1.KillMonsterScore)
		{
			return false;
		}
		if (KillBossScore != _1.KillBossScore)
		{
			return false;
		}
		if (CompleteEventScore != _1.CompleteEventScore)
		{
			return false;
		}
		if (GotCurrencyScore != _1.GotCurrencyScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (TotalScore != 0)
		{
			num ^= TotalScore.GetHashCode();
		}
		if (HighestLevelScore != 0)
		{
			num ^= HighestLevelScore.GetHashCode();
		}
		if (KillMonsterScore != 0)
		{
			num ^= KillMonsterScore.GetHashCode();
		}
		if (KillBossScore != 0)
		{
			num ^= KillBossScore.GetHashCode();
		}
		if (CompleteEventScore != 0)
		{
			num ^= CompleteEventScore.GetHashCode();
		}
		if (GotCurrencyScore != 0)
		{
			num ^= GotCurrencyScore.GetHashCode();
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
		if (TotalScore != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(TotalScore);
		}
		if (HighestLevelScore != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HighestLevelScore);
		}
		if (KillMonsterScore != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(KillMonsterScore);
		}
		if (KillBossScore != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(KillBossScore);
		}
		if (CompleteEventScore != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CompleteEventScore);
		}
		if (GotCurrencyScore != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GotCurrencyScore);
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
		if (TotalScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalScore);
		}
		if (HighestLevelScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighestLevelScore);
		}
		if (KillMonsterScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillMonsterScore);
		}
		if (KillBossScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillBossScore);
		}
		if (CompleteEventScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteEventScore);
		}
		if (GotCurrencyScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GotCurrencyScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProTearlessGateFinishStatInfo _1)
	{
		if (_1 != null)
		{
			if (_1.TotalScore != 0)
			{
				TotalScore = _1.TotalScore;
			}
			if (_1.HighestLevelScore != 0)
			{
				HighestLevelScore = _1.HighestLevelScore;
			}
			if (_1.KillMonsterScore != 0)
			{
				KillMonsterScore = _1.KillMonsterScore;
			}
			if (_1.KillBossScore != 0)
			{
				KillBossScore = _1.KillBossScore;
			}
			if (_1.CompleteEventScore != 0)
			{
				CompleteEventScore = _1.CompleteEventScore;
			}
			if (_1.GotCurrencyScore != 0)
			{
				GotCurrencyScore = _1.GotCurrencyScore;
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
				TotalScore = _1.ReadInt32();
				break;
			case 16u:
				HighestLevelScore = _1.ReadInt32();
				break;
			case 24u:
				KillMonsterScore = _1.ReadInt32();
				break;
			case 32u:
				KillBossScore = _1.ReadInt32();
				break;
			case 40u:
				CompleteEventScore = _1.ReadInt32();
				break;
			case 48u:
				GotCurrencyScore = _1.ReadInt32();
				break;
			}
		}
	}
}
