using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBtPsEnableTagInfo : IMessage<ConfigDataBtPsEnableTagInfo>, IMessage, IEquatable<ConfigDataBtPsEnableTagInfo>, IDeepCloneable<ConfigDataBtPsEnableTagInfo>
{
	private static readonly MessageParser<ConfigDataBtPsEnableTagInfo> _parser = new MessageParser<ConfigDataBtPsEnableTagInfo>(() => new ConfigDataBtPsEnableTagInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BtNameFieldNumber = 3;

	private BtName BtName_;

	public const int IsEnableFieldNumber = 4;

	private bool IsEnable_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBtPsEnableTagInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBtPsEnableTagInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BtName BtName
	{
		get
		{
			return BtName_;
		}
		set
		{
			BtName_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsEnable
	{
		get
		{
			return IsEnable_;
		}
		set
		{
			IsEnable_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBtPsEnableTagInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBtPsEnableTagInfo(ConfigDataBtPsEnableTagInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BtName_ = p1.BtName_;
		IsEnable_ = p1.IsEnable_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBtPsEnableTagInfo Clone()
	{
		return new ConfigDataBtPsEnableTagInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBtPsEnableTagInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBtPsEnableTagInfo p1)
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
		if (BtName != p1.BtName)
		{
			return false;
		}
		if (IsEnable != p1.IsEnable)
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
		if (BtName != BtName.BtName_Null)
		{
			num ^= BtName.GetHashCode();
		}
		if (IsEnable)
		{
			num ^= IsEnable.GetHashCode();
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
		if (BtName != BtName.BtName_Null)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)BtName);
		}
		if (IsEnable)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsEnable);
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
		if (BtName != BtName.BtName_Null)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BtName);
		}
		if (IsEnable)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBtPsEnableTagInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BtName != BtName.BtName_Null)
			{
				BtName = p1.BtName;
			}
			if (p1.IsEnable)
			{
				IsEnable = p1.IsEnable;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				BtName_ = (BtName)p1.ReadEnum();
				break;
			case 32u:
				IsEnable = p1.ReadBool();
				break;
			}
		}
	}
}
