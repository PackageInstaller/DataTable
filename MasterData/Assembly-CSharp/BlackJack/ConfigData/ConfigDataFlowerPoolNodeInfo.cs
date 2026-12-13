using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFlowerPoolNodeInfo : IMessage<ConfigDataFlowerPoolNodeInfo>, IMessage, IEquatable<ConfigDataFlowerPoolNodeInfo>, IDeepCloneable<ConfigDataFlowerPoolNodeInfo>
{
	public List<ConditionInfo> ConditionInfos = new List<ConditionInfo>();

	public ConfigDataFlowerPooGroupInfo BelongGroup;

	private static readonly MessageParser<ConfigDataFlowerPoolNodeInfo> _parser = new MessageParser<ConfigDataFlowerPoolNodeInfo>(() => new ConfigDataFlowerPoolNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int FlowerPoolLevelFieldNumber = 3;

	private int FlowerPoolLevel_;

	public const int IconFieldNumber = 4;

	private string Icon_ = "";

	public const int NodeFuncFieldNumber = 5;

	private static readonly FieldCodec<NodeInfo> _repeated_NodeFunc_codec = FieldCodec.ForMessage(42u, NodeInfo.Parser);

	private RepeatedField<NodeInfo> NodeFunc_ = CommonFields.DefaultNodeInfos;

	public const int NodeUnlockCondFieldNumber = 6;

	private static readonly FieldCodec<CondInfo> _repeated_NodeUnlockCond_codec = FieldCodec.ForMessage(50u, CondInfo.Parser);

	private RepeatedField<CondInfo> NodeUnlockCond_ = CommonFields.DefaultCondInfos;

	public const int MaterialsFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_Materials_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Materials_ = CommonFields.DefaultItemInfos;

	public const int NeedTimeFieldNumber = 8;

	private int NeedTime_;

	public const int NodeNameFieldNumber = 9;

	private string NodeName_ = "";

	public const int LineNamesFieldNumber = 10;

	private string LineNames_ = "";

	public const int NameStrKeyFieldNumber = 11;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 12;

	private string DescStrKey_ = "";

	public const int NodeUnlockCondDescStrKeyFieldNumber = 13;

	private string NodeUnlockCondDescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFlowerPoolNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFlowerPoolNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int FlowerPoolLevel
	{
		get
		{
			return FlowerPoolLevel_;
		}
		set
		{
			FlowerPoolLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Icon
	{
		get
		{
			return Icon_;
		}
		set
		{
			Icon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<NodeInfo> NodeFunc => NodeFunc_;

	[DebuggerNonUserCode]
	public RepeatedField<CondInfo> NodeUnlockCond => NodeUnlockCond_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Materials => Materials_;

	[DebuggerNonUserCode]
	public int NeedTime
	{
		get
		{
			return NeedTime_;
		}
		set
		{
			NeedTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string NodeName
	{
		get
		{
			return NodeName_;
		}
		set
		{
			NodeName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LineNames
	{
		get
		{
			return LineNames_;
		}
		set
		{
			LineNames_ = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string NodeUnlockCondDescStrKey
	{
		get
		{
			return NodeUnlockCondDescStrKey_;
		}
		set
		{
			NodeUnlockCondDescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string NodeUnlockCondDesc => ConfigDataUtils._0024MGb(NodeUnlockCondDescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFlowerPoolNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFlowerPoolNodeInfo(ConfigDataFlowerPoolNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		FlowerPoolLevel_ = _1.FlowerPoolLevel_;
		Icon_ = _1.Icon_;
		NodeFunc_ = _1.NodeFunc_.Clone();
		NodeUnlockCond_ = _1.NodeUnlockCond_.Clone();
		Materials_ = _1.Materials_.Clone();
		NeedTime_ = _1.NeedTime_;
		NodeName_ = _1.NodeName_;
		LineNames_ = _1.LineNames_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		NodeUnlockCondDescStrKey_ = _1.NodeUnlockCondDescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFlowerPoolNodeInfo Clone()
	{
		return new ConfigDataFlowerPoolNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFlowerPoolNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFlowerPoolNodeInfo _1)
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
		if (FlowerPoolLevel != _1.FlowerPoolLevel)
		{
			return false;
		}
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (!NodeFunc_.Equals(_1.NodeFunc_))
		{
			return false;
		}
		if (!NodeUnlockCond_.Equals(_1.NodeUnlockCond_))
		{
			return false;
		}
		if (!Materials_.Equals(_1.Materials_))
		{
			return false;
		}
		if (NeedTime != _1.NeedTime)
		{
			return false;
		}
		if (NodeName != _1.NodeName)
		{
			return false;
		}
		if (LineNames != _1.LineNames)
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
		if (NodeUnlockCondDescStrKey != _1.NodeUnlockCondDescStrKey)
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
		if (FlowerPoolLevel != 0)
		{
			num ^= FlowerPoolLevel.GetHashCode();
		}
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		num ^= NodeFunc_.GetHashCode();
		num ^= NodeUnlockCond_.GetHashCode();
		num ^= Materials_.GetHashCode();
		if (NeedTime != 0)
		{
			num ^= NeedTime.GetHashCode();
		}
		if (NodeName.Length != 0)
		{
			num ^= NodeName.GetHashCode();
		}
		if (LineNames.Length != 0)
		{
			num ^= LineNames.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (NodeUnlockCondDescStrKey.Length != 0)
		{
			num ^= NodeUnlockCondDescStrKey.GetHashCode();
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
		if (FlowerPoolLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FlowerPoolLevel);
		}
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(Icon);
		}
		NodeFunc_.WriteTo(_1, _repeated_NodeFunc_codec);
		NodeUnlockCond_.WriteTo(_1, _repeated_NodeUnlockCond_codec);
		Materials_.WriteTo(_1, _repeated_Materials_codec);
		if (NeedTime != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(NeedTime);
		}
		if (NodeName.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NodeName);
		}
		if (LineNames.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(LineNames);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(DescStrKey);
		}
		if (NodeUnlockCondDescStrKey.Length != 0)
		{
			_1.WriteRawTag(106);
			_1.WriteString(NodeUnlockCondDescStrKey);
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
		if (FlowerPoolLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FlowerPoolLevel);
		}
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		num += NodeFunc_.CalculateSize(_repeated_NodeFunc_codec);
		num += NodeUnlockCond_.CalculateSize(_repeated_NodeUnlockCond_codec);
		num += Materials_.CalculateSize(_repeated_Materials_codec);
		if (NeedTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedTime);
		}
		if (NodeName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NodeName);
		}
		if (LineNames.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LineNames);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (NodeUnlockCondDescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NodeUnlockCondDescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFlowerPoolNodeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.FlowerPoolLevel != 0)
		{
			FlowerPoolLevel = _1.FlowerPoolLevel;
		}
		if (_1.Icon.Length != 0)
		{
			Icon = _1.Icon;
		}
		if (NodeFunc_ == CommonFields.DefaultNodeInfos)
		{
			NodeFunc_ = CommonFields.TempNodeInfos;
			NodeFunc_.Add(_1.NodeFunc_);
			if (NodeFunc_.Count != 0)
			{
				CommonFields.TempNodeInfos = new RepeatedField<NodeInfo>();
			}
			else
			{
				NodeFunc_ = CommonFields.DefaultNodeInfos;
			}
		}
		else
		{
			NodeFunc_.Add(_1.NodeFunc_);
		}
		if (NodeUnlockCond_ == CommonFields.DefaultCondInfos)
		{
			NodeUnlockCond_ = CommonFields.TempCondInfos;
			NodeUnlockCond_.Add(_1.NodeUnlockCond_);
			if (NodeUnlockCond_.Count != 0)
			{
				CommonFields.TempCondInfos = new RepeatedField<CondInfo>();
			}
			else
			{
				NodeUnlockCond_ = CommonFields.DefaultCondInfos;
			}
		}
		else
		{
			NodeUnlockCond_.Add(_1.NodeUnlockCond_);
		}
		if (Materials_ == CommonFields.DefaultItemInfos)
		{
			Materials_ = CommonFields.TempItemInfos;
			Materials_.Add(_1.Materials_);
			if (Materials_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Materials_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Materials_.Add(_1.Materials_);
		}
		if (_1.NeedTime != 0)
		{
			NeedTime = _1.NeedTime;
		}
		if (_1.NodeName.Length != 0)
		{
			NodeName = _1.NodeName;
		}
		if (_1.LineNames.Length != 0)
		{
			LineNames = _1.LineNames;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.NodeUnlockCondDescStrKey.Length != 0)
		{
			NodeUnlockCondDescStrKey = _1.NodeUnlockCondDescStrKey;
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
				FlowerPoolLevel = _1.ReadInt32();
				break;
			case 34u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 42u:
				if (NodeFunc_ == CommonFields.DefaultNodeInfos)
				{
					NodeFunc_ = CommonFields.TempNodeInfos;
					NodeFunc_.AddEntriesFrom(_1, _repeated_NodeFunc_codec);
					if (NodeFunc_.Count != 0)
					{
						CommonFields.TempNodeInfos = new RepeatedField<NodeInfo>();
					}
					else
					{
						NodeFunc_ = CommonFields.DefaultNodeInfos;
					}
				}
				else
				{
					NodeFunc_.AddEntriesFrom(_1, _repeated_NodeFunc_codec);
				}
				break;
			case 50u:
				if (NodeUnlockCond_ == CommonFields.DefaultCondInfos)
				{
					NodeUnlockCond_ = CommonFields.TempCondInfos;
					NodeUnlockCond_.AddEntriesFrom(_1, _repeated_NodeUnlockCond_codec);
					if (NodeUnlockCond_.Count != 0)
					{
						CommonFields.TempCondInfos = new RepeatedField<CondInfo>();
					}
					else
					{
						NodeUnlockCond_ = CommonFields.DefaultCondInfos;
					}
				}
				else
				{
					NodeUnlockCond_.AddEntriesFrom(_1, _repeated_NodeUnlockCond_codec);
				}
				break;
			case 58u:
				if (Materials_ == CommonFields.DefaultItemInfos)
				{
					Materials_ = CommonFields.TempItemInfos;
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
					if (Materials_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Materials_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Materials_.AddEntriesFrom(_1, _repeated_Materials_codec);
				}
				break;
			case 64u:
				NeedTime = _1.ReadInt32();
				break;
			case 74u:
				NodeName = string.Intern(_1.ReadString());
				break;
			case 82u:
				LineNames = string.Intern(_1.ReadString());
				break;
			case 90u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 106u:
				NodeUnlockCondDescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
