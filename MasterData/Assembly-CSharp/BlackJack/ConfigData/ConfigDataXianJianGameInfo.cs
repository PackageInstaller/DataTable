using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXianJianGameInfo : IMessage<ConfigDataXianJianGameInfo>, IMessage, IEquatable<ConfigDataXianJianGameInfo>, IDeepCloneable<ConfigDataXianJianGameInfo>
{
	private static readonly MessageParser<ConfigDataXianJianGameInfo> _parser = new MessageParser<ConfigDataXianJianGameInfo>(() => new ConfigDataXianJianGameInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MissionListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_MissionList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> MissionList_ = CommonFields.DefaultInts;

	public const int LevelGroupFieldNumber = 4;

	private int LevelGroup_;

	public const int GenerateEnemyGroupFieldNumber = 5;

	private int GenerateEnemyGroup_;

	public const int GenerateBuffGroupFieldNumber = 6;

	private int GenerateBuffGroup_;

	public const int EnemyListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_EnemyList_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> EnemyList_ = CommonFields.DefaultInts;

	public const int CrystalTotalHPFieldNumber = 8;

	private int CrystalTotalHP_;

	public const int TotalGameSecondsFieldNumber = 9;

	private int TotalGameSeconds_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXianJianGameInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXianJianGameInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> MissionList => MissionList_;

	[DebuggerNonUserCode]
	public int LevelGroup
	{
		get
		{
			return LevelGroup_;
		}
		set
		{
			LevelGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GenerateEnemyGroup
	{
		get
		{
			return GenerateEnemyGroup_;
		}
		set
		{
			GenerateEnemyGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GenerateBuffGroup
	{
		get
		{
			return GenerateBuffGroup_;
		}
		set
		{
			GenerateBuffGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EnemyList => EnemyList_;

	[DebuggerNonUserCode]
	public int CrystalTotalHP
	{
		get
		{
			return CrystalTotalHP_;
		}
		set
		{
			CrystalTotalHP_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalGameSeconds
	{
		get
		{
			return TotalGameSeconds_;
		}
		set
		{
			TotalGameSeconds_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameInfo(ConfigDataXianJianGameInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		MissionList_ = p1.MissionList_.Clone();
		LevelGroup_ = p1.LevelGroup_;
		GenerateEnemyGroup_ = p1.GenerateEnemyGroup_;
		GenerateBuffGroup_ = p1.GenerateBuffGroup_;
		EnemyList_ = p1.EnemyList_.Clone();
		CrystalTotalHP_ = p1.CrystalTotalHP_;
		TotalGameSeconds_ = p1.TotalGameSeconds_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXianJianGameInfo Clone()
	{
		return new ConfigDataXianJianGameInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXianJianGameInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXianJianGameInfo p1)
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
		if (!MissionList_.Equals(p1.MissionList_))
		{
			return false;
		}
		if (LevelGroup != p1.LevelGroup)
		{
			return false;
		}
		if (GenerateEnemyGroup != p1.GenerateEnemyGroup)
		{
			return false;
		}
		if (GenerateBuffGroup != p1.GenerateBuffGroup)
		{
			return false;
		}
		if (!EnemyList_.Equals(p1.EnemyList_))
		{
			return false;
		}
		if (CrystalTotalHP != p1.CrystalTotalHP)
		{
			return false;
		}
		if (TotalGameSeconds != p1.TotalGameSeconds)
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
		num ^= MissionList_.GetHashCode();
		if (LevelGroup != 0)
		{
			num ^= LevelGroup.GetHashCode();
		}
		if (GenerateEnemyGroup != 0)
		{
			num ^= GenerateEnemyGroup.GetHashCode();
		}
		if (GenerateBuffGroup != 0)
		{
			num ^= GenerateBuffGroup.GetHashCode();
		}
		num ^= EnemyList_.GetHashCode();
		if (CrystalTotalHP != 0)
		{
			num ^= CrystalTotalHP.GetHashCode();
		}
		if (TotalGameSeconds != 0)
		{
			num ^= TotalGameSeconds.GetHashCode();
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
		MissionList_.WriteTo(p1, _repeated_MissionList_codec);
		if (LevelGroup != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelGroup);
		}
		if (GenerateEnemyGroup != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GenerateEnemyGroup);
		}
		if (GenerateBuffGroup != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GenerateBuffGroup);
		}
		EnemyList_.WriteTo(p1, _repeated_EnemyList_codec);
		if (CrystalTotalHP != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CrystalTotalHP);
		}
		if (TotalGameSeconds != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(TotalGameSeconds);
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
		num += MissionList_.CalculateSize(_repeated_MissionList_codec);
		if (LevelGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelGroup);
		}
		if (GenerateEnemyGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GenerateEnemyGroup);
		}
		if (GenerateBuffGroup != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GenerateBuffGroup);
		}
		num += EnemyList_.CalculateSize(_repeated_EnemyList_codec);
		if (CrystalTotalHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalTotalHP);
		}
		if (TotalGameSeconds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalGameSeconds);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXianJianGameInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (MissionList_ == CommonFields.DefaultInts)
		{
			MissionList_ = CommonFields.TempInts;
			MissionList_.Add(p1.MissionList_);
			if (MissionList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MissionList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MissionList_.Add(p1.MissionList_);
		}
		if (p1.LevelGroup != 0)
		{
			LevelGroup = p1.LevelGroup;
		}
		if (p1.GenerateEnemyGroup != 0)
		{
			GenerateEnemyGroup = p1.GenerateEnemyGroup;
		}
		if (p1.GenerateBuffGroup != 0)
		{
			GenerateBuffGroup = p1.GenerateBuffGroup;
		}
		if (EnemyList_ == CommonFields.DefaultInts)
		{
			EnemyList_ = CommonFields.TempInts;
			EnemyList_.Add(p1.EnemyList_);
			if (EnemyList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EnemyList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EnemyList_.Add(p1.EnemyList_);
		}
		if (p1.CrystalTotalHP != 0)
		{
			CrystalTotalHP = p1.CrystalTotalHP;
		}
		if (p1.TotalGameSeconds != 0)
		{
			TotalGameSeconds = p1.TotalGameSeconds;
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
			case 26u:
				if (MissionList_ == CommonFields.DefaultInts)
				{
					MissionList_ = CommonFields.TempInts;
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
					if (MissionList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MissionList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MissionList_.AddEntriesFrom(p1, _repeated_MissionList_codec);
				}
				break;
			case 32u:
				LevelGroup = p1.ReadInt32();
				break;
			case 40u:
				GenerateEnemyGroup = p1.ReadInt32();
				break;
			case 48u:
				GenerateBuffGroup = p1.ReadInt32();
				break;
			case 56u:
			case 58u:
				if (EnemyList_ == CommonFields.DefaultInts)
				{
					EnemyList_ = CommonFields.TempInts;
					EnemyList_.AddEntriesFrom(p1, _repeated_EnemyList_codec);
					if (EnemyList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EnemyList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EnemyList_.AddEntriesFrom(p1, _repeated_EnemyList_codec);
				}
				break;
			case 64u:
				CrystalTotalHP = p1.ReadInt32();
				break;
			case 72u:
				TotalGameSeconds = p1.ReadInt32();
				break;
			}
		}
	}
}
