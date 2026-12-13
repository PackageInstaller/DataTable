using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenPracticeNodeInfo : IMessage<ConfigDataFengShenPracticeNodeInfo>, IMessage, IEquatable<ConfigDataFengShenPracticeNodeInfo>, IDeepCloneable<ConfigDataFengShenPracticeNodeInfo>
{
	private static readonly MessageParser<ConfigDataFengShenPracticeNodeInfo> _parser = new MessageParser<ConfigDataFengShenPracticeNodeInfo>(() => new ConfigDataFengShenPracticeNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChiefIdFieldNumber = 3;

	private int ChiefId_;

	public const int RoundIdFieldNumber = 4;

	private int RoundId_;

	public const int PreNodesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_PreNodes_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> PreNodes_ = CommonFields.DefaultInts;

	public const int NeedTrainingPropertyFieldNumber = 6;

	private static readonly FieldCodec<FengShenTrainingProperty> _repeated_NeedTrainingProperty_codec = FieldCodec.ForMessage(50u, FengShenTrainingProperty.Parser);

	private RepeatedField<FengShenTrainingProperty> NeedTrainingProperty_ = CommonFields.DefaultFengShenTrainingPropertys;

	public const int AddTeamExpFieldNumber = 7;

	private int AddTeamExp_;

	public const int UnlockFaBaoIdFieldNumber = 8;

	private int UnlockFaBaoId_;

	public const int UnlockAffixTypeFieldNumber = 9;

	private AffixType UnlockAffixType_;

	public const int EffectTypeFieldNumber = 10;

	private AffixEffectTarget EffectType_;

	public const int ParamFieldNumber = 11;

	private int Param_;

	public const int SpecifyBuffFieldNumber = 12;

	private int SpecifyBuff_;

	public const int SpecifyCharIdFieldNumber = 13;

	private int SpecifyCharId_;

	public const int NodeNormalIconResPathFieldNumber = 14;

	private string NodeNormalIconResPath_ = "";

	public const int NodeGrayIconResPathFieldNumber = 15;

	private string NodeGrayIconResPath_ = "";

	public const int NameStrKeyFieldNumber = 16;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 17;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenPracticeNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenPracticeNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ChiefId
	{
		get
		{
			return ChiefId_;
		}
		set
		{
			ChiefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PreNodes => PreNodes_;

	[DebuggerNonUserCode]
	public RepeatedField<FengShenTrainingProperty> NeedTrainingProperty => NeedTrainingProperty_;

	[DebuggerNonUserCode]
	public int AddTeamExp
	{
		get
		{
			return AddTeamExp_;
		}
		set
		{
			AddTeamExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UnlockFaBaoId
	{
		get
		{
			return UnlockFaBaoId_;
		}
		set
		{
			UnlockFaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AffixType UnlockAffixType
	{
		get
		{
			return UnlockAffixType_;
		}
		set
		{
			UnlockAffixType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AffixEffectTarget EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param
	{
		get
		{
			return Param_;
		}
		set
		{
			Param_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpecifyBuff
	{
		get
		{
			return SpecifyBuff_;
		}
		set
		{
			SpecifyBuff_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SpecifyCharId
	{
		get
		{
			return SpecifyCharId_;
		}
		set
		{
			SpecifyCharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NodeNormalIconResPath
	{
		get
		{
			return NodeNormalIconResPath_;
		}
		set
		{
			NodeNormalIconResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NodeGrayIconResPath
	{
		get
		{
			return NodeGrayIconResPath_;
		}
		set
		{
			NodeGrayIconResPath_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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
	public ConfigDataFengShenPracticeNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenPracticeNodeInfo(ConfigDataFengShenPracticeNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChiefId_ = _1.ChiefId_;
		RoundId_ = _1.RoundId_;
		PreNodes_ = _1.PreNodes_.Clone();
		NeedTrainingProperty_ = _1.NeedTrainingProperty_.Clone();
		AddTeamExp_ = _1.AddTeamExp_;
		UnlockFaBaoId_ = _1.UnlockFaBaoId_;
		UnlockAffixType_ = _1.UnlockAffixType_;
		EffectType_ = _1.EffectType_;
		Param_ = _1.Param_;
		SpecifyBuff_ = _1.SpecifyBuff_;
		SpecifyCharId_ = _1.SpecifyCharId_;
		NodeNormalIconResPath_ = _1.NodeNormalIconResPath_;
		NodeGrayIconResPath_ = _1.NodeGrayIconResPath_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenPracticeNodeInfo Clone()
	{
		return new ConfigDataFengShenPracticeNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenPracticeNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenPracticeNodeInfo _1)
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
		if (ChiefId != _1.ChiefId)
		{
			return false;
		}
		if (RoundId != _1.RoundId)
		{
			return false;
		}
		if (!PreNodes_.Equals(_1.PreNodes_))
		{
			return false;
		}
		if (!NeedTrainingProperty_.Equals(_1.NeedTrainingProperty_))
		{
			return false;
		}
		if (AddTeamExp != _1.AddTeamExp)
		{
			return false;
		}
		if (UnlockFaBaoId != _1.UnlockFaBaoId)
		{
			return false;
		}
		if (UnlockAffixType != _1.UnlockAffixType)
		{
			return false;
		}
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (Param != _1.Param)
		{
			return false;
		}
		if (SpecifyBuff != _1.SpecifyBuff)
		{
			return false;
		}
		if (SpecifyCharId != _1.SpecifyCharId)
		{
			return false;
		}
		if (NodeNormalIconResPath != _1.NodeNormalIconResPath)
		{
			return false;
		}
		if (NodeGrayIconResPath != _1.NodeGrayIconResPath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (ChiefId != 0)
		{
			num ^= ChiefId.GetHashCode();
		}
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		num ^= PreNodes_.GetHashCode();
		num ^= NeedTrainingProperty_.GetHashCode();
		if (AddTeamExp != 0)
		{
			num ^= AddTeamExp.GetHashCode();
		}
		if (UnlockFaBaoId != 0)
		{
			num ^= UnlockFaBaoId.GetHashCode();
		}
		if (UnlockAffixType != AffixType.AffixType_None)
		{
			num ^= UnlockAffixType.GetHashCode();
		}
		if (EffectType != AffixEffectTarget.AffixEffectTarget_None)
		{
			num ^= EffectType.GetHashCode();
		}
		if (Param != 0)
		{
			num ^= Param.GetHashCode();
		}
		if (SpecifyBuff != 0)
		{
			num ^= SpecifyBuff.GetHashCode();
		}
		if (SpecifyCharId != 0)
		{
			num ^= SpecifyCharId.GetHashCode();
		}
		if (NodeNormalIconResPath.Length != 0)
		{
			num ^= NodeNormalIconResPath.GetHashCode();
		}
		if (NodeGrayIconResPath.Length != 0)
		{
			num ^= NodeGrayIconResPath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (ChiefId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChiefId);
		}
		if (RoundId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(RoundId);
		}
		PreNodes_.WriteTo(_1, _repeated_PreNodes_codec);
		NeedTrainingProperty_.WriteTo(_1, _repeated_NeedTrainingProperty_codec);
		if (AddTeamExp != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(AddTeamExp);
		}
		if (UnlockFaBaoId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(UnlockFaBaoId);
		}
		if (UnlockAffixType != AffixType.AffixType_None)
		{
			_1.WriteRawTag(72);
			_1.WriteEnum((int)UnlockAffixType);
		}
		if (EffectType != AffixEffectTarget.AffixEffectTarget_None)
		{
			_1.WriteRawTag(80);
			_1.WriteEnum((int)EffectType);
		}
		if (Param != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Param);
		}
		if (SpecifyBuff != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(SpecifyBuff);
		}
		if (SpecifyCharId != 0)
		{
			_1.WriteRawTag(104);
			_1.WriteInt32(SpecifyCharId);
		}
		if (NodeNormalIconResPath.Length != 0)
		{
			_1.WriteRawTag(114);
			_1.WriteString(NodeNormalIconResPath);
		}
		if (NodeGrayIconResPath.Length != 0)
		{
			_1.WriteRawTag(122);
			_1.WriteString(NodeGrayIconResPath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(130, 1);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(138, 1);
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
		if (ChiefId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefId);
		}
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		num += PreNodes_.CalculateSize(_repeated_PreNodes_codec);
		num += NeedTrainingProperty_.CalculateSize(_repeated_NeedTrainingProperty_codec);
		if (AddTeamExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AddTeamExp);
		}
		if (UnlockFaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockFaBaoId);
		}
		if (UnlockAffixType != AffixType.AffixType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnlockAffixType);
		}
		if (EffectType != AffixEffectTarget.AffixEffectTarget_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		if (Param != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param);
		}
		if (SpecifyBuff != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecifyBuff);
		}
		if (SpecifyCharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpecifyCharId);
		}
		if (NodeNormalIconResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NodeNormalIconResPath);
		}
		if (NodeGrayIconResPath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NodeGrayIconResPath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenPracticeNodeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ChiefId != 0)
		{
			ChiefId = _1.ChiefId;
		}
		if (_1.RoundId != 0)
		{
			RoundId = _1.RoundId;
		}
		if (PreNodes_ == CommonFields.DefaultInts)
		{
			PreNodes_ = CommonFields.TempInts;
			PreNodes_.Add(_1.PreNodes_);
			if (PreNodes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreNodes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreNodes_.Add(_1.PreNodes_);
		}
		if (NeedTrainingProperty_ == CommonFields.DefaultFengShenTrainingPropertys)
		{
			NeedTrainingProperty_ = CommonFields.TempFengShenTrainingPropertys;
			NeedTrainingProperty_.Add(_1.NeedTrainingProperty_);
			if (NeedTrainingProperty_.Count != 0)
			{
				CommonFields.TempFengShenTrainingPropertys = new RepeatedField<FengShenTrainingProperty>();
			}
			else
			{
				NeedTrainingProperty_ = CommonFields.DefaultFengShenTrainingPropertys;
			}
		}
		else
		{
			NeedTrainingProperty_.Add(_1.NeedTrainingProperty_);
		}
		if (_1.AddTeamExp != 0)
		{
			AddTeamExp = _1.AddTeamExp;
		}
		if (_1.UnlockFaBaoId != 0)
		{
			UnlockFaBaoId = _1.UnlockFaBaoId;
		}
		if (_1.UnlockAffixType != AffixType.AffixType_None)
		{
			UnlockAffixType = _1.UnlockAffixType;
		}
		if (_1.EffectType != AffixEffectTarget.AffixEffectTarget_None)
		{
			EffectType = _1.EffectType;
		}
		if (_1.Param != 0)
		{
			Param = _1.Param;
		}
		if (_1.SpecifyBuff != 0)
		{
			SpecifyBuff = _1.SpecifyBuff;
		}
		if (_1.SpecifyCharId != 0)
		{
			SpecifyCharId = _1.SpecifyCharId;
		}
		if (_1.NodeNormalIconResPath.Length != 0)
		{
			NodeNormalIconResPath = _1.NodeNormalIconResPath;
		}
		if (_1.NodeGrayIconResPath.Length != 0)
		{
			NodeGrayIconResPath = _1.NodeGrayIconResPath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				ChiefId = _1.ReadInt32();
				break;
			case 32u:
				RoundId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (PreNodes_ == CommonFields.DefaultInts)
				{
					PreNodes_ = CommonFields.TempInts;
					PreNodes_.AddEntriesFrom(_1, _repeated_PreNodes_codec);
					if (PreNodes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreNodes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreNodes_.AddEntriesFrom(_1, _repeated_PreNodes_codec);
				}
				break;
			case 50u:
				if (NeedTrainingProperty_ == CommonFields.DefaultFengShenTrainingPropertys)
				{
					NeedTrainingProperty_ = CommonFields.TempFengShenTrainingPropertys;
					NeedTrainingProperty_.AddEntriesFrom(_1, _repeated_NeedTrainingProperty_codec);
					if (NeedTrainingProperty_.Count != 0)
					{
						CommonFields.TempFengShenTrainingPropertys = new RepeatedField<FengShenTrainingProperty>();
					}
					else
					{
						NeedTrainingProperty_ = CommonFields.DefaultFengShenTrainingPropertys;
					}
				}
				else
				{
					NeedTrainingProperty_.AddEntriesFrom(_1, _repeated_NeedTrainingProperty_codec);
				}
				break;
			case 56u:
				AddTeamExp = _1.ReadInt32();
				break;
			case 64u:
				UnlockFaBaoId = _1.ReadInt32();
				break;
			case 72u:
				UnlockAffixType_ = (AffixType)_1.ReadEnum();
				break;
			case 80u:
				EffectType_ = (AffixEffectTarget)_1.ReadEnum();
				break;
			case 88u:
				Param = _1.ReadInt32();
				break;
			case 96u:
				SpecifyBuff = _1.ReadInt32();
				break;
			case 104u:
				SpecifyCharId = _1.ReadInt32();
				break;
			case 114u:
				NodeNormalIconResPath = string.Intern(_1.ReadString());
				break;
			case 122u:
				NodeGrayIconResPath = string.Intern(_1.ReadString());
				break;
			case 130u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 138u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
