using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXianJianGenerateEnemy : IMessage<ConfigDataXianJianGenerateEnemy>, IMessage, IEquatable<ConfigDataXianJianGenerateEnemy>, IDeepCloneable<ConfigDataXianJianGenerateEnemy>
{
	private static readonly MessageParser<ConfigDataXianJianGenerateEnemy> _parser = new MessageParser<ConfigDataXianJianGenerateEnemy>(() => new ConfigDataXianJianGenerateEnemy());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int StageOneTotalHPFieldNumber = 3;

	private int StageOneTotalHP_;

	public const int StageTwoTotalHPFieldNumber = 4;

	private int StageTwoTotalHP_;

	public const int StageThreeTotalHPFieldNumber = 5;

	private int StageThreeTotalHP_;

	public const int LevelFieldNumber = 6;

	private int Level_;

	public const int GroupFieldNumber = 7;

	private int Group_;

	public const int SpawnRuleFieldNumber = 8;

	private static readonly FieldCodec<XianJianGenerateEnemy> _repeated_SpawnRule_codec = FieldCodec.ForMessage(66u, XianJianGenerateEnemy.Parser);

	private RepeatedField<XianJianGenerateEnemy> SpawnRule_ = CommonFields.DefaultXianJianGenerateEnemys;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXianJianGenerateEnemy> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXianJianGenerateEnemyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int StageOneTotalHP
	{
		get
		{
			return StageOneTotalHP_;
		}
		set
		{
			StageOneTotalHP_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageTwoTotalHP
	{
		get
		{
			return StageTwoTotalHP_;
		}
		set
		{
			StageTwoTotalHP_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int StageThreeTotalHP
	{
		get
		{
			return StageThreeTotalHP_;
		}
		set
		{
			StageThreeTotalHP_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<XianJianGenerateEnemy> SpawnRule => SpawnRule_;

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateEnemy()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateEnemy(ConfigDataXianJianGenerateEnemy p1)
		: this()
	{
		ID_ = p1.ID_;
		StageOneTotalHP_ = p1.StageOneTotalHP_;
		StageTwoTotalHP_ = p1.StageTwoTotalHP_;
		StageThreeTotalHP_ = p1.StageThreeTotalHP_;
		Level_ = p1.Level_;
		Group_ = p1.Group_;
		SpawnRule_ = p1.SpawnRule_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateEnemy Clone()
	{
		return new ConfigDataXianJianGenerateEnemy(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXianJianGenerateEnemy);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGenerateEnemy p1)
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
		if (StageOneTotalHP != p1.StageOneTotalHP)
		{
			return false;
		}
		if (StageTwoTotalHP != p1.StageTwoTotalHP)
		{
			return false;
		}
		if (StageThreeTotalHP != p1.StageThreeTotalHP)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (!SpawnRule_.Equals(p1.SpawnRule_))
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
		if (StageOneTotalHP != 0)
		{
			num ^= StageOneTotalHP.GetHashCode();
		}
		if (StageTwoTotalHP != 0)
		{
			num ^= StageTwoTotalHP.GetHashCode();
		}
		if (StageThreeTotalHP != 0)
		{
			num ^= StageThreeTotalHP.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		num ^= SpawnRule_.GetHashCode();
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
		if (StageOneTotalHP != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(StageOneTotalHP);
		}
		if (StageTwoTotalHP != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(StageTwoTotalHP);
		}
		if (StageThreeTotalHP != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(StageThreeTotalHP);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Level);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(Group);
		}
		SpawnRule_.WriteTo(p1, _repeated_SpawnRule_codec);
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
		if (StageOneTotalHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageOneTotalHP);
		}
		if (StageTwoTotalHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageTwoTotalHP);
		}
		if (StageThreeTotalHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageThreeTotalHP);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		num += SpawnRule_.CalculateSize(_repeated_SpawnRule_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXianJianGenerateEnemy p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.StageOneTotalHP != 0)
		{
			StageOneTotalHP = p1.StageOneTotalHP;
		}
		if (p1.StageTwoTotalHP != 0)
		{
			StageTwoTotalHP = p1.StageTwoTotalHP;
		}
		if (p1.StageThreeTotalHP != 0)
		{
			StageThreeTotalHP = p1.StageThreeTotalHP;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (SpawnRule_ == CommonFields.DefaultXianJianGenerateEnemys)
		{
			SpawnRule_ = CommonFields.TempXianJianGenerateEnemys;
			SpawnRule_.Add(p1.SpawnRule_);
			if (SpawnRule_.Count != 0)
			{
				CommonFields.TempXianJianGenerateEnemys = new RepeatedField<XianJianGenerateEnemy>();
			}
			else
			{
				SpawnRule_ = CommonFields.DefaultXianJianGenerateEnemys;
			}
		}
		else
		{
			SpawnRule_.Add(p1.SpawnRule_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				StageOneTotalHP = p1.ReadInt32();
				break;
			case 32u:
				StageTwoTotalHP = p1.ReadInt32();
				break;
			case 40u:
				StageThreeTotalHP = p1.ReadInt32();
				break;
			case 48u:
				Level = p1.ReadInt32();
				break;
			case 56u:
				Group = p1.ReadInt32();
				break;
			case 66u:
				if (SpawnRule_ == CommonFields.DefaultXianJianGenerateEnemys)
				{
					SpawnRule_ = CommonFields.TempXianJianGenerateEnemys;
					SpawnRule_.AddEntriesFrom(p1, _repeated_SpawnRule_codec);
					if (SpawnRule_.Count != 0)
					{
						CommonFields.TempXianJianGenerateEnemys = new RepeatedField<XianJianGenerateEnemy>();
					}
					else
					{
						SpawnRule_ = CommonFields.DefaultXianJianGenerateEnemys;
					}
				}
				else
				{
					SpawnRule_.AddEntriesFrom(p1, _repeated_SpawnRule_codec);
				}
				break;
			}
		}
	}
}
