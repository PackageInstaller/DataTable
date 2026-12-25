using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigMountainNodeInfo : IMessage<ConfigMountainNodeInfo>, IMessage, IEquatable<ConfigMountainNodeInfo>, IDeepCloneable<ConfigMountainNodeInfo>
{
	private static readonly MessageParser<ConfigMountainNodeInfo> _parser = new MessageParser<ConfigMountainNodeInfo>(() => new ConfigMountainNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int NodeTypeFieldNumber = 1;

	private MountainNodeType NodeType_;

	public const int IdFieldNumber = 2;

	private int Id_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigMountainNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(60);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MountainNodeType NodeType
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
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigMountainNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigMountainNodeInfo(ConfigMountainNodeInfo p1)
		: this()
	{
		NodeType_ = p1.NodeType_;
		Id_ = p1.Id_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigMountainNodeInfo Clone()
	{
		return new ConfigMountainNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigMountainNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigMountainNodeInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (NodeType != p1.NodeType)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NodeType != MountainNodeType.MountainNodeType_Unknow)
		{
			num ^= NodeType.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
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
		if (NodeType != MountainNodeType.MountainNodeType_Unknow)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)NodeType);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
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
		if (NodeType != MountainNodeType.MountainNodeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NodeType);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigMountainNodeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.NodeType != MountainNodeType.MountainNodeType_Unknow)
			{
				NodeType = p1.NodeType;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 8u:
				NodeType_ = (MountainNodeType)p1.ReadEnum();
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			}
		}
	}
}
