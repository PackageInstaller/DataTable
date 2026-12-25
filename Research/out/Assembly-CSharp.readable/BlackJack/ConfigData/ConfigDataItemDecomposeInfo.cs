using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataItemDecomposeInfo : IMessage<ConfigDataItemDecomposeInfo>, IMessage, IEquatable<ConfigDataItemDecomposeInfo>, IDeepCloneable<ConfigDataItemDecomposeInfo>
{
	private static readonly MessageParser<ConfigDataItemDecomposeInfo> _parser = new MessageParser<ConfigDataItemDecomposeInfo>(() => new ConfigDataItemDecomposeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int DecomposeDropIDFieldNumber = 3;

	private int DecomposeDropID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataItemDecomposeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataItemDecomposeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int DecomposeDropID
	{
		get
		{
			return DecomposeDropID_;
		}
		set
		{
			DecomposeDropID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataItemDecomposeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataItemDecomposeInfo(ConfigDataItemDecomposeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		DecomposeDropID_ = p1.DecomposeDropID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataItemDecomposeInfo Clone()
	{
		return new ConfigDataItemDecomposeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataItemDecomposeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataItemDecomposeInfo p1)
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
		if (DecomposeDropID != p1.DecomposeDropID)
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
		if (DecomposeDropID != 0)
		{
			num ^= DecomposeDropID.GetHashCode();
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
		if (DecomposeDropID != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(DecomposeDropID);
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
		if (DecomposeDropID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecomposeDropID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataItemDecomposeInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.DecomposeDropID != 0)
			{
				DecomposeDropID = p1.DecomposeDropID;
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
				DecomposeDropID = p1.ReadInt32();
				break;
			}
		}
	}
}
