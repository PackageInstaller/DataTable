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

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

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

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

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

	public string BossName => ConfigDataUtils._0024kGb(BossNameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataChasmNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmNodeInfo(ConfigDataChasmNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NodeType_ = _1.NodeType_;
		NodeParam_ = _1.NodeParam_.Clone();
		ChasmNodeOpenCond_ = _1.ChasmNodeOpenCond_.Clone();
		EffectList_ = _1.EffectList_.Clone();
		DropId_ = _1.DropId_;
		ProgressIcon_ = _1.ProgressIcon_;
		BossIcon_ = _1.BossIcon_;
		NameStrKey_ = _1.NameStrKey_;
		DescStrKey_ = _1.DescStrKey_;
		BossNameStrKey_ = _1.BossNameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataChasmNodeInfo Clone()
	{
		return new ConfigDataChasmNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataChasmNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataChasmNodeInfo _1)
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
		if (NodeType != _1.NodeType)
		{
			return false;
		}
		if (!NodeParam_.Equals(_1.NodeParam_))
		{
			return false;
		}
		if (!ChasmNodeOpenCond_.Equals(_1.ChasmNodeOpenCond_))
		{
			return false;
		}
		if (!EffectList_.Equals(_1.EffectList_))
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (ProgressIcon != _1.ProgressIcon)
		{
			return false;
		}
		if (BossIcon != _1.BossIcon)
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
		if (BossNameStrKey != _1.BossNameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NodeType != ChasmNodeType.ChasmNodeType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)NodeType);
		}
		NodeParam_.WriteTo(_1, _repeated_NodeParam_codec);
		ChasmNodeOpenCond_.WriteTo(_1, _repeated_ChasmNodeOpenCond_codec);
		EffectList_.WriteTo(_1, _repeated_EffectList_codec);
		if (DropId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DropId);
		}
		if (ProgressIcon.Length != 0)
		{
			_1.WriteRawTag(66);
			_1.WriteString(ProgressIcon);
		}
		if (BossIcon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(BossIcon);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(NameStrKey);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(90);
			_1.WriteString(DescStrKey);
		}
		if (BossNameStrKey.Length != 0)
		{
			_1.WriteRawTag(98);
			_1.WriteString(BossNameStrKey);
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
	public void MergeFrom(ConfigDataChasmNodeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NodeType != ChasmNodeType.ChasmNodeType_None)
		{
			NodeType = _1.NodeType;
		}
		if (NodeParam_ == CommonFields.DefaultInts)
		{
			NodeParam_ = CommonFields.TempInts;
			NodeParam_.Add(_1.NodeParam_);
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
			NodeParam_.Add(_1.NodeParam_);
		}
		if (ChasmNodeOpenCond_ == CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds)
		{
			ChasmNodeOpenCond_ = CommonFields.TempChasmNodeInfoChasmNodeOpenConds;
			ChasmNodeOpenCond_.Add(_1.ChasmNodeOpenCond_);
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
			ChasmNodeOpenCond_.Add(_1.ChasmNodeOpenCond_);
		}
		if (EffectList_ == CommonFields.DefaultInts)
		{
			EffectList_ = CommonFields.TempInts;
			EffectList_.Add(_1.EffectList_);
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
			EffectList_.Add(_1.EffectList_);
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (_1.ProgressIcon.Length != 0)
		{
			ProgressIcon = _1.ProgressIcon;
		}
		if (_1.BossIcon.Length != 0)
		{
			BossIcon = _1.BossIcon;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
		}
		if (_1.BossNameStrKey.Length != 0)
		{
			BossNameStrKey = _1.BossNameStrKey;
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
				NodeType_ = (ChasmNodeType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (NodeParam_ == CommonFields.DefaultInts)
				{
					NodeParam_ = CommonFields.TempInts;
					NodeParam_.AddEntriesFrom(_1, _repeated_NodeParam_codec);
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
					NodeParam_.AddEntriesFrom(_1, _repeated_NodeParam_codec);
				}
				break;
			case 42u:
				if (ChasmNodeOpenCond_ == CommonFields.DefaultChasmNodeInfoChasmNodeOpenConds)
				{
					ChasmNodeOpenCond_ = CommonFields.TempChasmNodeInfoChasmNodeOpenConds;
					ChasmNodeOpenCond_.AddEntriesFrom(_1, _repeated_ChasmNodeOpenCond_codec);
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
					ChasmNodeOpenCond_.AddEntriesFrom(_1, _repeated_ChasmNodeOpenCond_codec);
				}
				break;
			case 48u:
			case 50u:
				if (EffectList_ == CommonFields.DefaultInts)
				{
					EffectList_ = CommonFields.TempInts;
					EffectList_.AddEntriesFrom(_1, _repeated_EffectList_codec);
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
					EffectList_.AddEntriesFrom(_1, _repeated_EffectList_codec);
				}
				break;
			case 56u:
				DropId = _1.ReadInt32();
				break;
			case 66u:
				ProgressIcon = string.Intern(_1.ReadString());
				break;
			case 74u:
				BossIcon = string.Intern(_1.ReadString());
				break;
			case 82u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 90u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			case 98u:
				BossNameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
