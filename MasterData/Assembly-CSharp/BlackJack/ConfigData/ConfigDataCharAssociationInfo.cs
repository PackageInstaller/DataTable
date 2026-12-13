using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharAssociationInfo : IMessage<ConfigDataCharAssociationInfo>, IMessage, IEquatable<ConfigDataCharAssociationInfo>, IDeepCloneable<ConfigDataCharAssociationInfo>
{
	private static readonly MessageParser<ConfigDataCharAssociationInfo> _parser = new MessageParser<ConfigDataCharAssociationInfo>(() => new ConfigDataCharAssociationInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharAFieldNumber = 3;

	private int CharA_;

	public const int CharBFieldNumber = 4;

	private int CharB_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharAssociationInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharAssociationInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharA
	{
		get
		{
			return CharA_;
		}
		set
		{
			CharA_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharB
	{
		get
		{
			return CharB_;
		}
		set
		{
			CharB_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharAssociationInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharAssociationInfo(ConfigDataCharAssociationInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CharA_ = _1.CharA_;
		CharB_ = _1.CharB_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharAssociationInfo Clone()
	{
		return new ConfigDataCharAssociationInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCharAssociationInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharAssociationInfo _1)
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
		if (CharA != _1.CharA)
		{
			return false;
		}
		if (CharB != _1.CharB)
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
		if (CharA != 0)
		{
			num ^= CharA.GetHashCode();
		}
		if (CharB != 0)
		{
			num ^= CharB.GetHashCode();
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
		if (CharA != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CharA);
		}
		if (CharB != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CharB);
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
		if (CharA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharA);
		}
		if (CharB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharB);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharAssociationInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CharA != 0)
			{
				CharA = _1.CharA;
			}
			if (_1.CharB != 0)
			{
				CharB = _1.CharB;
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
				CharA = _1.ReadInt32();
				break;
			case 32u:
				CharB = _1.ReadInt32();
				break;
			}
		}
	}
}
