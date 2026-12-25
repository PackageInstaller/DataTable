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
	public ConfigDataTaiWuXiShuaiNodeInfo(ConfigDataTaiWuXiShuaiNodeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NodeType_ = p1.NodeType_;
		UnlockConditionList_ = p1.UnlockConditionList_.Clone();
		GridX_ = p1.GridX_;
		GridY_ = p1.GridY_;
		isOnce_ = p1.isOnce_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiNodeInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiNodeInfo p1)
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
		if (!UnlockConditionList_.Equals(p1.UnlockConditionList_))
		{
			return false;
		}
		if (GridX != p1.GridX)
		{
			return false;
		}
		if (GridY != p1.GridY)
		{
			return false;
		}
		if (isOnce != p1.isOnce)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Unknow)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)NodeType);
		}
		UnlockConditionList_.WriteTo(p1, _repeated_UnlockConditionList_codec);
		if (GridX != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(GridX);
		}
		if (GridY != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GridY);
		}
		if (isOnce != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(isOnce);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiNodeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.NodeType != TaiWuXiShuaiNodeType.TaiWuXiShuaiNodeType_Unknow)
		{
			NodeType = p1.NodeType;
		}
		if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
		{
			UnlockConditionList_ = CommonFields.TempConditionInfos;
			UnlockConditionList_.Add(p1.UnlockConditionList_);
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
			UnlockConditionList_.Add(p1.UnlockConditionList_);
		}
		if (p1.GridX != 0)
		{
			GridX = p1.GridX;
		}
		if (p1.GridY != 0)
		{
			GridY = p1.GridY;
		}
		if (p1.isOnce != 0)
		{
			isOnce = p1.isOnce;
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
				NodeType_ = (TaiWuXiShuaiNodeType)p1.ReadEnum();
				break;
			case 34u:
				if (UnlockConditionList_ == CommonFields.DefaultConditionInfos)
				{
					UnlockConditionList_ = CommonFields.TempConditionInfos;
					UnlockConditionList_.AddEntriesFrom(p1, _repeated_UnlockConditionList_codec);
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
					UnlockConditionList_.AddEntriesFrom(p1, _repeated_UnlockConditionList_codec);
				}
				break;
			case 40u:
				GridX = p1.ReadInt32();
				break;
			case 48u:
				GridY = p1.ReadInt32();
				break;
			case 56u:
				isOnce = p1.ReadInt32();
				break;
			}
		}
	}
}
