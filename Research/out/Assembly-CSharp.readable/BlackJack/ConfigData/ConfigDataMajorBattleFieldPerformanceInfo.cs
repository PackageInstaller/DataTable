using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMajorBattleFieldPerformanceInfo : IMessage<ConfigDataMajorBattleFieldPerformanceInfo>, IMessage, IEquatable<ConfigDataMajorBattleFieldPerformanceInfo>, IDeepCloneable<ConfigDataMajorBattleFieldPerformanceInfo>
{
	private static readonly MessageParser<ConfigDataMajorBattleFieldPerformanceInfo> _parser = new MessageParser<ConfigDataMajorBattleFieldPerformanceInfo>(() => new ConfigDataMajorBattleFieldPerformanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EntryIdFieldNumber = 3;

	private int EntryId_;

	public const int GroupIdFieldNumber = 4;

	private int GroupId_;

	public const int RewardDropIdFieldNumber = 5;

	private int RewardDropId_;

	public const int FameInfoIdFieldNumber = 6;

	private int FameInfoId_;

	public const int TuneTitleInfoIdFieldNumber = 7;

	private int TuneTitleInfoId_;

	public const int TitleStrKeyFieldNumber = 8;

	private string TitleStrKey_ = "";

	public const int UnlockContentStrKeyFieldNumber = 9;

	private string UnlockContentStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMajorBattleFieldPerformanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMajorBattleFieldPerformanceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int RewardDropId
	{
		get
		{
			return RewardDropId_;
		}
		set
		{
			RewardDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FameInfoId
	{
		get
		{
			return FameInfoId_;
		}
		set
		{
			FameInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TuneTitleInfoId
	{
		get
		{
			return TuneTitleInfoId_;
		}
		set
		{
			TuneTitleInfoId_ = value;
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

	public string Title => ConfigDataUtils._0024Shb(TitleStrKey);

	[DebuggerNonUserCode]
	public string UnlockContentStrKey
	{
		get
		{
			return UnlockContentStrKey_;
		}
		set
		{
			UnlockContentStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockContent => ConfigDataUtils._0024Shb(UnlockContentStrKey);

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPerformanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPerformanceInfo(ConfigDataMajorBattleFieldPerformanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EntryId_ = p1.EntryId_;
		GroupId_ = p1.GroupId_;
		RewardDropId_ = p1.RewardDropId_;
		FameInfoId_ = p1.FameInfoId_;
		TuneTitleInfoId_ = p1.TuneTitleInfoId_;
		TitleStrKey_ = p1.TitleStrKey_;
		UnlockContentStrKey_ = p1.UnlockContentStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMajorBattleFieldPerformanceInfo Clone()
	{
		return new ConfigDataMajorBattleFieldPerformanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMajorBattleFieldPerformanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMajorBattleFieldPerformanceInfo p1)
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
		if (GroupId != p1.GroupId)
		{
			return false;
		}
		if (RewardDropId != p1.RewardDropId)
		{
			return false;
		}
		if (FameInfoId != p1.FameInfoId)
		{
			return false;
		}
		if (TuneTitleInfoId != p1.TuneTitleInfoId)
		{
			return false;
		}
		if (TitleStrKey != p1.TitleStrKey)
		{
			return false;
		}
		if (UnlockContentStrKey != p1.UnlockContentStrKey)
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
		if (GroupId != 0)
		{
			num ^= GroupId.GetHashCode();
		}
		if (RewardDropId != 0)
		{
			num ^= RewardDropId.GetHashCode();
		}
		if (FameInfoId != 0)
		{
			num ^= FameInfoId.GetHashCode();
		}
		if (TuneTitleInfoId != 0)
		{
			num ^= TuneTitleInfoId.GetHashCode();
		}
		if (TitleStrKey.Length != 0)
		{
			num ^= TitleStrKey.GetHashCode();
		}
		if (UnlockContentStrKey.Length != 0)
		{
			num ^= UnlockContentStrKey.GetHashCode();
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
		if (GroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GroupId);
		}
		if (RewardDropId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RewardDropId);
		}
		if (FameInfoId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(FameInfoId);
		}
		if (TuneTitleInfoId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TuneTitleInfoId);
		}
		if (TitleStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(TitleStrKey);
		}
		if (UnlockContentStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(UnlockContentStrKey);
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
		if (GroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupId);
		}
		if (RewardDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardDropId);
		}
		if (FameInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FameInfoId);
		}
		if (TuneTitleInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TuneTitleInfoId);
		}
		if (TitleStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleStrKey);
		}
		if (UnlockContentStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockContentStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMajorBattleFieldPerformanceInfo p1)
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
			if (p1.GroupId != 0)
			{
				GroupId = p1.GroupId;
			}
			if (p1.RewardDropId != 0)
			{
				RewardDropId = p1.RewardDropId;
			}
			if (p1.FameInfoId != 0)
			{
				FameInfoId = p1.FameInfoId;
			}
			if (p1.TuneTitleInfoId != 0)
			{
				TuneTitleInfoId = p1.TuneTitleInfoId;
			}
			if (p1.TitleStrKey.Length != 0)
			{
				TitleStrKey = p1.TitleStrKey;
			}
			if (p1.UnlockContentStrKey.Length != 0)
			{
				UnlockContentStrKey = p1.UnlockContentStrKey;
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
				GroupId = p1.ReadInt32();
				break;
			case 40u:
				RewardDropId = p1.ReadInt32();
				break;
			case 48u:
				FameInfoId = p1.ReadInt32();
				break;
			case 56u:
				TuneTitleInfoId = p1.ReadInt32();
				break;
			case 66u:
				TitleStrKey = string.Intern(p1.ReadString());
				break;
			case 74u:
				UnlockContentStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
