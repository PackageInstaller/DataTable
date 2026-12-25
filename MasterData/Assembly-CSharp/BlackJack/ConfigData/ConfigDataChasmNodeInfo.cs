using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataChasmNodeInfo : IMessage<ConfigDataChasmNodeInfo>, IMessage, IEquatable<ConfigDataChasmNodeInfo>, IDeepCloneable<ConfigDataChasmNodeInfo>
{
	private static readonly MessageParser<ConfigDataChasmNodeInfo> _parser = new MessageParser<ConfigDataChasmNodeInfo>(() => new ConfigDataChasmNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NodeTypeFieldNumber = 3;

	private ChasmNodeType NodeType_;

	public const int NodeParamFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_NodeParam_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> NodeParam_ = CommonFields.DefaultInts;

	public const int ChasmNodeOpenCondFieldNumber = 5;

	private static readonly FieldCodec<ChasmNodeInfoChasmNodeOpenCond> _repeated_ChasmNodeOpenCond_codec = FieldCodec.ForMessage(42u, ChasmNodeInfoChasmNodeOpenCond.Parser);

	private RepeatedField<ChasmNodeInfoChasmNodeOpenCond> ChasmNodeOpenCond_ = CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds;

	public const int EffectListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_EffectList_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> EffectList_ = CommonFields.DefaultInts;

	public const int DropIdFieldNumber = 7;

	private int DropId_;

	public const int ProgressIconFieldNumber = 8;

	private string ProgressIcon_ = "";

	public const int BossIconFieldNumber = 9;

	private string BossIcon_ = "";

	public const int NameStrKeyFieldNumber = 10;

	private string NameStrKey_ = "";

	public const int DescStrKeyFieldNumber = 11;

	private string DescStrKey_ = "";

	public const int BossNameStrKeyFieldNumber = 12;

	private string BossNameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataChasmNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataChasmNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ChasmNodeType NodeType
	{
		get
		{
			return NodeType_;
		}
		set
		{
			NodeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> NodeParam => NodeParam_;

	[DebuggerNonUserCode]
	public RepeatedField<ChasmNodeInfoChasmNodeOpenCond> ChasmNodeOpenCond => ChasmNodeOpenCond_;

	[DebuggerNonUserCode]
	public RepeatedField<int> EffectList => EffectList_;

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ProgressIcon
	{
		get
		{
			return ProgressIcon_;
		}
		set
		{
			ProgressIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BossIcon
	{
		get
		{
			return BossIcon_;
		}
		set
		{
			BossIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string Desc => ConfigDataUtils._0024Shb(DescStrKey);

	[DebuggerNonUserCode]
	public string BossNameStrKey
	{
		get
		{
			return BossNameStrKey_;
		}
		set
		{
			BossNameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string BossName => ConfigDataUtils._0024Shb(BossNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataChasmNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmNodeInfo(ConfigDataChasmNodeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NodeType_ = p1.NodeType_;
		NodeParam_ = p1.NodeParam_.Clone();
		ChasmNodeOpenCond_ = p1.ChasmNodeOpenCond_.Clone();
		EffectList_ = p1.EffectList_.Clone();
		DropId_ = p1.DropId_;
		ProgressIcon_ = p1.ProgressIcon_;
		BossIcon_ = p1.BossIcon_;
		NameStrKey_ = p1.NameStrKey_;
		DescStrKey_ = p1.DescStrKey_;
		BossNameStrKey_ = p1.BossNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmNodeInfo Clone()
	{
		return new ConfigDataChasmNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataChasmNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmNodeInfo p1)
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
		if (NodeType != p1.NodeType)
		{
			return false;
		}
		if (!NodeParam_.Equals(p1.NodeParam_))
		{
			return false;
		}
		if (!ChasmNodeOpenCond_.Equals(p1.ChasmNodeOpenCond_))
		{
			return false;
		}
		if (!EffectList_.Equals(p1.EffectList_))
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (ProgressIcon != p1.ProgressIcon)
		{
			return false;
		}
		if (BossIcon != p1.BossIcon)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (DescStrKey != p1.DescStrKey)
		{
			return false;
		}
		if (BossNameStrKey != p1.BossNameStrKey)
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
		if (NodeType != ChasmNodeType.ChasmNodeType_None)
		{
			num ^= NodeType.GetHashCode();
		}
		num ^= NodeParam_.GetHashCode();
		num ^= ChasmNodeOpenCond_.GetHashCode();
		num ^= EffectList_.GetHashCode();
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (ProgressIcon.Length != 0)
		{
			num ^= ProgressIcon.GetHashCode();
		}
		if (BossIcon.Length != 0)
		{
			num ^= BossIcon.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
		}
		if (BossNameStrKey.Length != 0)
		{
			num ^= BossNameStrKey.GetHashCode();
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
		if (NodeType != ChasmNodeType.ChasmNodeType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)NodeType);
		}
		NodeParam_.WriteTo(p1, _repeated_NodeParam_codec);
		ChasmNodeOpenCond_.WriteTo(p1, _repeated_ChasmNodeOpenCond_codec);
		EffectList_.WriteTo(p1, _repeated_EffectList_codec);
		if (DropId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DropId);
		}
		if (ProgressIcon.Length != 0)
		{
			p1.WriteRawTag(66);
			p1.WriteString(ProgressIcon);
		}
		if (BossIcon.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(BossIcon);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			p1.WriteRawTag(90);
			p1.WriteString(DescStrKey);
		}
		if (BossNameStrKey.Length != 0)
		{
			p1.WriteRawTag(98);
			p1.WriteString(BossNameStrKey);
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
		if (NodeType != ChasmNodeType.ChasmNodeType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NodeType);
		}
		num += NodeParam_.CalculateSize(_repeated_NodeParam_codec);
		num += ChasmNodeOpenCond_.CalculateSize(_repeated_ChasmNodeOpenCond_codec);
		num += EffectList_.CalculateSize(_repeated_EffectList_codec);
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (ProgressIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProgressIcon);
		}
		if (BossIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BossIcon);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (BossNameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BossNameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataChasmNodeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NodeType != ChasmNodeType.ChasmNodeType_None)
		{
			NodeType = p1.NodeType;
		}
		if (NodeParam_ == CommonFields.DefaultInts)
		{
			NodeParam_ = CommonFields.TempInts;
			NodeParam_.Add(p1.NodeParam_);
			if (NodeParam_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NodeParam_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NodeParam_.Add(p1.NodeParam_);
		}
		if (ChasmNodeOpenCond_ == CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds)
		{
			ChasmNodeOpenCond_ = CommonFields.TempChasmNodeInfoChasmNodeOpenConds;
			ChasmNodeOpenCond_.Add(p1.ChasmNodeOpenCond_);
			if (ChasmNodeOpenCond_.Count != 0)
			{
				CommonFields.TempChasmNodeInfoChasmNodeOpenConds = new RepeatedField<ChasmNodeInfoChasmNodeOpenCond>();
			}
			else
			{
				ChasmNodeOpenCond_ = CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds;
			}
		}
		else
		{
			ChasmNodeOpenCond_.Add(p1.ChasmNodeOpenCond_);
		}
		if (EffectList_ == CommonFields.DefaultInts)
		{
			EffectList_ = CommonFields.TempInts;
			EffectList_.Add(p1.EffectList_);
			if (EffectList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EffectList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EffectList_.Add(p1.EffectList_);
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.ProgressIcon.Length != 0)
		{
			ProgressIcon = p1.ProgressIcon;
		}
		if (p1.BossIcon.Length != 0)
		{
			BossIcon = p1.BossIcon;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.DescStrKey.Length != 0)
		{
			DescStrKey = p1.DescStrKey;
		}
		if (p1.BossNameStrKey.Length != 0)
		{
			BossNameStrKey = p1.BossNameStrKey;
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
				NodeType_ = (ChasmNodeType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (NodeParam_ == CommonFields.DefaultInts)
				{
					NodeParam_ = CommonFields.TempInts;
					NodeParam_.AddEntriesFrom(p1, _repeated_NodeParam_codec);
					if (NodeParam_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NodeParam_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NodeParam_.AddEntriesFrom(p1, _repeated_NodeParam_codec);
				}
				break;
			case 42u:
				if (ChasmNodeOpenCond_ == CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds)
				{
					ChasmNodeOpenCond_ = CommonFields.TempChasmNodeInfoChasmNodeOpenConds;
					ChasmNodeOpenCond_.AddEntriesFrom(p1, _repeated_ChasmNodeOpenCond_codec);
					if (ChasmNodeOpenCond_.Count != 0)
					{
						CommonFields.TempChasmNodeInfoChasmNodeOpenConds = new RepeatedField<ChasmNodeInfoChasmNodeOpenCond>();
					}
					else
					{
						ChasmNodeOpenCond_ = CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds;
					}
				}
				else
				{
					ChasmNodeOpenCond_.AddEntriesFrom(p1, _repeated_ChasmNodeOpenCond_codec);
				}
				break;
			case 48u:
			case 50u:
				if (EffectList_ == CommonFields.DefaultInts)
				{
					EffectList_ = CommonFields.TempInts;
					EffectList_.AddEntriesFrom(p1, _repeated_EffectList_codec);
					if (EffectList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EffectList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EffectList_.AddEntriesFrom(p1, _repeated_EffectList_codec);
				}
				break;
			case 56u:
				DropId = p1.ReadInt32();
				break;
			case 66u:
				ProgressIcon = string.Intern(p1.ReadString());
				break;
			case 74u:
				BossIcon = string.Intern(p1.ReadString());
				break;
			case 82u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(p1.ReadString());
				break;
			case 98u:
				BossNameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
