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
	public ConfigDataBossChallengeExRankRewardInfo(ConfigDataBossChallengeExRankRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StartRank_ = _1.StartRank_;
		EndRank_ = _1.EndRank_;
		MailId_ = _1.MailId_;
		EntryId_ = _1.EntryId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBossChallengeExRankRewardInfo Clone()
	{
		return new ConfigDataBossChallengeExRankRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBossChallengeExRankRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBossChallengeExRankRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (StartRank != _1.StartRank)
		{
			return false;
		}
		if (EndRank != _1.EndRank)
		{
			return false;
		}
		if (MailId != _1.MailId)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StartRank != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StartRank);
		}
		if (EndRank != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(EndRank);
		}
		if (MailId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(MailId);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(EntryId);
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
	public void MergeFrom(ConfigDataBossChallengeExRankRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StartRank != 0)
			{
				StartRank = _1.StartRank;
			}
			if (_1.EndRank != 0)
			{
				EndRank = _1.EndRank;
			}
			if (_1.MailId != 0)
			{
				MailId = _1.MailId;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				StartRank = _1.ReadInt32();
				break;
			case 32u:
				EndRank = _1.ReadInt32();
				break;
			case 40u:
				MailId = _1.ReadInt32();
				break;
			case 48u:
				EntryId = _1.ReadInt32();
				break;
			}
		}
	}
}
