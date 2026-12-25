using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattlePassDataSectionNtf : IMessage<BattlePassDataSectionNtf>, IMessage, IEquatable<BattlePassDataSectionNtf>, IDeepCloneable<BattlePassDataSectionNtf>
{
	private static readonly MessageParser<BattlePassDataSectionNtf> _parser = new MessageParser<BattlePassDataSectionNtf>(() => new BattlePassDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CurrBattlePassIdFieldNumber = 2;

	private int CurrBattlePassId_;

	public const int BattlePassLevelFieldNumber = 3;

	private int BattlePassLevel_;

	public const int BattlePassExpFieldNumber = 4;

	private int BattlePassExp_;

	public const int LevelOfNormalRewardInvalidFieldNumber = 5;

	private int LevelOfNormalRewardInvalid_;

	public const int LevelOfAdvanceRewardInvalidFieldNumber = 6;

	private int LevelOfAdvanceRewardInvalid_;

	public const int IsBattlePassActivatedFieldNumber = 7;

	private bool IsBattlePassActivated_;

	public const int BattlePassWeeklyExpFieldNumber = 8;

	private int BattlePassWeeklyExp_;

	[DebuggerNonUserCode]
	public static MessageParser<BattlePassDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(45);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurrBattlePassId
	{
		get
		{
			return CurrBattlePassId_;
		}
		set
		{
			CurrBattlePassId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePassLevel
	{
		get
		{
			return BattlePassLevel_;
		}
		set
		{
			BattlePassLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePassExp
	{
		get
		{
			return BattlePassExp_;
		}
		set
		{
			BattlePassExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelOfNormalRewardInvalid
	{
		get
		{
			return LevelOfNormalRewardInvalid_;
		}
		set
		{
			LevelOfNormalRewardInvalid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelOfAdvanceRewardInvalid
	{
		get
		{
			return LevelOfAdvanceRewardInvalid_;
		}
		set
		{
			LevelOfAdvanceRewardInvalid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsBattlePassActivated
	{
		get
		{
			return IsBattlePassActivated_;
		}
		set
		{
			IsBattlePassActivated_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattlePassWeeklyExp
	{
		get
		{
			return BattlePassWeeklyExp_;
		}
		set
		{
			BattlePassWeeklyExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattlePassDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BattlePassDataSectionNtf(BattlePassDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		CurrBattlePassId_ = p1.CurrBattlePassId_;
		BattlePassLevel_ = p1.BattlePassLevel_;
		BattlePassExp_ = p1.BattlePassExp_;
		LevelOfNormalRewardInvalid_ = p1.LevelOfNormalRewardInvalid_;
		LevelOfAdvanceRewardInvalid_ = p1.LevelOfAdvanceRewardInvalid_;
		IsBattlePassActivated_ = p1.IsBattlePassActivated_;
		BattlePassWeeklyExp_ = p1.BattlePassWeeklyExp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattlePassDataSectionNtf Clone()
	{
		return new BattlePassDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattlePassDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattlePassDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (CurrBattlePassId != p1.CurrBattlePassId)
		{
			return false;
		}
		if (BattlePassLevel != p1.BattlePassLevel)
		{
			return false;
		}
		if (BattlePassExp != p1.BattlePassExp)
		{
			return false;
		}
		if (LevelOfNormalRewardInvalid != p1.LevelOfNormalRewardInvalid)
		{
			return false;
		}
		if (LevelOfAdvanceRewardInvalid != p1.LevelOfAdvanceRewardInvalid)
		{
			return false;
		}
		if (IsBattlePassActivated != p1.IsBattlePassActivated)
		{
			return false;
		}
		if (BattlePassWeeklyExp != p1.BattlePassWeeklyExp)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (CurrBattlePassId != 0)
		{
			num ^= CurrBattlePassId.GetHashCode();
		}
		if (BattlePassLevel != 0)
		{
			num ^= BattlePassLevel.GetHashCode();
		}
		if (BattlePassExp != 0)
		{
			num ^= BattlePassExp.GetHashCode();
		}
		if (LevelOfNormalRewardInvalid != 0)
		{
			num ^= LevelOfNormalRewardInvalid.GetHashCode();
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			num ^= LevelOfAdvanceRewardInvalid.GetHashCode();
		}
		if (IsBattlePassActivated)
		{
			num ^= IsBattlePassActivated.GetHashCode();
		}
		if (BattlePassWeeklyExp != 0)
		{
			num ^= BattlePassWeeklyExp.GetHashCode();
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
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (CurrBattlePassId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CurrBattlePassId);
		}
		if (BattlePassLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattlePassLevel);
		}
		if (BattlePassExp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattlePassExp);
		}
		if (LevelOfNormalRewardInvalid != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(LevelOfNormalRewardInvalid);
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(LevelOfAdvanceRewardInvalid);
		}
		if (IsBattlePassActivated)
		{
			p1.WriteRawTag(56);
			p1.WriteBool(IsBattlePassActivated);
		}
		if (BattlePassWeeklyExp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(BattlePassWeeklyExp);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (CurrBattlePassId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrBattlePassId);
		}
		if (BattlePassLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePassLevel);
		}
		if (BattlePassExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePassExp);
		}
		if (LevelOfNormalRewardInvalid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelOfNormalRewardInvalid);
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelOfAdvanceRewardInvalid);
		}
		if (IsBattlePassActivated)
		{
			num += 2;
		}
		if (BattlePassWeeklyExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePassWeeklyExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattlePassDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.CurrBattlePassId != 0)
			{
				CurrBattlePassId = p1.CurrBattlePassId;
			}
			if (p1.BattlePassLevel != 0)
			{
				BattlePassLevel = p1.BattlePassLevel;
			}
			if (p1.BattlePassExp != 0)
			{
				BattlePassExp = p1.BattlePassExp;
			}
			if (p1.LevelOfNormalRewardInvalid != 0)
			{
				LevelOfNormalRewardInvalid = p1.LevelOfNormalRewardInvalid;
			}
			if (p1.LevelOfAdvanceRewardInvalid != 0)
			{
				LevelOfAdvanceRewardInvalid = p1.LevelOfAdvanceRewardInvalid;
			}
			if (p1.IsBattlePassActivated)
			{
				IsBattlePassActivated = p1.IsBattlePassActivated;
			}
			if (p1.BattlePassWeeklyExp != 0)
			{
				BattlePassWeeklyExp = p1.BattlePassWeeklyExp;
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
				Version = p1.ReadUInt32();
				break;
			case 16u:
				CurrBattlePassId = p1.ReadInt32();
				break;
			case 24u:
				BattlePassLevel = p1.ReadInt32();
				break;
			case 32u:
				BattlePassExp = p1.ReadInt32();
				break;
			case 40u:
				LevelOfNormalRewardInvalid = p1.ReadInt32();
				break;
			case 48u:
				LevelOfAdvanceRewardInvalid = p1.ReadInt32();
				break;
			case 56u:
				IsBattlePassActivated = p1.ReadBool();
				break;
			case 64u:
				BattlePassWeeklyExp = p1.ReadInt32();
				break;
			}
		}
	}
}
