using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBotGameBattleHelperSetupInfo : IMessage<ConfigDataBotGameBattleHelperSetupInfo>, IMessage, IEquatable<ConfigDataBotGameBattleHelperSetupInfo>, IDeepCloneable<ConfigDataBotGameBattleHelperSetupInfo>
{
	private static readonly MessageParser<ConfigDataBotGameBattleHelperSetupInfo> _parser = new MessageParser<ConfigDataBotGameBattleHelperSetupInfo>(() => new ConfigDataBotGameBattleHelperSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int RankHelpNumFieldNumber = 4;

	private int RankHelpNum_;

	public const int SelectCharNumFieldNumber = 5;

	private int SelectCharNum_;

	public const int AssistNumFieldNumber = 6;

	private int AssistNum_;

	public const int AidLogMaxFieldNumber = 7;

	private int AidLogMax_;

	public static ConfigDataBotGameBattleHelperSetupInfo Setup { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBotGameBattleHelperSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBotGameBattleHelperSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RankHelpNum
	{
		get
		{
			return RankHelpNum_;
		}
		set
		{
			RankHelpNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectCharNum
	{
		get
		{
			return SelectCharNum_;
		}
		set
		{
			SelectCharNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AssistNum
	{
		get
		{
			return AssistNum_;
		}
		set
		{
			AssistNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int AidLogMax
	{
		get
		{
			return AidLogMax_;
		}
		set
		{
			AidLogMax_ = value;
		}
	}

	public int GetNextAidLogIndex(int p1)
	{
		if (p1 == AidLogMax - 1)
		{
			return 0;
		}
		return p1 + 1;
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleHelperSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleHelperSetupInfo(ConfigDataBotGameBattleHelperSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		RankHelpNum_ = p1.RankHelpNum_;
		SelectCharNum_ = p1.SelectCharNum_;
		AssistNum_ = p1.AssistNum_;
		AidLogMax_ = p1.AidLogMax_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleHelperSetupInfo Clone()
	{
		return new ConfigDataBotGameBattleHelperSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBotGameBattleHelperSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameBattleHelperSetupInfo p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (RankHelpNum != p1.RankHelpNum)
		{
			return false;
		}
		if (SelectCharNum != p1.SelectCharNum)
		{
			return false;
		}
		if (AssistNum != p1.AssistNum)
		{
			return false;
		}
		if (AidLogMax != p1.AidLogMax)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (RankHelpNum != 0)
		{
			num ^= RankHelpNum.GetHashCode();
		}
		if (SelectCharNum != 0)
		{
			num ^= SelectCharNum.GetHashCode();
		}
		if (AssistNum != 0)
		{
			num ^= AssistNum.GetHashCode();
		}
		if (AidLogMax != 0)
		{
			num ^= AidLogMax.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EntryId);
		}
		if (RankHelpNum != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RankHelpNum);
		}
		if (SelectCharNum != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SelectCharNum);
		}
		if (AssistNum != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(AssistNum);
		}
		if (AidLogMax != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(AidLogMax);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (RankHelpNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankHelpNum);
		}
		if (SelectCharNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCharNum);
		}
		if (AssistNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssistNum);
		}
		if (AidLogMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AidLogMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBotGameBattleHelperSetupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.RankHelpNum != 0)
			{
				RankHelpNum = p1.RankHelpNum;
			}
			if (p1.SelectCharNum != 0)
			{
				SelectCharNum = p1.SelectCharNum;
			}
			if (p1.AssistNum != 0)
			{
				AssistNum = p1.AssistNum;
			}
			if (p1.AidLogMax != 0)
			{
				AidLogMax = p1.AidLogMax;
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
				EntryId = p1.ReadInt32();
				break;
			case 32u:
				RankHelpNum = p1.ReadInt32();
				break;
			case 40u:
				SelectCharNum = p1.ReadInt32();
				break;
			case 48u:
				AssistNum = p1.ReadInt32();
				break;
			case 56u:
				AidLogMax = p1.ReadInt32();
				break;
			}
		}
	}
}
