using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenBattleSceneInfo : IMessage<ConfigDataFengShenBattleSceneInfo>, IMessage, IEquatable<ConfigDataFengShenBattleSceneInfo>, IDeepCloneable<ConfigDataFengShenBattleSceneInfo>
{
	private static readonly MessageParser<ConfigDataFengShenBattleSceneInfo> _parser = new MessageParser<ConfigDataFengShenBattleSceneInfo>(() => new ConfigDataFengShenBattleSceneInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MonsterFieldNumber = 3;

	private int Monster_;

	public const int MonsterLevelFieldNumber = 4;

	private int MonsterLevel_;

	public const int DialogIdFieldNumber = 5;

	private int DialogId_;

	public const int DescStrKeyFieldNumber = 6;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenBattleSceneInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenBattleSceneInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Monster
	{
		get
		{
			return Monster_;
		}
		set
		{
			Monster_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MonsterLevel
	{
		get
		{
			return MonsterLevel_;
		}
		set
		{
			MonsterLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DialogId
	{
		get
		{
			return DialogId_;
		}
		set
		{
			DialogId_ = value;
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenBattleSceneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenBattleSceneInfo(ConfigDataFengShenBattleSceneInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Monster_ = p1.Monster_;
		MonsterLevel_ = p1.MonsterLevel_;
		DialogId_ = p1.DialogId_;
		DescStrKey_ = p1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenBattleSceneInfo Clone()
	{
		return new ConfigDataFengShenBattleSceneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFengShenBattleSceneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenBattleSceneInfo p1)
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
		if (Monster != p1.Monster)
		{
			return false;
		}
		if (MonsterLevel != p1.MonsterLevel)
		{
			return false;
		}
		if (DialogId != p1.DialogId)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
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
		if (Monster != 0)
		{
			num ^= Monster.GetHashCode();
		}
		if (MonsterLevel != 0)
		{
			num ^= MonsterLevel.GetHashCode();
		}
		if (DialogId != 0)
		{
			num ^= DialogId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Monster != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Monster);
		}
		if (MonsterLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(MonsterLevel);
		}
		if (DialogId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(DialogId);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(DescStrKey);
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
		if (Monster != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Monster);
		}
		if (MonsterLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterLevel);
		}
		if (DialogId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DialogId);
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
	public void MergeFrom(ConfigDataFengShenBattleSceneInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Monster != 0)
			{
				Monster = p1.Monster;
			}
			if (p1.MonsterLevel != 0)
			{
				MonsterLevel = p1.MonsterLevel;
			}
			if (p1.DialogId != 0)
			{
				DialogId = p1.DialogId;
			}
			if (p1.DescStrKey.Length != 0)
			{
				DescStrKey = p1.DescStrKey;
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
				Monster = p1.ReadInt32();
				break;
			case 32u:
				MonsterLevel = p1.ReadInt32();
				break;
			case 40u:
				DialogId = p1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
