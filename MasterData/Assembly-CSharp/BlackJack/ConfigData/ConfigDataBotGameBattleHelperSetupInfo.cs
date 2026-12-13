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

	public int GetNextAidLogIndex(int _1)
	{
		if (_1 == AidLogMax - 1)
		{
			return 0;
		}
		return _1 + 1;
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleHelperSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleHelperSetupInfo(ConfigDataBotGameBattleHelperSetupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EntryId_ = _1.EntryId_;
		RankHelpNum_ = _1.RankHelpNum_;
		SelectCharNum_ = _1.SelectCharNum_;
		AssistNum_ = _1.AssistNum_;
		AidLogMax_ = _1.AidLogMax_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBotGameBattleHelperSetupInfo Clone()
	{
		return new ConfigDataBotGameBattleHelperSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBotGameBattleHelperSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBotGameBattleHelperSetupInfo _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (RankHelpNum != _1.RankHelpNum)
		{
			return false;
		}
		if (SelectCharNum != _1.SelectCharNum)
		{
			return false;
		}
		if (AssistNum != _1.AssistNum)
		{
			return false;
		}
		if (AidLogMax != _1.AidLogMax)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EntryId);
		}
		if (RankHelpNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RankHelpNum);
		}
		if (SelectCharNum != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SelectCharNum);
		}
		if (AssistNum != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(AssistNum);
		}
		if (AidLogMax != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AidLogMax);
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
	public void MergeFrom(ConfigDataBotGameBattleHelperSetupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.RankHelpNum != 0)
			{
				RankHelpNum = _1.RankHelpNum;
			}
			if (_1.SelectCharNum != 0)
			{
				SelectCharNum = _1.SelectCharNum;
			}
			if (_1.AssistNum != 0)
			{
				AssistNum = _1.AssistNum;
			}
			if (_1.AidLogMax != 0)
			{
				AidLogMax = _1.AidLogMax;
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
				EntryId = _1.ReadInt32();
				break;
			case 32u:
				RankHelpNum = _1.ReadInt32();
				break;
			case 40u:
				SelectCharNum = _1.ReadInt32();
				break;
			case 48u:
				AssistNum = _1.ReadInt32();
				break;
			case 56u:
				AidLogMax = _1.ReadInt32();
				break;
			}
		}
	}
}
