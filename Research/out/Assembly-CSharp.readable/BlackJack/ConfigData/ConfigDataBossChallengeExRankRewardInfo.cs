using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBossChallengeExRankRewardInfo : IMessage<ConfigDataBossChallengeExRankRewardInfo>, IMessage, IEquatable<ConfigDataBossChallengeExRankRewardInfo>, IDeepCloneable<ConfigDataBossChallengeExRankRewardInfo>
{
	private static readonly MessageParser<ConfigDataBossChallengeExRankRewardInfo> _parser = new MessageParser<ConfigDataBossChallengeExRankRewardInfo>(() => new ConfigDataBossChallengeExRankRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StartRankFieldNumber = 3;

	private int StartRank_;

	public const int EndRankFieldNumber = 4;

	private int EndRank_;

	public const int MailIdFieldNumber = 5;

	private int MailId_;

	public const int EntryIdFieldNumber = 6;

	private int EntryId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBossChallengeExRankRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBossChallengeExRankRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StartRank
	{
		get
		{
			return StartRank_;
		}
		set
		{
			StartRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EndRank
	{
		get
		{
			return EndRank_;
		}
		set
		{
			EndRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MailId
	{
		get
		{
			return MailId_;
		}
		set
		{
			MailId_ = value;
		}
	}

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
	public ConfigDataBossChallengeExRankRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExRankRewardInfo(ConfigDataBossChallengeExRankRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		StartRank_ = p1.StartRank_;
		EndRank_ = p1.EndRank_;
		MailId_ = p1.MailId_;
		EntryId_ = p1.EntryId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExRankRewardInfo Clone()
	{
		return new ConfigDataBossChallengeExRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBossChallengeExRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeExRankRewardInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (StartRank != p1.StartRank)
		{
			return false;
		}
		if (EndRank != p1.EndRank)
		{
			return false;
		}
		if (MailId != p1.MailId)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (StartRank != 0)
		{
			num ^= StartRank.GetHashCode();
		}
		if (EndRank != 0)
		{
			num ^= EndRank.GetHashCode();
		}
		if (MailId != 0)
		{
			num ^= MailId.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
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
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (StartRank != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StartRank);
		}
		if (EndRank != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(EndRank);
		}
		if (MailId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(MailId);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(EntryId);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (StartRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartRank);
		}
		if (EndRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EndRank);
		}
		if (MailId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MailId);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBossChallengeExRankRewardInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.StartRank != 0)
			{
				StartRank = p1.StartRank;
			}
			if (p1.EndRank != 0)
			{
				EndRank = p1.EndRank;
			}
			if (p1.MailId != 0)
			{
				MailId = p1.MailId;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				StartRank = p1.ReadInt32();
				break;
			case 32u:
				EndRank = p1.ReadInt32();
				break;
			case 40u:
				MailId = p1.ReadInt32();
				break;
			case 48u:
				EntryId = p1.ReadInt32();
				break;
			}
		}
	}
}
