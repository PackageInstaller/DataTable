using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateCollectionItem : IMessage<ConfigDataTearlessGateCollectionItem>, IMessage, IEquatable<ConfigDataTearlessGateCollectionItem>, IDeepCloneable<ConfigDataTearlessGateCollectionItem>
{
	private static readonly MessageParser<ConfigDataTearlessGateCollectionItem> _parser = new MessageParser<ConfigDataTearlessGateCollectionItem>(() => new ConfigDataTearlessGateCollectionItem());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int IconFieldNumber = 3;

	private string Icon_ = "";

	public const int GetConditionFieldNumber = 4;

	private int GetCondition_;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateCollectionItem> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateCollectionItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GetCondition
	{
		get
		{
			return GetCondition_;
		}
		set
		{
			GetCondition_ = value;
		}
	}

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
	public ConfigDataTearlessGateCollectionItem()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionItem(ConfigDataTearlessGateCollectionItem _1)
		: this()
	{
		ID_ = _1.ID_;
		Icon_ = _1.Icon_;
		GetCondition_ = _1.GetCondition_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionItem Clone()
	{
		return new ConfigDataTearlessGateCollectionItem(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateCollectionItem);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateCollectionItem _1)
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
		if (Icon != _1.Icon)
		{
			return false;
		}
		if (GetCondition != _1.GetCondition)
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
		if (Icon.Length != 0)
		{
			num ^= Icon.GetHashCode();
		}
		if (GetCondition != 0)
		{
			num ^= GetCondition.GetHashCode();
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
		if (Icon.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Icon);
		}
		if (GetCondition != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GetCondition);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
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
		if (Icon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Icon);
		}
		if (GetCondition != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetCondition);
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateCollectionItem _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Icon.Length != 0)
			{
				Icon = _1.Icon;
			}
			if (_1.GetCondition != 0)
			{
				GetCondition = _1.GetCondition;
			}
			if (_1.DescStrKey.Length != 0)
			{
				DescStrKey = _1.DescStrKey;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 26u:
				Icon = string.Intern(_1.ReadString());
				break;
			case 32u:
				GetCondition = _1.ReadInt32();
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
