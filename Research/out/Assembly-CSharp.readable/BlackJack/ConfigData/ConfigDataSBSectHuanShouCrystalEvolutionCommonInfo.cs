using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo : IMessage<ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo>, IMessage, IEquatable<ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo>, IDeepCloneable<ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo>
{
	public static Dictionary<int, ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo> s_CommonEvolutionInfoDict = new Dictionary<int, ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo>();

	private static readonly MessageParser<ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo> _parser = new MessageParser<ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo>(() => new ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NeedLevelFieldNumber = 3;

	private int NeedLevel_;

	public const int UnlockSectLevelFieldNumber = 4;

	private int UnlockSectLevel_;

	public const int UnLockAbilityIndexFieldNumber = 5;

	private int UnLockAbilityIndex_;

	public const int AddStatusFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AddStatus_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> AddStatus_ = CommonFields.DefaultInts;

	public static bool AllHasInit { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSBSectHuanShouCrystalEvolutionCommonInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NeedLevel
	{
		get
		{
			return NeedLevel_;
		}
		set
		{
			NeedLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockSectLevel
	{
		get
		{
			return UnlockSectLevel_;
		}
		set
		{
			UnlockSectLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnLockAbilityIndex
	{
		get
		{
			return UnLockAbilityIndex_;
		}
		set
		{
			UnLockAbilityIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AddStatus => AddStatus_;

	public static ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo GetCommonConfByEvolveTimes(int p1)
	{
		if (!AllHasInit)
		{
			ConfigDataLoader.Instance.GetAllConfigDataSBSectHuanShouCrystalEvolutionCommonInfo();
		}
		if (s_CommonEvolutionInfoDict.ContainsKey(p1))
		{
			return s_CommonEvolutionInfoDict.get_Item(p1);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NeedLevel_ = p1.NeedLevel_;
		UnlockSectLevel_ = p1.UnlockSectLevel_;
		UnLockAbilityIndex_ = p1.UnLockAbilityIndex_;
		AddStatus_ = p1.AddStatus_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo Clone()
	{
		return new ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo p1)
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
		if (NeedLevel != p1.NeedLevel)
		{
			return false;
		}
		if (UnlockSectLevel != p1.UnlockSectLevel)
		{
			return false;
		}
		if (UnLockAbilityIndex != p1.UnLockAbilityIndex)
		{
			return false;
		}
		if (!AddStatus_.Equals(p1.AddStatus_))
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
		if (NeedLevel != 0)
		{
			num ^= NeedLevel.GetHashCode();
		}
		if (UnlockSectLevel != 0)
		{
			num ^= UnlockSectLevel.GetHashCode();
		}
		if (UnLockAbilityIndex != 0)
		{
			num ^= UnLockAbilityIndex.GetHashCode();
		}
		num ^= AddStatus_.GetHashCode();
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
		if (NeedLevel != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NeedLevel);
		}
		if (UnlockSectLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(UnlockSectLevel);
		}
		if (UnLockAbilityIndex != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UnLockAbilityIndex);
		}
		AddStatus_.WriteTo(p1, _repeated_AddStatus_codec);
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
		if (NeedLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedLevel);
		}
		if (UnlockSectLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockSectLevel);
		}
		if (UnLockAbilityIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnLockAbilityIndex);
		}
		num += AddStatus_.CalculateSize(_repeated_AddStatus_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSBSectHuanShouCrystalEvolutionCommonInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NeedLevel != 0)
		{
			NeedLevel = p1.NeedLevel;
		}
		if (p1.UnlockSectLevel != 0)
		{
			UnlockSectLevel = p1.UnlockSectLevel;
		}
		if (p1.UnLockAbilityIndex != 0)
		{
			UnLockAbilityIndex = p1.UnLockAbilityIndex;
		}
		if (AddStatus_ == CommonFields.DefaultInts)
		{
			AddStatus_ = CommonFields.TempInts;
			AddStatus_.Add(p1.AddStatus_);
			if (AddStatus_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AddStatus_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AddStatus_.Add(p1.AddStatus_);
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
				NeedLevel = p1.ReadInt32();
				break;
			case 32u:
				UnlockSectLevel = p1.ReadInt32();
				break;
			case 40u:
				UnLockAbilityIndex = p1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (AddStatus_ == CommonFields.DefaultInts)
				{
					AddStatus_ = CommonFields.TempInts;
					AddStatus_.AddEntriesFrom(p1, _repeated_AddStatus_codec);
					if (AddStatus_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AddStatus_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AddStatus_.AddEntriesFrom(p1, _repeated_AddStatus_codec);
				}
				break;
			}
		}
	}
}
