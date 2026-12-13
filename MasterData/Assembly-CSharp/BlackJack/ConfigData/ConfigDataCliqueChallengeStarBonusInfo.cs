using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCliqueChallengeStarBonusInfo : IMessage<ConfigDataCliqueChallengeStarBonusInfo>, IMessage, IEquatable<ConfigDataCliqueChallengeStarBonusInfo>, IDeepCloneable<ConfigDataCliqueChallengeStarBonusInfo>
{
	private static readonly MessageParser<ConfigDataCliqueChallengeStarBonusInfo> _parser = new MessageParser<ConfigDataCliqueChallengeStarBonusInfo>(() => new ConfigDataCliqueChallengeStarBonusInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StarCountFieldNumber = 3;

	private int StarCount_;

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int BattleAssistIdFieldNumber = 5;

	private int BattleAssistId_;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCliqueChallengeStarBonusInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCliqueChallengeStarBonusInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StarCount
	{
		get
		{
			return StarCount_;
		}
		set
		{
			StarCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GroupId
	{
		get
		{
			return GroupId_;
		}
		set
		{
			GroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeStarBonusInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeStarBonusInfo(ConfigDataCliqueChallengeStarBonusInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		StarCount_ = _1.StarCount_;
		GroupId_ = _1.GroupId_;
		BattleAssistId_ = _1.BattleAssistId_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCliqueChallengeStarBonusInfo Clone()
	{
		return new ConfigDataCliqueChallengeStarBonusInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCliqueChallengeStarBonusInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCliqueChallengeStarBonusInfo _1)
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
		if (StarCount != _1.StarCount)
		{
			return false;
		}
		if (GroupId != _1.GroupId)
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		if (StarCount != 0)
		{
			num ^= StarCount.GetHashCode();
		}
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		if (StarCount != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StarCount);
		}
		if (GroupId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GroupId);
		}
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BattleAssistId);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescStrKey);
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
		if (StarCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StarCount);
		}
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCliqueChallengeStarBonusInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.StarCount != 0)
			{
				StarCount = _1.StarCount;
			}
			if (_1.GroupId != 0)
			{
				GroupId = _1.GroupId;
			}
			if (_1.BattleAssistId != 0)
			{
				BattleAssistId = _1.BattleAssistId;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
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
				StarCount = _1.ReadInt32();
				break;
			case 32u:
				GroupId = _1.ReadInt32();
				break;
			case 40u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
