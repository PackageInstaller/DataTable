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
	public ProRelicBattleEntryRankInfo(ProRelicBattleEntryRankInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		HisTotalDamageRank_ = _1.HisTotalDamageRank_;
		HisDamageRank_ = _1.HisDamageRank_;
		HisSkillRank_ = _1.HisSkillRank_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRelicBattleEntryRankInfo Clone()
	{
		return new ProRelicBattleEntryRankInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRelicBattleEntryRankInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRelicBattleEntryRankInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (HisTotalDamageRank != _1.HisTotalDamageRank)
		{
			return false;
		}
		if (HisDamageRank != _1.HisDamageRank)
		{
			return false;
		}
		if (HisSkillRank != _1.HisSkillRank)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (HisTotalDamageRank != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(HisTotalDamageRank);
		}
		if (HisDamageRank != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(HisDamageRank);
		}
		if (HisSkillRank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(HisSkillRank);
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
	public void MergeFrom(ProRelicBattleEntryRankInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.HisTotalDamageRank != 0)
			{
				HisTotalDamageRank = _1.HisTotalDamageRank;
			}
			if (_1.HisDamageRank != 0)
			{
				HisDamageRank = _1.HisDamageRank;
			}
			if (_1.HisSkillRank != 0)
			{
				HisSkillRank = _1.HisSkillRank;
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				HisTotalDamageRank = _1.ReadInt32();
				break;
			case 24u:
				HisDamageRank = _1.ReadInt32();
				break;
			case 32u:
				HisSkillRank = _1.ReadInt32();
				break;
			}
		}
	}
}
