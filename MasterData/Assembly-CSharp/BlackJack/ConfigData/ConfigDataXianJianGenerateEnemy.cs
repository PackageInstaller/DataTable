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
	public ConfigDataXianJianGenerateEnemy(ConfigDataXianJianGenerateEnemy _1)
		: this()
	{
		ID_ = _1.ID_;
		StageOneTotalHP_ = _1.StageOneTotalHP_;
		StageTwoTotalHP_ = _1.StageTwoTotalHP_;
		StageThreeTotalHP_ = _1.StageThreeTotalHP_;
		Level_ = _1.Level_;
		Group_ = _1.Group_;
		SpawnRule_ = _1.SpawnRule_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGenerateEnemy Clone()
	{
		return new ConfigDataXianJianGenerateEnemy(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXianJianGenerateEnemy);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGenerateEnemy _1)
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
		if (StageOneTotalHP != _1.StageOneTotalHP)
		{
			return false;
		}
		if (StageTwoTotalHP != _1.StageTwoTotalHP)
		{
			return false;
		}
		if (StageThreeTotalHP != _1.StageThreeTotalHP)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (Group != _1.Group)
		{
			return false;
		}
		if (!SpawnRule_.Equals(_1.SpawnRule_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (StageOneTotalHP != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(StageOneTotalHP);
		}
		if (StageTwoTotalHP != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(StageTwoTotalHP);
		}
		if (StageThreeTotalHP != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(StageThreeTotalHP);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(Level);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(Group);
		}
		SpawnRule_.WriteTo(_1, _repeated_SpawnRule_codec);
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
	public void MergeFrom(ConfigDataXianJianGenerateEnemy _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.StageOneTotalHP != 0)
		{
			StageOneTotalHP = _1.StageOneTotalHP;
		}
		if (_1.StageTwoTotalHP != 0)
		{
			StageTwoTotalHP = _1.StageTwoTotalHP;
		}
		if (_1.StageThreeTotalHP != 0)
		{
			StageThreeTotalHP = _1.StageThreeTotalHP;
		}
		if (_1.Level != 0)
		{
			Level = _1.Level;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (SpawnRule_ == CommonFields.DefaultXianJianGenerateEnemys)
		{
			SpawnRule_ = CommonFields.TempXianJianGenerateEnemys;
			SpawnRule_.Add(_1.SpawnRule_);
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
			SpawnRule_.Add(_1.SpawnRule_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				StageOneTotalHP = _1.ReadInt32();
				break;
			case 32u:
				StageTwoTotalHP = _1.ReadInt32();
				break;
			case 40u:
				StageThreeTotalHP = _1.ReadInt32();
				break;
			case 48u:
				Level = _1.ReadInt32();
				break;
			case 56u:
				Group = _1.ReadInt32();
				break;
			case 66u:
				if (SpawnRule_ == CommonFields.DefaultXianJianGenerateEnemys)
				{
					SpawnRule_ = CommonFields.TempXianJianGenerateEnemys;
					SpawnRule_.AddEntriesFrom(_1, _repeated_SpawnRule_codec);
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
					SpawnRule_.AddEntriesFrom(_1, _repeated_SpawnRule_codec);
				}
				break;
			}
		}
	}
}
