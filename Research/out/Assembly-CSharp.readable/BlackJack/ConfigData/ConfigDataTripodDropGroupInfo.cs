using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTripodDropGroupInfo : IMessage<ConfigDataTripodDropGroupInfo>, IMessage, IEquatable<ConfigDataTripodDropGroupInfo>, IDeepCloneable<ConfigDataTripodDropGroupInfo>
{
	private static readonly MessageParser<ConfigDataTripodDropGroupInfo> _parser = new MessageParser<ConfigDataTripodDropGroupInfo>(() => new ConfigDataTripodDropGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NormalDropIdFieldNumber = 3;

	private int NormalDropId_;

	public const int BestDropIdFieldNumber = 4;

	private int BestDropId_;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTripodDropGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTripodDropGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NormalDropId
	{
		get
		{
			return NormalDropId_;
		}
		set
		{
			NormalDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BestDropId
	{
		get
		{
			return BestDropId_;
		}
		set
		{
			BestDropId_ = value;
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
	public ConfigDataTripodDropGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodDropGroupInfo(ConfigDataTripodDropGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NormalDropId_ = p1.NormalDropId_;
		BestDropId_ = p1.BestDropId_;
		NameStrKey_ = p1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodDropGroupInfo Clone()
	{
		return new ConfigDataTripodDropGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTripodDropGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTripodDropGroupInfo p1)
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
		if (NormalDropId != p1.NormalDropId)
		{
			return false;
		}
		if (BestDropId != p1.BestDropId)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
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
		if (NormalDropId != 0)
		{
			num ^= NormalDropId.GetHashCode();
		}
		if (BestDropId != 0)
		{
			num ^= BestDropId.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (NormalDropId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(NormalDropId);
		}
		if (BestDropId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BestDropId);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(NameStrKey);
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
		if (NormalDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalDropId);
		}
		if (BestDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestDropId);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTripodDropGroupInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.NormalDropId != 0)
			{
				NormalDropId = p1.NormalDropId;
			}
			if (p1.BestDropId != 0)
			{
				BestDropId = p1.BestDropId;
			}
			if (p1.NameStrKey.Length != 0)
			{
				NameStrKey = p1.NameStrKey;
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
				NormalDropId = p1.ReadInt32();
				break;
			case 32u:
				BestDropId = p1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
