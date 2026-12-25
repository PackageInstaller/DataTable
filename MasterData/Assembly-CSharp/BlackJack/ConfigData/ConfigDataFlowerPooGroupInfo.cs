using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFlowerPooGroupInfo : IMessage<ConfigDataFlowerPooGroupInfo>, IMessage, IEquatable<ConfigDataFlowerPooGroupInfo>, IDeepCloneable<ConfigDataFlowerPooGroupInfo>
{
	public List<ConditionInfo> ConditionInfos = new List<ConditionInfo>();

	public List<ConfigDataFlowerPoolNodeInfo> NodesConf = new List<ConfigDataFlowerPoolNodeInfo>();

	private static readonly MessageParser<ConfigDataFlowerPooGroupInfo> _parser = new MessageParser<ConfigDataFlowerPooGroupInfo>(() => new ConfigDataFlowerPooGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NodeIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_NodeIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> NodeIds_ = CommonFields.DefaultInts;

	public const int UnlockCondFieldNumber = 4;

	private static readonly FieldCodec<CondInfo> _repeated_UnlockCond_codec = FieldCodec.ForMessage(34u, CondInfo.Parser);

	private RepeatedField<CondInfo> UnlockCond_ = CommonFields.DefaultCondInfos;

	public const int NodeGroupNameFieldNumber = 5;

	private string NodeGroupName_ = "";

	public const int LineGroupNameFieldNumber = 6;

	private string LineGroupName_ = "";

	public const int GroupNameStrKeyFieldNumber = 7;

	private string GroupNameStrKey_ = "";

	public const int UnlockCondTipStrKeyFieldNumber = 8;

	private string UnlockCondTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFlowerPooGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFlowerPooGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> NodeIds => NodeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<CondInfo> UnlockCond => UnlockCond_;

	[DebuggerNonUserCode]
	public string NodeGroupName
	{
		get
		{
			return NodeGroupName_;
		}
		set
		{
			NodeGroupName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LineGroupName
	{
		get
		{
			return LineGroupName_;
		}
		set
		{
			LineGroupName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GroupNameStrKey
	{
		get
		{
			return GroupNameStrKey_;
		}
		set
		{
			GroupNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string GroupName => ConfigDataUtils._0024Shb(GroupNameStrKey);

	[DebuggerNonUserCode]
	public string UnlockCondTipStrKey
	{
		get
		{
			return UnlockCondTipStrKey_;
		}
		set
		{
			UnlockCondTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockCondTip => ConfigDataUtils._0024Shb(UnlockCondTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataFlowerPooGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFlowerPooGroupInfo(ConfigDataFlowerPooGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NodeIds_ = p1.NodeIds_.Clone();
		UnlockCond_ = p1.UnlockCond_.Clone();
		NodeGroupName_ = p1.NodeGroupName_;
		LineGroupName_ = p1.LineGroupName_;
		GroupNameStrKey_ = p1.GroupNameStrKey_;
		UnlockCondTipStrKey_ = p1.UnlockCondTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFlowerPooGroupInfo Clone()
	{
		return new ConfigDataFlowerPooGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFlowerPooGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFlowerPooGroupInfo p1)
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
		if (!NodeIds_.Equals(p1.NodeIds_))
		{
			return false;
		}
		if (!UnlockCond_.Equals(p1.UnlockCond_))
		{
			return false;
		}
		if (NodeGroupName != p1.NodeGroupName)
		{
			return false;
		}
		if (LineGroupName != p1.LineGroupName)
		{
			return false;
		}
		if (GroupNameStrKey != p1.GroupNameStrKey)
		{
			return false;
		}
		if (UnlockCondTipStrKey != p1.UnlockCondTipStrKey)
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
		num ^= NodeIds_.GetHashCode();
		num ^= UnlockCond_.GetHashCode();
		if (NodeGroupName.Length != 0)
		{
			num ^= NodeGroupName.GetHashCode();
		}
		if (LineGroupName.Length != 0)
		{
			num ^= LineGroupName.GetHashCode();
		}
		if (GroupNameStrKey.Length != 0)
		{
			num ^= GroupNameStrKey.GetHashCode();
		}
		if (UnlockCondTipStrKey.Length != 0)
		{
			num ^= UnlockCondTipStrKey.GetHashCode();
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
		NodeIds_.WriteTo(p1, _repeated_NodeIds_codec);
		UnlockCond_.WriteTo(p1, _repeated_UnlockCond_codec);
		if (NodeGroupName.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NodeGroupName);
		}
		if (LineGroupName.Length != 0)
		{
			p1.WriteRawTag(50);
			p1.WriteString(LineGroupName);
		}
		if (GroupNameStrKey.Length != 0)
		{
			p1.WriteRawTag(58);
			p1.WriteString(GroupNameStrKey);
		}
		if (UnlockCondTipStrKey.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(UnlockCondTipStrKey);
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
		num += NodeIds_.CalculateSize(_repeated_NodeIds_codec);
		num += UnlockCond_.CalculateSize(_repeated_UnlockCond_codec);
		if (NodeGroupName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NodeGroupName);
		}
		if (LineGroupName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LineGroupName);
		}
		if (GroupNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GroupNameStrKey);
		}
		if (UnlockCondTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockCondTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFlowerPooGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (NodeIds_ == CommonFields.DefaultInts)
		{
			NodeIds_ = CommonFields.TempInts;
			NodeIds_.Add(p1.NodeIds_);
			if (NodeIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NodeIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NodeIds_.Add(p1.NodeIds_);
		}
		if (UnlockCond_ == CommonFields.DefaultCondInfos)
		{
			UnlockCond_ = CommonFields.TempCondInfos;
			UnlockCond_.Add(p1.UnlockCond_);
			if (UnlockCond_.Count != 0)
			{
				CommonFields.TempCondInfos = new RepeatedField<CondInfo>();
			}
			else
			{
				UnlockCond_ = CommonFields.DefaultCondInfos;
			}
		}
		else
		{
			UnlockCond_.Add(p1.UnlockCond_);
		}
		if (p1.NodeGroupName.Length != 0)
		{
			NodeGroupName = p1.NodeGroupName;
		}
		if (p1.LineGroupName.Length != 0)
		{
			LineGroupName = p1.LineGroupName;
		}
		if (p1.GroupNameStrKey.Length != 0)
		{
			GroupNameStrKey = p1.GroupNameStrKey;
		}
		if (p1.UnlockCondTipStrKey.Length != 0)
		{
			UnlockCondTipStrKey = p1.UnlockCondTipStrKey;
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
				if (NodeIds_ == CommonFields.DefaultInts)
				{
					NodeIds_ = CommonFields.TempInts;
					NodeIds_.AddEntriesFrom(p1, _repeated_NodeIds_codec);
					if (NodeIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NodeIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NodeIds_.AddEntriesFrom(p1, _repeated_NodeIds_codec);
				}
				break;
			case 34u:
				if (UnlockCond_ == CommonFields.DefaultCondInfos)
				{
					UnlockCond_ = CommonFields.TempCondInfos;
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
					if (UnlockCond_.Count != 0)
					{
						CommonFields.TempCondInfos = new RepeatedField<CondInfo>();
					}
					else
					{
						UnlockCond_ = CommonFields.DefaultCondInfos;
					}
				}
				else
				{
					UnlockCond_.AddEntriesFrom(p1, _repeated_UnlockCond_codec);
				}
				break;
			case 42u:
				NodeGroupName = string.Intern(p1.ReadString());
				break;
			case 50u:
				LineGroupName = string.Intern(p1.ReadString());
				break;
			case 58u:
				GroupNameStrKey = string.Intern(p1.ReadString());
				break;
			case 66u:
				UnlockCondTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
