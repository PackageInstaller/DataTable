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
	public ProTearlessGateFinishStatInfo(ProTearlessGateFinishStatInfo p1)
		: this()
	{
		TotalScore_ = p1.TotalScore_;
		HighestLevelScore_ = p1.HighestLevelScore_;
		KillMonsterScore_ = p1.KillMonsterScore_;
		KillBossScore_ = p1.KillBossScore_;
		CompleteEventScore_ = p1.CompleteEventScore_;
		GotCurrencyScore_ = p1.GotCurrencyScore_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProTearlessGateFinishStatInfo Clone()
	{
		return new ProTearlessGateFinishStatInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProTearlessGateFinishStatInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProTearlessGateFinishStatInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (TotalScore != p1.TotalScore)
		{
			return false;
		}
		if (HighestLevelScore != p1.HighestLevelScore)
		{
			return false;
		}
		if (KillMonsterScore != p1.KillMonsterScore)
		{
			return false;
		}
		if (KillBossScore != p1.KillBossScore)
		{
			return false;
		}
		if (CompleteEventScore != p1.CompleteEventScore)
		{
			return false;
		}
		if (GotCurrencyScore != p1.GotCurrencyScore)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (TotalScore != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(TotalScore);
		}
		if (HighestLevelScore != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HighestLevelScore);
		}
		if (KillMonsterScore != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(KillMonsterScore);
		}
		if (KillBossScore != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(KillBossScore);
		}
		if (CompleteEventScore != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(CompleteEventScore);
		}
		if (GotCurrencyScore != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GotCurrencyScore);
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
	public void MergeFrom(ProTearlessGateFinishStatInfo p1)
	{
		if (p1 != null)
		{
			if (p1.TotalScore != 0)
			{
				TotalScore = p1.TotalScore;
			}
			if (p1.HighestLevelScore != 0)
			{
				HighestLevelScore = p1.HighestLevelScore;
			}
			if (p1.KillMonsterScore != 0)
			{
				KillMonsterScore = p1.KillMonsterScore;
			}
			if (p1.KillBossScore != 0)
			{
				KillBossScore = p1.KillBossScore;
			}
			if (p1.CompleteEventScore != 0)
			{
				CompleteEventScore = p1.CompleteEventScore;
			}
			if (p1.GotCurrencyScore != 0)
			{
				GotCurrencyScore = p1.GotCurrencyScore;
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
				TotalScore = p1.ReadInt32();
				break;
			case 16u:
				HighestLevelScore = p1.ReadInt32();
				break;
			case 24u:
				KillMonsterScore = p1.ReadInt32();
				break;
			case 32u:
				KillBossScore = p1.ReadInt32();
				break;
			case 40u:
				CompleteEventScore = p1.ReadInt32();
				break;
			case 48u:
				GotCurrencyScore = p1.ReadInt32();
				break;
			}
		}
	}
}
