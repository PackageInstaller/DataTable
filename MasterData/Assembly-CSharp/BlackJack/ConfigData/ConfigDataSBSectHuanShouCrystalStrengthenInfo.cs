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

	public static int GetLevelByExp(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		int result = 0;
		for (int i = 1; i <= MaxLevel; i++)
		{
			if (_1 < s_LevelNeedAccumulateExpDict.get_Item(i))
			{
				return result;
			}
			result = i;
		}
		return result;
	}

	public static int GetLevelNeedAccumulateExp(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		if (_1 <= 0)
		{
			return 0;
		}
		if (_1 >= MaxLevel)
		{
			return s_LevelNeedAccumulateExpDict.get_Item(MaxLevel);
		}
		return s_LevelNeedAccumulateExpDict.get_Item(_1);
	}

	public int GetLevelNeedExp(int _1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalStrengthenInfo();
		}
		if (s_Level2ConfDict.ContainsKey(_1))
		{
			return s_Level2ConfDict.get_Item(_1).NeedExp;
		}
		return 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalStrengthenInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalStrengthenInfo(ConfigDataSBSectHuanShouCrystalStrengthenInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Level_ = _1.Level_;
		NeedExp_ = _1.NeedExp_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalStrengthenInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalStrengthenInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSBSectHuanShouCrystalStrengthenInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalStrengthenInfo _1)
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
		if (Level != _1.Level)
		{
			return false;
		}
		if (NeedExp != _1.NeedExp)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Level);
		}
		if (NeedExp != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(NeedExp);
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
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalStrengthenInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.NeedExp != 0)
			{
				NeedExp = _1.NeedExp;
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
				Level = _1.ReadInt32();
				break;
			case 32u:
				NeedExp = _1.ReadInt32();
				break;
			}
		}
	}
}
