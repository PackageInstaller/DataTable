using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRelicBattleEntryRankInfo : IMessage<ProRelicBattleEntryRankInfo>, IMessage, IEquatable<ProRelicBattleEntryRankInfo>, IDeepCloneable<ProRelicBattleEntryRankInfo>
{
	private static readonly MessageParser<ProRelicBattleEntryRankInfo> _parser = new MessageParser<ProRelicBattleEntryRankInfo>(() => new ProRelicBattleEntryRankInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int HisTotalDamageRankFieldNumber = 2;

	private int HisTotalDamageRank_;

	public const int HisDamageRankFieldNumber = 3;

	private int HisDamageRank_;

	public const int HisSkillRankFieldNumber = 4;

	private int HisSkillRank_;

	[DebuggerNonUserCode]
	public static MessageParser<ProRelicBattleEntryRankInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisTotalDamageRank
	{
		get
		{
			return HisTotalDamageRank_;
		}
		set
		{
			HisTotalDamageRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisDamageRank
	{
		get
		{
			return HisDamageRank_;
		}
		set
		{
			HisDamageRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int HisSkillRank
	{
		get
		{
			return HisSkillRank_;
		}
		set
		{
			HisSkillRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryRankInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryRankInfo(ProRelicBattleEntryRankInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		HisTotalDamageRank_ = p1.HisTotalDamageRank_;
		HisDamageRank_ = p1.HisDamageRank_;
		HisSkillRank_ = p1.HisSkillRank_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryRankInfo Clone()
	{
		return new ProRelicBattleEntryRankInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRelicBattleEntryRankInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleEntryRankInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (HisTotalDamageRank != p1.HisTotalDamageRank)
		{
			return false;
		}
		if (HisDamageRank != p1.HisDamageRank)
		{
			return false;
		}
		if (HisSkillRank != p1.HisSkillRank)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (HisTotalDamageRank != 0)
		{
			num ^= HisTotalDamageRank.GetHashCode();
		}
		if (HisDamageRank != 0)
		{
			num ^= HisDamageRank.GetHashCode();
		}
		if (HisSkillRank != 0)
		{
			num ^= HisSkillRank.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (HisTotalDamageRank != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(HisTotalDamageRank);
		}
		if (HisDamageRank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(HisDamageRank);
		}
		if (HisSkillRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(HisSkillRank);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (HisTotalDamageRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisTotalDamageRank);
		}
		if (HisDamageRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisDamageRank);
		}
		if (HisSkillRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisSkillRank);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRelicBattleEntryRankInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.HisTotalDamageRank != 0)
			{
				HisTotalDamageRank = p1.HisTotalDamageRank;
			}
			if (p1.HisDamageRank != 0)
			{
				HisDamageRank = p1.HisDamageRank;
			}
			if (p1.HisSkillRank != 0)
			{
				HisSkillRank = p1.HisSkillRank;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				HisTotalDamageRank = p1.ReadInt32();
				break;
			case 24u:
				HisDamageRank = p1.ReadInt32();
				break;
			case 32u:
				HisSkillRank = p1.ReadInt32();
				break;
			}
		}
	}
}
