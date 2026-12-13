using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataArenaDefendAchievementInfo : IMessage<ConfigDataArenaDefendAchievementInfo>, IMessage, IEquatable<ConfigDataArenaDefendAchievementInfo>, IDeepCloneable<ConfigDataArenaDefendAchievementInfo>
{
	private static readonly MessageParser<ConfigDataArenaDefendAchievementInfo> _parser = new MessageParser<ConfigDataArenaDefendAchievementInfo>(() => new ConfigDataArenaDefendAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleIdFieldNumber = 3;

	private int BattleId_;

	public const int DefendSuccessTimesFieldNumber = 4;

	private int DefendSuccessTimes_;

	public const int RewardFieldNumber = 5;

	private int Reward_;

	public const int NextFieldNumber = 6;

	private int Next_;

	public const int TitleStrKeyFieldNumber = 7;

	private string TitleStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 8;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataArenaDefendAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataArenaDefendAchievementInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int BattleId
	{
		get
		{
			return BattleId_;
		}
		set
		{
			BattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefendSuccessTimes
	{
		get
		{
			return DefendSuccessTimes_;
		}
		set
		{
			DefendSuccessTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Reward
	{
		get
		{
			return Reward_;
		}
		set
		{
			Reward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Next
	{
		get
		{
			return Next_;
		}
		set
		{
			Next_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string TitleStrKey
	{
		get
		{
			return TitleStrKey_;
		}
		set
		{
			TitleStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024MGb(TitleStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataArenaDefendAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaDefendAchievementInfo(ConfigDataArenaDefendAchievementInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BattleId_ = _1.BattleId_;
		DefendSuccessTimes_ = _1.DefendSuccessTimes_;
		Reward_ = _1.Reward_;
		Next_ = _1.Next_;
		TitleStrKey_ = _1.TitleStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataArenaDefendAchievementInfo Clone()
	{
		return new ConfigDataArenaDefendAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataArenaDefendAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataArenaDefendAchievementInfo _1)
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
		if (BattleId != _1.BattleId)
		{
			return false;
		}
		if (DefendSuccessTimes != _1.DefendSuccessTimes)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (Next != _1.Next)
		{
			return false;
		}
		if (TitleStrKey != _1.TitleStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
		}
		if (DefendSuccessTimes != 0)
		{
			num ^= DefendSuccessTimes.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (Next != 0)
		{
			num ^= Next.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (BattleId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleId);
		}
		if (DefendSuccessTimes != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DefendSuccessTimes);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Reward);
		}
		if (Next != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Next);
		}
		if (TitleStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(DescriptionStrKey);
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
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (DefendSuccessTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefendSuccessTimes);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (Next != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Next);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataArenaDefendAchievementInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.BattleId != 0)
			{
				BattleId = _1.BattleId;
			}
			if (_1.DefendSuccessTimes != 0)
			{
				DefendSuccessTimes = _1.DefendSuccessTimes;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.Next != 0)
			{
				Next = _1.Next;
			}
			if (_1.TitleStrKey.Length != 0)
			{
				TitleStrKey = _1.TitleStrKey;
			}
			if (_1.DescriptionStrKey.Length != 0)
			{
				DescriptionStrKey = _1.DescriptionStrKey;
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
				BattleId = _1.ReadInt32();
				break;
			case 32u:
				DefendSuccessTimes = _1.ReadInt32();
				break;
			case 40u:
				Reward = _1.ReadInt32();
				break;
			case 48u:
				Next = _1.ReadInt32();
				break;
			case 58u:
				TitleStrKey = string.Intern(_1.ReadString());
				break;
			case 66u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
