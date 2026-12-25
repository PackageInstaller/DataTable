using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHalloweenLevelGroup : IMessage<ConfigDataHalloweenLevelGroup>, IMessage, IEquatable<ConfigDataHalloweenLevelGroup>, IDeepCloneable<ConfigDataHalloweenLevelGroup>
{
	public List<ConfigDataHalloweenLevel> Levels = new List<ConfigDataHalloweenLevel>();

	private static readonly MessageParser<ConfigDataHalloweenLevelGroup> _parser = new MessageParser<ConfigDataHalloweenLevelGroup>(() => new ConfigDataHalloweenLevelGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardFieldNumber = 3;

	private int Reward_;

	public const int Reward_IconFieldNumber = 4;

	private string Reward_Icon_ = "";

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int Reward_InfoStrKeyFieldNumber = 6;

	private string Reward_InfoStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHalloweenLevelGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHalloweenLevelGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Reward_Icon
	{
		get
		{
			return Reward_Icon_;
		}
		set
		{
			Reward_Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string Reward_InfoStrKey
	{
		get
		{
			return Reward_InfoStrKey_;
		}
		set
		{
			Reward_InfoStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Reward_Info => ConfigDataUtils._0024Shb(Reward_InfoStrKey);

	[DebuggerNonUserCode]
	public ConfigDataHalloweenLevelGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHalloweenLevelGroup(ConfigDataHalloweenLevelGroup p1)
		: this()
	{
		ID_ = p1.ID_;
		Reward_ = p1.Reward_;
		Reward_Icon_ = p1.Reward_Icon_;
		NameStrKey_ = p1.NameStrKey_;
		Reward_InfoStrKey_ = p1.Reward_InfoStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHalloweenLevelGroup Clone()
	{
		return new ConfigDataHalloweenLevelGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHalloweenLevelGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHalloweenLevelGroup p1)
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
		if (Reward != p1.Reward)
		{
			return false;
		}
		if (Reward_Icon != p1.Reward_Icon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (Reward_InfoStrKey != p1.Reward_InfoStrKey)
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
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (Reward_Icon.Length != 0)
		{
			num ^= Reward_Icon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (Reward_InfoStrKey.Length != 0)
		{
			num ^= Reward_InfoStrKey.GetHashCode();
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
		if (Reward != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Reward);
		}
		if (Reward_Icon.Length != 0)
		{
			p1.WriteRawTag(34);
			p1.WriteString(Reward_Icon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
		}
		if (Reward_InfoStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(Reward_InfoStrKey);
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
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (Reward_Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Reward_Icon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (Reward_InfoStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Reward_InfoStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHalloweenLevelGroup p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Reward != 0)
			{
				Reward = p1.Reward;
			}
			if (p1.Reward_Icon.Length != 0)
			{
				Reward_Icon = p1.Reward_Icon;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
			}
			if (p1.Reward_InfoStrKey.Length != 0)
			{
				Reward_InfoStrKey = p1.Reward_InfoStrKey;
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
				Reward = p1.ReadInt32();
				break;
			case 34u:
				Reward_Icon = string.Intern(p1.ReadString());
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 50u:
				Reward_InfoStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
