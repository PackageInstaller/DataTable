using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiNodeInfo : IMessage<ConfigDataTaiWuXiShuaiNodeInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiNodeInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiNodeInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiNodeInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiNodeInfo>(() => new ConfigDataTaiWuXiShuaiNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NodeTypeFieldNumber = 3;

	private TaiWuXiShuaiNodeType NodeType_;

	public const int UnlockConditionListFieldNumber = 4;

	private static readonly FieldCodec<ConditionInfo> _repeated_UnlockConditionList_codec = FieldCodec.ForMessage(34u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> UnlockConditionList_ = CommonFields.DefaultConditionInfos;

	public const int GridXFieldNumber = 5;

	private int GridX_;

	public const int GridYFieldNumber = 6;

	private int GridY_;

	public const int isOnceFieldNumber = 7;

	private int isOnce_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TaiWuXiShuaiNodeType NodeType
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
	public RepeatedField<ConditionInfo> UnlockConditionList => UnlockConditionList_;

	[DebuggerNonUserCode]
	public int GridX
	{
		get
		{
			return GridX_;
		}
		set
		{
			GridX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GridY
	{
		get
		{
			return GridY_;
		}
		set
		{
			GridY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int isOnce
	{
		get
		{
			return isOnce_;
		}
		set
		{
			isOnce_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiNodeInfo(ConfigDataTaiWuXiShuaiNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NodeType_ = _1.NodeType_;
		UnlockConditionList_ = _1.UnlockConditionList_.Clone();
		GridX_ = _1.GridX_;
		GridY_ = _1.GridY_;
		isOnce_ = _1.isOnce_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiNodeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiNodeInfo _1)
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
		if (!UnlockConditionList_.Equals(_1.UnlockConditionList_))
		{
			return false;
		}
		if (GridX != _1.GridX)
		{
			return false;
		}
		if (GridY != _1.GridY)
		{
			return false;
		}
		if (isOnce != _1.isOnce)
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
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Unknow)
		{
			num ^= NodeType.GetHashCode();
		}
		num ^= UnlockConditionList_.GetHashCode();
		if (GridX != 0)
		{
			num ^= GridX.GetHashCode();
		}
		if (GridY != 0)
		{
			num ^= GridY.GetHashCode();
		}
		if (isOnce != 0)
		{
			num ^= isOnce.GetHashCode();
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
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Unknow)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)NodeType);
		}
		UnlockConditionList_.WriteTo(_1, _repeated_UnlockConditionList_codec);
		if (GridX != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(GridX);
		}
		if (GridY != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GridY);
		}
		if (isOnce != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(isOnce);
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
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NodeType);
		}
		num += UnlockConditionList_.CalculateSize(_repeated_UnlockConditionList_codec);
		if (GridX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridX);
		}
		if (GridY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridY);
		}
		if (isOnce != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(isOnce);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiNodeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Unknow)
		{
			NodeType = _1.NodeType;
		}
		if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditionList_ = CommonFields.TempConditionInfos;
			UnlockConditionList_.Add(_1.UnlockConditionList_);
			if (UnlockConditionList_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				UnlockConditionList_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			UnlockConditionList_.Add(_1.UnlockConditionList_);
		}
		if (_1.GridX != 0)
		{
			GridX = _1.GridX;
		}
		if (_1.GridY != 0)
		{
			GridY = _1.GridY;
		}
		if (_1.isOnce != 0)
		{
			isOnce = _1.isOnce;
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
				NodeType_ = (TaiWuXiShuaiNodeType)_1.ReadEnum();
				break;
			case 34u:
				if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditionList_ = CommonFields.TempConditionInfos;
					UnlockConditionList_.AddEntriesFrom(_1, _repeated_UnlockConditionList_codec);
					if (UnlockConditionList_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						UnlockConditionList_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					UnlockConditionList_.AddEntriesFrom(_1, _repeated_UnlockConditionList_codec);
				}
				break;
			case 40u:
				GridX = _1.ReadInt32();
				break;
			case 48u:
				GridY = _1.ReadInt32();
				break;
			case 56u:
				isOnce = _1.ReadInt32();
				break;
			}
		}
	}
}
