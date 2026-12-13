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

	public string Desc => ConfigDataUtils._0024MGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFengShenBattleSceneInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenBattleSceneInfo(ConfigDataFengShenBattleSceneInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Monster_ = _1.Monster_;
		MonsterLevel_ = _1.MonsterLevel_;
		DialogId_ = _1.DialogId_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenBattleSceneInfo Clone()
	{
		return new ConfigDataFengShenBattleSceneInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenBattleSceneInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenBattleSceneInfo _1)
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
		if (Monster != _1.Monster)
		{
			return false;
		}
		if (MonsterLevel != _1.MonsterLevel)
		{
			return false;
		}
		if (DialogId != _1.DialogId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Monster != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Monster);
		}
		if (MonsterLevel != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(MonsterLevel);
		}
		if (DialogId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(DialogId);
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
	public void MergeFrom(ConfigDataFengShenBattleSceneInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Monster != 0)
			{
				Monster = _1.Monster;
			}
			if (_1.MonsterLevel != 0)
			{
				MonsterLevel = _1.MonsterLevel;
			}
			if (_1.DialogId != 0)
			{
				DialogId = _1.DialogId;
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
				Monster = _1.ReadInt32();
				break;
			case 32u:
				MonsterLevel = _1.ReadInt32();
				break;
			case 40u:
				DialogId = _1.ReadInt32();
				break;
			case 50u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
