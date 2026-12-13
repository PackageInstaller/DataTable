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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataTripodDropGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodDropGroupInfo(ConfigDataTripodDropGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		NormalDropId_ = _1.NormalDropId_;
		BestDropId_ = _1.BestDropId_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTripodDropGroupInfo Clone()
	{
		return new ConfigDataTripodDropGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTripodDropGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTripodDropGroupInfo _1)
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
		if (NormalDropId != _1.NormalDropId)
		{
			return false;
		}
		if (BestDropId != _1.BestDropId)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (NormalDropId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(NormalDropId);
		}
		if (BestDropId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BestDropId);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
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
	public void MergeFrom(ConfigDataTripodDropGroupInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.NormalDropId != 0)
			{
				NormalDropId = _1.NormalDropId;
			}
			if (_1.BestDropId != 0)
			{
				BestDropId = _1.BestDropId;
			}
			if (_1.NameStrKey.Length != 0)
			{
				NameStrKey = _1.NameStrKey;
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
			case 24u:
				NormalDropId = _1.ReadInt32();
				break;
			case 32u:
				BestDropId = _1.ReadInt32();
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
