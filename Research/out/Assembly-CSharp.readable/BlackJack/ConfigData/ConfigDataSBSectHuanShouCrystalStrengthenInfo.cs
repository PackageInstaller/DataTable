using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalStrengthenInfo : IMessage<ConfigDataSBSectHuanShouCrystalStrengthenInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalStrengthenInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalStrengthenInfo>
{
	public static Dictionary<int, int> s_LevelNeedAccumulateExpDict = new Dictionary<int, int>();

	public static Dictionary<int, ConfigDataSBSectHuanShouCrystalStrengthenInfo> s_Level2ConfDict = new Dictionary<int, ConfigDataSBSectHuanShouCrystalStrengthenInfo>();

	public static int MaxLevel = 1;

	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalStrengthenInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalStrengthenInfo>(() => new ConfigDataSBSectHuanShouCrystalStrengthenInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int NeedExpFieldNumber = 4;

	private int NeedExp_;

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalStrengthenInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalStrengthenInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedExp
	{
		get
		{
			return NeedExp_;
		}
		set
		{
			NeedExp_ = value;
		}
	}

	public static int GetMaxLevel()
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		return MaxLevel;
	}

	public static int GetLevelByExp(int p1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		int result = 0;
		for (int i = 1; i <= MaxLevel; i++)
		{
			if (p1 < s_LevelNeedAccumulateExpDict.get_Item(i))
			{
				return result;
			}
			result = i;
		}
		return result;
	}

	public static int GetLevelNeedAccumulateExp(int p1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		if (p1 <= 0)
		{
			return 0;
		}
		if (p1 >= MaxLevel)
		{
			return s_LevelNeedAccumulateExpDict.get_Item(MaxLevel);
		}
		return s_LevelNeedAccumulateExpDict.get_Item(p1);
	}

	public int GetLevelNeedExp(int p1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		if (s_Level2ConfDict.ContainsKey(p1))
		{
			return s_Level2ConfDict.get_Item(p1).NeedExp;
		}
		return 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalStrengthenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalStrengthenInfo(ConfigDataSBSectHuanShouCrystalStrengthenInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		NeedExp_ = p1.NeedExp_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalStrengthenInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalStrengthenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouCrystalStrengthenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalStrengthenInfo p1)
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
		if (Level != p1.Level)
		{
			return false;
		}
		if (NeedExp != p1.NeedExp)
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
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (NeedExp != 0)
		{
			num ^= NeedExp.GetHashCode();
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
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (NeedExp != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NeedExp);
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
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (NeedExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedExp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalStrengthenInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.NeedExp != 0)
			{
				NeedExp = p1.NeedExp;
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
				Level = p1.ReadInt32();
				break;
			case 32u:
				NeedExp = p1.ReadInt32();
				break;
			}
		}
	}
}
