using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelAchievementInfo : IMessage<ConfigDataHomeTravelAchievementInfo>, IMessage, IEquatable<ConfigDataHomeTravelAchievementInfo>, IDeepCloneable<ConfigDataHomeTravelAchievementInfo>
{
	public ConfigDataHomeTravelEventInfo BelongEventConf;

	private static readonly MessageParser<ConfigDataHomeTravelAchievementInfo> _parser = new MessageParser<ConfigDataHomeTravelAchievementInfo>(() => new ConfigDataHomeTravelAchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventTextIdFieldNumber = 3;

	private int EventTextId_;

	public const int RewardFieldNumber = 4;

	private int Reward_;

	public const int TitleLocFieldNumber = 5;

	private string TitleLoc_ = "";

	public const int DescLocFieldNumber = 6;

	private string DescLoc_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelAchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelAchievementInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int EventTextId
	{
		get
		{
			return EventTextId_;
		}
		set
		{
			EventTextId_ = value;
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
	public string TitleLoc
	{
		get
		{
			return TitleLoc_;
		}
		set
		{
			TitleLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Title => ConfigDataUtils._0024kGb(TitleLoc);

	[DebuggerNonUserCode]
	public string DescLoc
	{
		get
		{
			return DescLoc_;
		}
		set
		{
			DescLoc_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescLoc);

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelAchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelAchievementInfo(ConfigDataHomeTravelAchievementInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		EventTextId_ = _1.EventTextId_;
		Reward_ = _1.Reward_;
		TitleLoc_ = _1.TitleLoc_;
		DescLoc_ = _1.DescLoc_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelAchievementInfo Clone()
	{
		return new ConfigDataHomeTravelAchievementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelAchievementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelAchievementInfo _1)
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
		if (EventTextId != _1.EventTextId)
		{
			return false;
		}
		if (Reward != _1.Reward)
		{
			return false;
		}
		if (TitleLoc != _1.TitleLoc)
		{
			return false;
		}
		if (DescLoc != _1.DescLoc)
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
		if (EventTextId != 0)
		{
			num ^= EventTextId.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (TitleLoc.Length != 0)
		{
			num ^= TitleLoc.GetHashCode();
		}
		if (DescLoc.Length != 0)
		{
			num ^= DescLoc.GetHashCode();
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
		if (EventTextId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(EventTextId);
		}
		if (Reward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Reward);
		}
		if (TitleLoc.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(TitleLoc);
		}
		if (DescLoc.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescLoc);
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
		if (EventTextId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventTextId);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (TitleLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TitleLoc);
		}
		if (DescLoc.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescLoc);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelAchievementInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.EventTextId != 0)
			{
				EventTextId = _1.EventTextId;
			}
			if (_1.Reward != 0)
			{
				Reward = _1.Reward;
			}
			if (_1.TitleLoc.Length != 0)
			{
				TitleLoc = _1.TitleLoc;
			}
			if (_1.DescLoc.Length != 0)
			{
				DescLoc = _1.DescLoc;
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
				EventTextId = _1.ReadInt32();
				break;
			case 32u:
				Reward = _1.ReadInt32();
				break;
			case 42u:
				TitleLoc = string.Intern(_1.ReadString());
				break;
			case 50u:
				DescLoc = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
