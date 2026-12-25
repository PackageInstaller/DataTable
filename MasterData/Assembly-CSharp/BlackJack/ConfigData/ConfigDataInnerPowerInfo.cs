using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerPowerInfo : IMessage<ConfigDataInnerPowerInfo>, IMessage, IEquatable<ConfigDataInnerPowerInfo>, IDeepCloneable<ConfigDataInnerPowerInfo>
{
	public ConfigDataInnerPowerUnitInfo AwakenUnit;

	public Dictionary<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>> Branch2Units = new Dictionary<InnerPowerBranch, List<ConfigDataInnerPowerUnitInfo>>(new InnerPowerBranchComparer());

	private static readonly MessageParser<ConfigDataInnerPowerInfo> _parser = new MessageParser<ConfigDataInnerPowerInfo>(() => new ConfigDataInnerPowerInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int MainFieldNumber = 4;

	private InnerPowerType Main_;

	public const int MainUnitsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_MainUnits_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> MainUnits_ = CommonFields.DefaultInts;

	public const int Support1FieldNumber = 6;

	private InnerPowerType Support1_;

	public const int Support1UnitsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_Support1Units_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> Support1Units_ = CommonFields.DefaultInts;

	public const int Support2FieldNumber = 8;

	private InnerPowerType Support2_;

	public const int Support2UnitsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_Support2Units_codec = FieldCodec.ForInt32(74u);

	private RepeatedField<int> Support2Units_ = CommonFields.DefaultInts;

	public const int SkillsFieldNumber = 10;

	private static readonly FieldCodec<InnerPowerSkillInfo> _repeated_Skills_codec = FieldCodec.ForMessage(82u, InnerPowerSkillInfo.Parser);

	private RepeatedField<InnerPowerSkillInfo> Skills_ = CommonFields.DefaultInnerPowerSkillInfos;

	public const int AwakenFieldNumber = 11;

	private int Awaken_;

	public const int NameStrKeyFieldNumber = 12;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerPowerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerPowerInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public InnerPowerType Main
	{
		get
		{
			return Main_;
		}
		set
		{
			Main_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MainUnits => MainUnits_;

	[DebuggerNonUserCode]
	public InnerPowerType Support1
	{
		get
		{
			return Support1_;
		}
		set
		{
			Support1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Support1Units => Support1Units_;

	[DebuggerNonUserCode]
	public InnerPowerType Support2
	{
		get
		{
			return Support2_;
		}
		set
		{
			Support2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Support2Units => Support2Units_;

	[DebuggerNonUserCode]
	public RepeatedField<InnerPowerSkillInfo> Skills => Skills_;

	[DebuggerNonUserCode]
	public int Awaken
	{
		get
		{
			return Awaken_;
		}
		set
		{
			Awaken_ = value;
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

	public int GetMaxInnerPowerUnitLevel(InnerPowerBranch p1)
	{
		if (Branch2Units.TryGetValue(p1, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerInfo(ConfigDataInnerPowerInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		Main_ = p1.Main_;
		MainUnits_ = p1.MainUnits_.Clone();
		Support1_ = p1.Support1_;
		Support1Units_ = p1.Support1Units_.Clone();
		Support2_ = p1.Support2_;
		Support2Units_ = p1.Support2Units_.Clone();
		Skills_ = p1.Skills_.Clone();
		Awaken_ = p1.Awaken_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerInfo Clone()
	{
		return new ConfigDataInnerPowerInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInnerPowerInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerPowerInfo p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (Main != p1.Main)
		{
			return false;
		}
		if (!MainUnits_.Equals(p1.MainUnits_))
		{
			return false;
		}
		if (Support1 != p1.Support1)
		{
			return false;
		}
		if (!Support1Units_.Equals(p1.Support1Units_))
		{
			return false;
		}
		if (Support2 != p1.Support2)
		{
			return false;
		}
		if (!Support2Units_.Equals(p1.Support2Units_))
		{
			return false;
		}
		if (!Skills_.Equals(p1.Skills_))
		{
			return false;
		}
		if (Awaken != p1.Awaken)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		if (Main != InnerPowerType.InnerPowerType_Unknow)
		{
			num ^= Main.GetHashCode();
		}
		num ^= MainUnits_.GetHashCode();
		if (Support1 != InnerPowerType.InnerPowerType_Unknow)
		{
			num ^= Support1.GetHashCode();
		}
		num ^= Support1Units_.GetHashCode();
		if (Support2 != InnerPowerType.InnerPowerType_Unknow)
		{
			num ^= Support2.GetHashCode();
		}
		num ^= Support2Units_.GetHashCode();
		num ^= Skills_.GetHashCode();
		if (Awaken != 0)
		{
			num ^= Awaken.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		if (Main != InnerPowerType.InnerPowerType_Unknow)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)Main);
		}
		MainUnits_.WriteTo(p1, _repeated_MainUnits_codec);
		if (Support1 != InnerPowerType.InnerPowerType_Unknow)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)Support1);
		}
		Support1Units_.WriteTo(p1, _repeated_Support1Units_codec);
		if (Support2 != InnerPowerType.InnerPowerType_Unknow)
		{
			p1.WriteRawTag(64);
			p1.WriteEnum((int)Support2);
		}
		Support2Units_.WriteTo(p1, _repeated_Support2Units_codec);
		Skills_.WriteTo(p1, _repeated_Skills_codec);
		if (Awaken != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Awaken);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(NameStrKey);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		if (Main != InnerPowerType.InnerPowerType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Main);
		}
		num += MainUnits_.CalculateSize(_repeated_MainUnits_codec);
		if (Support1 != InnerPowerType.InnerPowerType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Support1);
		}
		num += Support1Units_.CalculateSize(_repeated_Support1Units_codec);
		if (Support2 != InnerPowerType.InnerPowerType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Support2);
		}
		num += Support2Units_.CalculateSize(_repeated_Support2Units_codec);
		num += Skills_.CalculateSize(_repeated_Skills_codec);
		if (Awaken != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Awaken);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerPowerInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (p1.Main != InnerPowerType.InnerPowerType_Unknow)
		{
			Main = p1.Main;
		}
		if (MainUnits_ == CommonFields.DefaultInts)
		{
			MainUnits_ = CommonFields.TempInts;
			MainUnits_.Add(p1.MainUnits_);
			if (MainUnits_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MainUnits_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MainUnits_.Add(p1.MainUnits_);
		}
		if (p1.Support1 != InnerPowerType.InnerPowerType_Unknow)
		{
			Support1 = p1.Support1;
		}
		if (Support1Units_ == CommonFields.DefaultInts)
		{
			Support1Units_ = CommonFields.TempInts;
			Support1Units_.Add(p1.Support1Units_);
			if (Support1Units_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Support1Units_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Support1Units_.Add(p1.Support1Units_);
		}
		if (p1.Support2 != InnerPowerType.InnerPowerType_Unknow)
		{
			Support2 = p1.Support2;
		}
		if (Support2Units_ == CommonFields.DefaultInts)
		{
			Support2Units_ = CommonFields.TempInts;
			Support2Units_.Add(p1.Support2Units_);
			if (Support2Units_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Support2Units_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Support2Units_.Add(p1.Support2Units_);
		}
		if (Skills_ == CommonFields.DefaultInnerPowerSkillInfos)
		{
			Skills_ = CommonFields.TempInnerPowerSkillInfos;
			Skills_.Add(p1.Skills_);
			if (Skills_.Count != 0)
			{
				CommonFields.TempInnerPowerSkillInfos = new RepeatedField<InnerPowerSkillInfo>();
			}
			else
			{
				Skills_ = CommonFields.DefaultInnerPowerSkillInfos;
			}
		}
		else
		{
			Skills_.Add(p1.Skills_);
		}
		if (p1.Awaken != 0)
		{
			Awaken = p1.Awaken;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
				Main_ = (InnerPowerType)p1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (MainUnits_ == CommonFields.DefaultInts)
				{
					MainUnits_ = CommonFields.TempInts;
					MainUnits_.AddEntriesFrom(p1, _repeated_MainUnits_codec);
					if (MainUnits_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MainUnits_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MainUnits_.AddEntriesFrom(p1, _repeated_MainUnits_codec);
				}
				break;
			case 48u:
				Support1_ = (InnerPowerType)p1.ReadEnum();
				break;
			case 56u:
			case 58u:
				if (Support1Units_ == CommonFields.DefaultInts)
				{
					Support1Units_ = CommonFields.TempInts;
					Support1Units_.AddEntriesFrom(p1, _repeated_Support1Units_codec);
					if (Support1Units_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Support1Units_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Support1Units_.AddEntriesFrom(p1, _repeated_Support1Units_codec);
				}
				break;
			case 64u:
				Support2_ = (InnerPowerType)p1.ReadEnum();
				break;
			case 72u:
			case 74u:
				if (Support2Units_ == CommonFields.DefaultInts)
				{
					Support2Units_ = CommonFields.TempInts;
					Support2Units_.AddEntriesFrom(p1, _repeated_Support2Units_codec);
					if (Support2Units_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Support2Units_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Support2Units_.AddEntriesFrom(p1, _repeated_Support2Units_codec);
				}
				break;
			case 82u:
				if (Skills_ == CommonFields.DefaultInnerPowerSkillInfos)
				{
					Skills_ = CommonFields.TempInnerPowerSkillInfos;
					Skills_.AddEntriesFrom(p1, _repeated_Skills_codec);
					if (Skills_.Count != 0)
					{
						CommonFields.TempInnerPowerSkillInfos = new RepeatedField<InnerPowerSkillInfo>();
					}
					else
					{
						Skills_ = CommonFields.DefaultInnerPowerSkillInfos;
					}
				}
				else
				{
					Skills_.AddEntriesFrom(p1, _repeated_Skills_codec);
				}
				break;
			case 88u:
				Awaken = p1.ReadInt32();
				break;
			case 98u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
